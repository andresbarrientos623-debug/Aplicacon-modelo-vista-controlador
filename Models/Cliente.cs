

using System.ComponentModel.DataAnnotations;
namespace MVC_Aplicacion.Models { 
public class Cliente
{
    [Key]
    public int IdCliente { get; set; }

    public string Nombre { get; set; }

    public string Telefono { get; set; }

    public string Correo { get; set; }
}


}