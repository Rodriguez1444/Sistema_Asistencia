using CommunityToolkit.WinUI.Notifications;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Sistema_Asistencia;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

namespace Sistema_Asistencia
{
    public sealed partial class ReportesSegurosWindow : Window
    {
        private List<Asistencia> listaOriginal = new List<Asistencia>();

        public ReportesSegurosWindow()
        {
            this.InitializeComponent();
            // 1. Primero evaluamos faltas automáticas
            VerificarFaltasDelDia();
            // 2. Después cargamos la tabla ya con las faltas incluidas
            CargarTablaAsistencias();
        }

        private void CargarTablaAsistencias()
        {
            try
            {
                if (ConexionSQLite.Database != null)
                {
                    listaOriginal = ConexionSQLite.Database.Table<Asistencia>().ToList();
                    lvAsistencias.ItemsSource = listaOriginal;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Error al cargar la tabla de asistencias: " + ex.Message);
            }
        }

        private void VerificarFaltasDelDia()
        {
            try
            {
                if (ConexionSQLite.Database == null) return;

                var todosLosEmpleados = ConexionSQLite.Database.Table<Empleados>().ToList();
                string fechaHoyTexto = DateTime.Today.ToString("dd/MM/yyyy");

                var asistenciasHoy = ConexionSQLite.Database.Table<Asistencia>()
                    .Where(a => a.Fecha == fechaHoyTexto)
                    .ToList();

                var permisosHoy = ConexionSQLite.Database.Table<Permisos>()
                    .Where(p => p.Fecha == fechaHoyTexto)
                    .ToList();

                bool huboNuevasFaltas = false;

                // Recorremos todos los empleados guardados
                foreach (var empleado in todosLosEmpleados)
                {
                    string nombreCompleto = $"{empleado.Nombre} {empleado.ApellidoPaterno}";

                    // Revisamos si ya tiene registro hoy (se haya marcado asistencia o falta previa)
                    bool yaTieneRegistro = asistenciasHoy.Any(a => a.Nombre == nombreCompleto);

                    // Revisamos si tiene permiso aprobado
                    bool tienePermiso = permisosHoy.Any(p => p.NombreEmpleado == nombreCompleto && p.Estado == "APROBADO");

                    // 🔴 Si NO tiene registro y NO tiene permiso -> FALTA AUTOMÁTICA
                    if (!yaTieneRegistro && !tienePermiso)
                    {
                        // 🔔 1. Notificación Toast en pantalla
                        new ToastContentBuilder()
                            .AddText("⚠️ Alerta de Inasistencia Automática")
                            .AddText($"El empleado {nombreCompleto} ha registrado FALTA el día de hoy.")
                            .Show();

                        // 📝 2. Guardar FALTA en SQLite
                        var registroFalta = new Asistencia
                        {
                            Nombre = nombreCompleto,
                            Fecha = fechaHoyTexto,
                            HoraEntrada = "SIN REGISTRO",
                            HoraSalida = "SIN REGISTRO",
                            LatitudEntrada = 0,
                            LongitudEntrada = 0,
                            Estado = "FALTA"
                        };

                        ConexionSQLite.Database.Insert(registroFalta);
                        huboNuevasFaltas = true;
                    }
                    else if (!yaTieneRegistro && tienePermiso)
                    {
                        System.Diagnostics.Debug.WriteLine($"ℹ️ El empleado {nombreCompleto} no asistió pero tiene permiso aprobado.");
                    }
                }

                // Si se generó alguna falta nueva, refrescamos la lista
                if (huboNuevasFaltas)
                {
                    CargarTablaAsistencias();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Error al verificar faltas: " + ex.Message);
            }
        }

        private void btnVerMapa_Click(object sender, RoutedEventArgs e)
        {
            var boton = sender as Button;
            var registroSeleccionado = boton.DataContext as Asistencia;

            if (registroSeleccionado != null)
            {
                double latitud = registroSeleccionado.LatitudEntrada;
                double longitud = registroSeleccionado.LongitudEntrada;

                string urlMapa = $"https://www.google.com/maps?q={latitud},{longitud}";
                webMapas.Source = new Uri(urlMapa);
            }
        }

        private void btnRegresar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            string textoBusqueda = txtBuscar.Text.ToLower().Trim();
            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                lvAsistencias.ItemsSource = listaOriginal;
            }
            else
            {
                var registrosFiltrados = listaOriginal
                    .Where(asistencia => asistencia.Nombre != null && asistencia.Nombre.ToLower().Contains(textoBusqueda))
                    .ToList();

                lvAsistencias.ItemsSource = registrosFiltrados;
            }
        }

        private async void btnGuardarPermiso_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fechaTexto = dtpFechaPermiso.Date.HasValue
                    ? dtpFechaPermiso.Date.Value.DateTime.ToString("dd/MM/yyyy")
                    : DateTime.Today.ToString("dd/MM/yyyy");

                var nuevoPermiso = new Permisos
                {
                    NombreEmpleado = txtNombreEmpleado.Text,
                    Fecha = fechaTexto,
                    Motivo = txtMotivo.Text,
                    Estado = "APROBADO"
                };

                ConexionSQLite.Database.Insert(nuevoPermiso);
                ContentDialog dialogo = new ContentDialog
                {
                    Title = "Permiso Guardado",
                    Content = $"El permiso para {nuevoPermiso.NombreEmpleado} ha sido guardado con éxito.",
                    CloseButtonText = "Entendido",
                    XamlRoot = this.Content.XamlRoot
                };

                await dialogo.ShowAsync();

                txtNombreEmpleado.Text = "";
                txtMotivo.Text = "";

                System.Diagnostics.Debug.WriteLine("✅ Permiso guardado con éxito.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Error al guardar permiso: " + ex.Message);
            }
        }
    }
}