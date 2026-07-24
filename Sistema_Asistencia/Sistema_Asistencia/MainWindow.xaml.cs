using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Sistema_Asistencia
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();

            var appWindow = this.AppWindow;
            if (appWindow != null)
            {
                appWindow.Resize(new Windows.Graphics.SizeInt32(580, 650));
            }

            // 🟢 El constructor se queda limpio. La lógica de contar se ejecuta en App.xaml.cs
            ConexionSQLite.Inicializar();
        }

        private async void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidoPaterno.Text) ||
                string.IsNullOrWhiteSpace(txtApellidoMaterno.Text))
            {
                this.MostrarMensaje("Campos Incompletos", "Por favor, escribe el nombre y ambos apellidos del empleado.");
                return;
            }

            if (cbGenero.SelectedItem == null)
            {
                this.MostrarMensaje("Género no seleccionado", "Por favor selecciona una opción en el campo de Género");
                return;
            }

            string nombre = txtNombre.Text.Trim();
            string apellidoPaterno = txtApellidoPaterno.Text.Trim();
            string apellidoMaterno = txtApellidoMaterno.Text.Trim();

            string horaExactaLlegada = DateTime.Now.ToString("hh:mm tt");

            ComboBoxItem itemSeleccionado = (ComboBoxItem)cbGenero.SelectedItem;
            string genero = itemSeleccionado.Content.ToString();

            Empleados NuevoEmpleado = new Empleados
            {
                Nombre = nombre,
                ApellidoPaterno = apellidoPaterno,
                ApellidoMaterno = apellidoMaterno,
                HoraRegistro = horaExactaLlegada,
                Genero = genero
            };

            try
            {
                ConexionSQLite.Database.Insert(NuevoEmpleado);

                string resumen = $"Empleado: {nombre} {apellidoPaterno} {apellidoMaterno}\n" +
                                 $"Hora Exacta de Registro: {horaExactaLlegada}\n" +
                                 $"Género: {genero}";

                await this.MostrarMensajeAsync("¡Datos Capturados con Éxito!", resumen);

                this.LimpiarFormulario();

                AsistenciaWindow ventanaAsistencia = new AsistenciaWindow();
                ventanaAsistencia.Activate();

                this.Close();
            }
            catch (Exception ex)
            {
                this.MostrarMensaje("Error al guardar", "Hubo un problema al conectar con la base de datos: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = string.Empty;
            txtApellidoPaterno.Text = string.Empty;
            txtApellidoMaterno.Text = string.Empty;
            cbGenero.SelectedItem = null;
        }

        private async void MostrarMensaje(string titulo, string contenido)
        {
            ContentDialog cuadroDialogo = new ContentDialog
            {
                Title = titulo,
                Content = contenido,
                CloseButtonText = "Aceptar",
                XamlRoot = this.Content.XamlRoot
            };
            await cuadroDialogo.ShowAsync();
        }

        private async System.Threading.Tasks.Task MostrarMensajeAsync(string titulo, string contenido)
        {
            ContentDialog cuadroDialogo = new ContentDialog
            {
                Title = titulo,
                Content = contenido,
                CloseButtonText = "Aceptar",
                XamlRoot = this.Content.XamlRoot
            };
            await cuadroDialogo.ShowAsync();
        } // 🎯 Llave de cierre corregida aquí

        // 📊 BOTÓN MAESTRO: Este método ahora sí está libre y listo para abrir tus mapas
        private void btnAbrirReportes_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var ventanaReportes = new ReportesSegurosWindow();
            ventanaReportes.Activate();
        }

        private void btnRegistrarLlegada_Click(object sender, RoutedEventArgs e)
        {
            // Obtenemos al empleado que ya está guardado en el sistema
            string nombreEmpleado = "Empleado Prueba";
            string fechaHoy = DateTime.Today.ToString("dd/MM/yyyy");
            string horaActual = DateTime.Now.ToString("HH:mm");

            var nuevaAsistencia = new Asistencia
            {
                Nombre = nombreEmpleado,
                Fecha = fechaHoy,
                HoraEntrada = horaActual,
                HoraSalida = "--:--",
                LatitudEntrada = 0.0,
                LongitudEntrada = 0.0,
                Estado = "ASISTIÓ"
            };

            // Se guarda en automático
            ConexionSQLite.Database.Insert(nuevaAsistencia);

            // Desactivar o cambiar botón a "Salida"
        }
    }
}