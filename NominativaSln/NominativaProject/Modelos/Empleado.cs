using System.ComponentModel.DataAnnotations;

namespace NominativaProject.Modelos
{
    public class Empleado
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Paterno { get; set; }
        [Required]
        public string Materno { get; set; }
        [Required]
        public string RFC { get; set; }
        [Required]
        public string Puesto { get; set; }
        [Required]
        public string Salario { get; set; }
        [Required]
        public string Telefono { get; set; }
    }
}
