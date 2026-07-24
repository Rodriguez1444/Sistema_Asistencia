using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
namespace Sistema_Asistencia
{
    [Table("Asistencia")]
    public class Asistencia

    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

       public string Nombre { get; set; }

        public string Fecha { get; set; }

        public string HoraEntrada { get; set; }
        public double LatitudEntrada { get; set; }
        public double LongitudEntrada { get; set; }

        public string HoraSalida { get; set; }

        public double LatitudSalida { get; set; }

        public double LongitudSalida { get; set; }


        public string Estado { get; set; }
        [Ignore]
        public double Latitud => LatitudEntrada;
        [Ignore]
        public double Longitud => LongitudEntrada;
        [Ignore]
        public string HoraRegistro => HoraEntrada;

    }
}
