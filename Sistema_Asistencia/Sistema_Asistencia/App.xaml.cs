using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Sistema_Asistencia
{
    public partial class App : Application
    {
        private Window m_window;

        public App()
        {
            // 🟢 Esto dejará de marcar error en cuanto las librerías de arriba estén limpias
            this.InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            
            ConexionSQLite.Inicializar();

            ConexionSQLite.Database.DropTable<Asistencia>();
            ConexionSQLite.Database.DropTable<Empleados>();

            
            ConexionSQLite.Database.CreateTable<Asistencia>();
            ConexionSQLite.Database.CreateTable<Empleados>();

            //ConexionSQLite.Database.DropTable<Asistencia>();

           
            int totalPersonas = 0;
            try
            {
                // Contamos los registros usando tu tabla Empleado o Asistencia (según corresponda)
                var lista = ConexionSQLite.Database.Table<Empleados>().ToList();
                totalPersonas = lista.Count;
            }
            catch (Exception)
            {
                // Si la tabla no existe o está vacía, dejamos el total en 0
                totalPersonas = 0;
            }

            // 🚀 DECISIÓN INTELIGENTE DE INICIO:
            if (totalPersonas > 0)
            {
                // Si ya hay alguien registrado, abrimos directo la ventana de asistencia
                m_window = new AsistenciaWindow();
                m_window.Activate();
            }
            else
            {
                // Si no hay nadie, abrimos el formulario de registro por primera vez
                m_window = new MainWindow();
                m_window.Activate();
            }
        }
    }
}
