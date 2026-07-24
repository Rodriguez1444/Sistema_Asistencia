using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Asistencia
{
    [Table("Permisos")]
    class Permisos
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int EmpleadoId { get; set; }
        public string NombreEmpleado { get; set; }
        public string Fecha { get; set; }
        public string Motivo { get; set; }
        public string Estado { get; set; }
    }
}
