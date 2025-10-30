using ProyectoNomina.Data;
using ProyectoNomina.Modelos;
using ProyectoNomina.Repositorio.IRepositorio;
using ProyectoNomina.Data;
using ProyectoNomina.Repositorio.IRepositorio;

namespace ProyectoNomina.Repositorio
{
    public class EmpleadoRepositorio : IEmpleadoRepositorio
    {
        private readonly ApplicationDBContext _dbContextSQL;

        public EmpleadoRepositorio(ApplicationDBContext dBContextSQL)
        {
            _dbContextSQL = dBContextSQL;
        }

        public bool ActualizarEmpleado(Empleado empleado)
        {
            _dbContextSQL.Empleados.Update(empleado);
            return Guardar();
        }

        public bool BorrarEmpleado(Empleado empleado)
        {
            _dbContextSQL.Empleados.Remove(empleado);
            return Guardar();
        }

        public bool CrearEmpleado(Empleado empleado)
        {
            _dbContextSQL.Empleados.Add(empleado);
            return Guardar();
        }

        public bool ExisteEmpleado(int IdEmpleado)
        {
            return _dbContextSQL.Empleados.Any(i => i.Id == IdEmpleado);
        }

        public bool ExisteEmpleado(string nombreEmpleado)
        {
            bool valor = _dbContextSQL.Empleados.Any(i => i.Nombre.ToLower().Trim() == nombreEmpleado.ToLower().Trim());
            return valor;
        }

        public Empleado GetEmpleado(int IdEmpleado)
        {
            return _dbContextSQL.Empleados.FirstOrDefault(i => i.Id == IdEmpleado);
        }

        public ICollection<Empleado> GetEmpleados()
        {
            return _dbContextSQL.Empleados.ToList();
        }

        public bool Guardar()
        {
            return _dbContextSQL.SaveChanges() > 0 ? true : false;
        }
    }
}
