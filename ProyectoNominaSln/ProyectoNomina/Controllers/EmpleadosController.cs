using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoNomina.Modelos.Dtos;
using ProyectoNomina.Repositorio.IRepositorio;

namespace ProyectoNomina.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadoRepositorio _ctRepoEmpleado;
        private readonly IMapper _mapper;

        public EmpleadosController(IEmpleadoRepositorio ctRepoEmpleado, IMapper mapper)
        {
            _ctRepoEmpleado = ctRepoEmpleado;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetEmpleados()
        {
            var listaEmpleados = _ctRepoEmpleado.GetEmpleados();
            var listaEmpleadosDTO = new List<EmpleadoDTO>();

            foreach (var lista in listaEmpleados)
            {
                listaEmpleadosDTO.Add(_mapper.Map<EmpleadoDTO>(lista));
            }
            return Ok(listaEmpleadosDTO);
        }
    }


}
