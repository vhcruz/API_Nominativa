using NominativaProject.Modelos;

namespace NominativaProject.Repositorio.IRepositorio
{
    public interface IEmpleadoRepositorio
    {
        ICollection<Empleado> GetEmpleados();
        Empleado GetEmpleado(int IdEmpleado);

        bool ExisteEmpleado(int IdEmpleado);

        bool ExisteEmpleado(string nombreEmpleado);

        bool CrearEmpleado(Empleado empleado);

        bool ActualizarEmpleado(Empleado empleado);

        bool BorrarEmpleado(Empleado empleado);

        bool Guardar();
    }
}
