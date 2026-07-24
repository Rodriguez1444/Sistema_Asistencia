using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System.IO;

namespace Sistema_Asistencia
{
    public static class ConexionSQLite
    {
        public static SQLiteConnection Database;
        
            public static void Inicializar()
        {
            if (Database != null) return;

            string rutaCarpeta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string rutaBaseDatos = Path.Combine(rutaCarpeta, "Asistencia_Nueva.db");

            Database = new SQLiteConnection(rutaBaseDatos);

            Database.CreateTable<Empleados>();
            Database.CreateTable<Asistencia>();
            Database.CreateTable<Horarios>();
            Database.CreateTable<Permisos>();

        }
        }
    }
    

