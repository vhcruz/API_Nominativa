using Microsoft.EntityFrameworkCore;
using NominativaProject.Modelos;

namespace NominativaProject.Data
{
    public class ApplicationDBContext:DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options):base(options)
        {
            
        }
        public DbSet<Empleado> Empleados { get; set; }
    }
}
