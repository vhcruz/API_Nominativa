using Microsoft.EntityFrameworkCore;
using ProyectoNomina.Modelos;
using System.Collections.Generic;

namespace ProyectoNomina.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {

        }
        public DbSet<Empleado> Empleados { get; set; }
    }
}
