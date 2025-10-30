using System.ComponentModel.DataAnnotations;

namespace ProyectoNomina.Modelos.Dtos
{
    public class EmpleadoDTO
    {
        public class Empleado
        {
            public int Id { get; set; }
            [Required(ErrorMessage = "El Nombre es obligartorio")]
            [MaxLength(20, ErrorMessage = "El Nombre debe ser de maximo 20 caracteres")]
            public string Nombre { get; set; }
            [Required(ErrorMessage = "El campo Paterno es obligartorio")]
            [MaxLength(20, ErrorMessage = "El campo Paterno debe ser de maximo 20 caracteres")]
            public string Paterno { get; set; }
            [Required(ErrorMessage = "El campo Materno es obligartorio")]
            [MaxLength(20, ErrorMessage = "El campo Materno debe ser de maximo 20 caracteres")]
            public string Materno { get; set; }
            [Required(ErrorMessage = "El campo RFC es obligartorio")]
            [MaxLength(15, ErrorMessage = "El camp RFC debe ser de maximo 15 caracteres")]
            public string RFC { get; set; }
            [Required(ErrorMessage = "El campo Puesto es obligartorio")]
            [MaxLength(15, ErrorMessage = "El campo Puesto debe ser de maximo 15 caracteres")]
            public string Puesto { get; set; }
            [Required(ErrorMessage = "El campo Salario es obligartorio")]
            public string Salario { get; set; }
            public string Telefono { get; set; }
        }
    }
}
