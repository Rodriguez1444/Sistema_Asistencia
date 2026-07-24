using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;


namespace Sistema_Asistencia
{
    [Table("Horarios")]
    internal class Horarios
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Descripcion { get; set; } // Ejemplo: "Turno Matutino"

        public TimeSpan HoraEntrada { get; set; }  // Ejemplo: 09:00 AM
        public TimeSpan HoraSalida { get; set; }   // Ejemplo: 06:00 PM
    }
}
