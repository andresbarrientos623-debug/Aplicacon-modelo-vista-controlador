using Microsoft.EntityFrameworkCore;
using MVC_Aplicacion.Models;

namespace MVC_Aplicacion.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> TBLEMPLEADO { get; set; }
        public DbSet<Cliente> TBLCLIENTES { get; set; }

        public DbSet<Producto> TBLPRODUCTOS { get; set; }
    }
}