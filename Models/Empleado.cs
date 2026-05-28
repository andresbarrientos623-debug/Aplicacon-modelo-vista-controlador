using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Aplicacion.Models
{
    [Table("TBLEMPLEADO")]
    public class Empleado
    {
        [Key]
        public int IdEmpleado { get; set; }

        public string Nombre { get; set; }

        public string Cargo { get; set; }

        public decimal Salario { get; set; }
    }
}
