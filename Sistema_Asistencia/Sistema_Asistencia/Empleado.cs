using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;


[Table("Empleados")]
public class Empleados
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nombre { get; set; }

    public string ApellidoPaterno { get; set; }

    public string ApellidoMaterno { get; set; }

    public string HoraRegistro { get; set; }

    public string Genero { get; set; }

    public int HorarioId { get; set; } // Relación con la tabla Horarios}


}


