using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCGP.Api.Request;
using SCGP.Application.DTOs.OrigenIngreso;
using SCGP.Application.Interface.Service;
using SCGP.Application.Response;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrigenIngresoController : ControllerBase
    {
        private readonly IOrigenIngresoService _service;
        private readonly IMapper _mapper;

        public OrigenIngresoController(IOrigenIngresoService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<RespuestaPaginada<OrigenIngresoDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var registros = await _service.ObtenerOrigenesIngresoDtosAsync(pagina, tamaño);
            var total = await _service.ContarAsync();
            return Ok(new RespuestaPaginada<OrigenIngresoDto>(registros, total, pagina, tamaño));
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<RespuestaPaginada<OrigenIngresoDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var registros = await _service.BuscarOrigenesIngresoDtosAsync(valor, pagina, tamaño);
            var total = await _service.ContarBusquedaAsync(valor);
            return Ok(new RespuestaPaginada<OrigenIngresoDto>(registros, total, pagina, tamaño));
        }

        [HttpGet("{id:int}", Name = "ObtenerOrigenIngreso")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<OrigenIngresoDto>> ObtenerOrigenIngreso(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            if (registro == null) return NotFound("El origen de ingreso no existe.");
            return Ok(registro);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<OrigenIngresoDto>> Crear([FromBody] OrigenIngresoCrearRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dato = new OrigenIngresoCrearDto
            {
                Nombre = request.Nombre,
                Activo = request.Activo
            };

            var registroCreado = await _service.CrearAsync(dato);
            return CreatedAtRoute("ObtenerOrigenIngreso", new { id = registroCreado.Id }, registroCreado);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<OrigenIngresoDto>> Editar(int id, [FromBody] OrigenIngresoEditarRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            var dato = new OrigenIngresoEditarDto
            {
                Nombre = request.Nombre,
                Activo = request.Activo
            };

            var registroActualizado = await _service.ActualizarAsync(id, dato);
            return Ok(registroActualizado);
        }

        // ===============================
        // ELIMINAR ORIGEN DE INGRESO
        // ===============================

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var registro =
                await _service.ObtenerPorIdAsync(id);


            if (registro == null)
            {
                return NotFound(
                    "El origen de ingreso no existe.");
            }


            await _service.EliminarAsync(id);


            return NoContent();
        }

    }
}
