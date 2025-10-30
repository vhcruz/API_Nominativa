using AutoMapper;
using ProyectoNomina.Modelos;
using ProyectoNomina.Modelos.Dtos;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProyectoNomina.EmpleadosMapper
{
    public class EmpleadosMapper : Profile
    {
        public EmpleadosMapper()
        {
            CreateMap<Empleado, EmpleadoDTO>().ReverseMap();
            CreateMap<Empleado, CrearEmpleadoDTO>().ReverseMap();
        }
    }
}

