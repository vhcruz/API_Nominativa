using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NominativaProject.Modelos;
using NominativaProject.Modelos.Dtos;
using NominativaProject.Repositorio.IRepositorio;

namespace NominativaProject.Controllers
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

        [HttpGet("{idEmpleado:int}", Name ="GetEmpleado")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetEmpleado(int idEmpleado)
        {
            var itemEmpleado = _ctRepoEmpleado.GetEmpleado(idEmpleado);

            if (itemEmpleado == null)
                return NotFound();

            var itemEmpleadoDto = _mapper.Map<EmpleadoDTO>(itemEmpleado);
            return Ok(itemEmpleadoDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult CrearEmpleado([FromBody] CrearEmpleadoDTO crearEmpleadoDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (crearEmpleadoDTO == null)
            {
                return base.BadRequest(ModelState);
            }
            if (_ctRepoEmpleado.ExisteEmpleado(crearEmpleadoDTO.Nombre))
            {
                ModelState.AddModelError("", "El empleado ya existe");
                return StatusCode(404, ModelState);
            }
            var empleado = _mapper.Map<Empleado>(crearEmpleadoDTO);
            var bGuardar = _ctRepoEmpleado.CrearEmpleado(empleado);
            if (!bGuardar)
            {
                ModelState.AddModelError("", $"Algo salio mal guardando el registro{empleado.Nombre}");
                return StatusCode(404, ModelState);
            }
            return CreatedAtRoute("CrearEmpleado", new { empleadoId = empleado.Id }, empleado);
        }

        [HttpDelete("{empleado:int}", Name = "BorrarEmpleado")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult BorrarEmpleado(int empleadoId)
        {
            if (!_ctRepoEmpleado.ExisteEmpleado(empleadoId))
                return NotFound();

            var empleado = _ctRepoEmpleado.GetEmpleado(empleadoId);

            if (!_ctRepoEmpleado.BorrarEmpleado(empleado))
            {
                ModelState.AddModelError("", $"Algo salio mal borrando el registro{empleado.Nombre}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        [HttpPatch("{empleadoId:int}", Name = "ActualizarPatchEmpleado")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult ActualizarPatchEmpleado(int empleadoId, [FromBody] EmpleadoDTO empleadoDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (empleadoDTO == null || empleadoId != empleadoDTO.Id)
            {
                return base.BadRequest(ModelState);
            }

            var EmpleadoExistente = _ctRepoEmpleado.GetEmpleado(empleadoId);
            if (EmpleadoExistente == null)
                return NotFound($"No se encontró empleado con id {empleadoId}");

            var empleado = _mapper.Map<Empleado>(empleadoDTO);
            if (!_ctRepoEmpleado.ActualizarEmpleado(empleado))
            {
                ModelState.AddModelError("", $"Algo salio mal actualizando el registro{empleado.Nombre}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

    }

    
}
