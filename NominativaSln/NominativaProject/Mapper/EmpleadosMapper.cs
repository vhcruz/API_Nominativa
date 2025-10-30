using NominativaProject.Modelos;
using NominativaProject.Modelos.Dtos;
using AutoMapper;

namespace NominativaProject.EmpleadosMapper
{
    public class EmpleadosMapper : Profile
    {
        public EmpleadosMapper() {
            CreateMap<Empleado, EmpleadoDTO>().ReverseMap();
            CreateMap<Empleado, CrearEmpleadoDTO>().ReverseMap();
        }
    }
}

