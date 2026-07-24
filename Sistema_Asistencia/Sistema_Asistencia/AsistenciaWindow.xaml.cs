using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Windows.Media.Core;
using Windows.Devices.Geolocation;
using System.Linq.Expressions;
using CommunityToolkit.WinUI.Notifications;

namespace Sistema_Asistencia
{
    public sealed partial class AsistenciaWindow : Window
    {
        public AsistenciaWindow()
        {
            this.InitializeComponent();

            // Sincronizar ruta de la base de datos limpia
            this.Title = "RUTA BD: " + System.IO.Path.GetFullPath("Asistencia_Nueva.db");

            var appWindow = this.AppWindow;
            if (appWindow != null)
            {
                appWindow.Resize(new Windows.Graphics.SizeInt32(550, 350));
            }

            try
            {
                if (ConexionSQLite.Database != null)
                {
                    ConexionSQLite.Database.CreateTable<Asistencia>();
                    ConexionSQLite.Database.CreateTable<Horarios>();
                    ConexionSQLite.Database.CreateTable<Empleados>();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Alerta: Base de datos null al iniciar ventana.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al preparar la base de datos: " + ex.Message);
            }

            this.Activate();
        }

        private void btnEntrada_Click(object sender, RoutedEventArgs e)
        {
            RegistrarAsistenciaUnificada("ENTRADA");
        }

        private void btnSalida_Click(object sender, RoutedEventArgs e)
        {
            RegistrarAsistenciaUnificada("SALIDA");
        }

        // 🧠 LÓGICA UNIFICADA: Todo ocurre en un solo renglón diario por empleado
        private async void RegistrarAsistenciaUnificada(string tipo)
        {
            if (ConexionSQLite.Database == null)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Error: No hay conexión a la base de datos.");
                return;
            }

            // 🛰️ 1. Extraemos ubicación GPS actual
            var ubicacion = await ObtenerUbicacionActual();
            string horaTexto = DateTime.Now.ToString("hh:mm tt");
            string fechaHoyTexto = DateTime.Today.ToString("dd/MM/yyyy");

            // 👤 2. Buscamos al último empleado registrado para las pruebas
            Empleados empleadoActual = null;
            string nombreEmpleado = "Empleado Genérico";

            try
            {
                empleadoActual = ConexionSQLite.Database.Table<Empleados>().LastOrDefault();
                if (empleadoActual != null)
                {
                    nombreEmpleado = $"{empleadoActual.Nombre} {empleadoActual.ApellidoPaterno}";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al buscar empleado: " + ex.Message);
            }

            try
            {
                // 🔍 3. Buscamos si ya existe un registro de este empleado para el día de HOY
                var registroHoy = ConexionSQLite.Database.Table<Asistencia>()
                    .FirstOrDefault(a => a.Fecha == fechaHoyTexto && a.Nombre == nombreEmpleado);

                if (tipo == "ENTRADA")
                {
                    if (registroHoy != null)
                    {
                        // 🛑 Ya tiene registro de entrada hoy
                        EnviarNotificacionPushLocal(
                            "Aviso de Asistencia ⚠️",
                            $"{nombreEmpleado} ya registró su entrada de hoy a las {registroHoy.HoraEntrada}.");
                        return;
                    }

                    // 🕒 4. Calcular puntualidad comparando con su horario asignado
                    string estadoPuntualidad = "PUNTUAL";
                    TimeSpan horaChequeo = DateTime.Now.TimeOfDay;
                    TimeSpan horaEntradaEsperada = new TimeSpan(9, 0, 0); // 09:00 AM por defecto

                    if (empleadoActual != null)
                    {
                        // Buscamos el horario asignado al empleado
                        var horarioAsignado = ConexionSQLite.Database.Table<Horarios>()
                            .FirstOrDefault(h => h.Id == empleadoActual.HorarioId);

                        if (horarioAsignado != null)
                        {
                            horaEntradaEsperada = horarioAsignado.HoraEntrada;
                        }
                    }

                    // Margen de tolerancia de 10 minutos
                    TimeSpan limiteTolerancia = horaEntradaEsperada.Add(TimeSpan.FromMinutes(10));

                    if (horaChequeo > limiteTolerancia)
                    {
                        estadoPuntualidad = "RETARDO";
                    }

                    // 📝 5. Crear la nueva fila de asistencia para el día
                    Asistencia nuevaAsistencia = new Asistencia
                    {
                        Nombre = nombreEmpleado,
                        Fecha = fechaHoyTexto,
                        HoraEntrada = horaTexto,
                        LatitudEntrada = ubicacion.Lat,
                        LongitudEntrada = ubicacion.Lon,
                        Estado = estadoPuntualidad
                    };

                    ConexionSQLite.Database.Insert(nuevaAsistencia);
                    System.Diagnostics.Debug.WriteLine($"✅ Entrada guardada ({estadoPuntualidad}): {horaTexto}");

                    EnviarNotificacionPushLocal(
                        $"¡Entrada Registrada ({estadoPuntualidad})! 🕒",
                        $"Hola {nombreEmpleado}, registraste tu entrada a las {horaTexto}.");
                }
                else if (tipo == "SALIDA")
                {
                    if (registroHoy == null)
                    {
                        // ⚠️ Caso excepcional: El empleado no marcó entrada en la mañana pero quiere marcar salida
                        Asistencia nuevaAsistenciaSalida = new Asistencia
                        {
                            Nombre = nombreEmpleado,
                            Fecha = fechaHoyTexto,
                            HoraEntrada = horaTexto,
                            LatitudEntrada = ubicacion.Lat,
                            LongitudEntrada = ubicacion.Lon,
                            Estado = "SIN ENTRADA" // Queda registrado que no tuvo marca de entrada
                        };

                        ConexionSQLite.Database.Insert(nuevaAsistenciaSalida);
                        System.Diagnostics.Debug.WriteLine($"✅ Salida guardada directamente (Sin Entrada): {horaTexto}");
                    }
                    else
                    {
                        // 🔄 6. Actualizamos el renglón existente añadiendo la salida
                        registroHoy.HoraSalida = horaTexto;
                        registroHoy.LatitudSalida = ubicacion.Lat;
                        registroHoy.LongitudSalida = ubicacion.Lon;

                        ConexionSQLite.Database.Update(registroHoy);
                        System.Diagnostics.Debug.WriteLine($"✅ Salida actualizada en el registro de hoy: {horaTexto}");
                    }

                    EnviarNotificacionPushLocal(
                        "¡Buen Trabajo! 🌟",
                        $"Salida marcada con éxito a las {horaTexto}. ¡Nos vemos mañana!");
                }

                await MostrarAvisoExitoso(tipo, horaTexto);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Error al registrar asistencia unificada: " + ex.Message);
            }
        }

        private void btnAbrirReportes_Click(object sender, RoutedEventArgs e)
        {
            var ventanaReportes = new ReportesSegurosWindow();
            ventanaReportes.Activate();
        }

        private async System.Threading.Tasks.Task MostrarAvisoExitoso(string tipo, string hora)
        {
            System.Diagnostics.Debug.WriteLine($"¡Operación de {tipo} finalizada a las {hora}! ⭐");
            await System.Threading.Tasks.Task.Delay(100);
        }

        private void EnviarNotificacionPushLocal(string titulo, string mensaje)
        {
            try
            {
                new ToastContentBuilder()
                    .AddText(titulo)
                    .AddText(mensaje)
                    .Show();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Error al lanzar notificación: " + ex.Message);
            }
        }

        private async System.Threading.Tasks.Task<(double Lat, double Lon)> ObtenerUbicacionActual()
        {
            try
            {
                Geolocator localizador = new Geolocator();
                Geoposition posicion = await localizador.GetGeopositionAsync();
                return (posicion.Coordinate.Point.Position.Latitude, posicion.Coordinate.Point.Position.Longitude);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ No se pudo acceder al GPS físico. Usando coordenadas por defecto.");
                return (18.6016, -98.4683);
            }
        }
    }
}