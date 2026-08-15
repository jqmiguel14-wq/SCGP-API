using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCGP.Api.Request;
using SCGP.Application.DTOs.Ingreso;
using SCGP.Application.Interface.Service;
using SCGP.Application.Response;
using System.Security.Claims;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, Usuario")] 
    public class IngresoController : ControllerBase
    {
        private readonly IIngresoService _service;
        private readonly IMapper _mapper;

        public IngresoController(IIngresoService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaPaginada<IngresoDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool esAdmin = User.IsInRole("Admin");

            if (esAdmin)
            {
                var registros = await _service.ObtenerIngresosDtosAsync(pagina, tamaño);
                var total = await _service.ContarAsync();
                return Ok(new RespuestaPaginada<IngresoDto>(registros, total, pagina, tamaño));
            }
            else
            {
                var registros = await _service.ObtenerIngresosPorUsuarioDtosAsync(userId, pagina, tamaño);
                var total = await _service.ContarPorUsuarioAsync(userId);
                return Ok(new RespuestaPaginada<IngresoDto>(registros, total, pagina, tamaño));
            }
        }

        [HttpGet("mi-total")]
        public async Task<ActionResult<decimal>> ObtenerMiTotal()
        {
            var userIdClaim =
                User.FindFirst(
                    ClaimTypes.NameIdentifier);


            if (userIdClaim == null ||
                !int.TryParse(
                    userIdClaim.Value,
                    out int usuarioId))
            {
                return Unauthorized(
                    "No se pudo identificar al usuario.");
            }


            var total =
                await _service
                .ObtenerTotalPorUsuarioAsync(
                    usuarioId);


            return Ok(total);
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<RespuestaPaginada<IngresoDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool esAdmin = User.IsInRole("Admin");

            if (esAdmin)
            {
                var registros = await _service.BuscarIngresosDtosAsync(valor, pagina, tamaño);
                var total = await _service.ContarBusquedaAsync(valor);
                return Ok(new RespuestaPaginada<IngresoDto>(registros, total, pagina, tamaño));
            }
            else
            {
                var registros = await _service.BuscarIngresosPorUsuarioDtosAsync(userId, valor, pagina, tamaño);
                var total = await _service.ContarBusquedaPorUsuarioAsync(userId, valor);
                return Ok(new RespuestaPaginada<IngresoDto>(registros, total, pagina, tamaño));
            }
        }

        [HttpGet("{id:int}", Name = "ObtenerIngreso")]
        public async Task<ActionResult<IngresoDto>> ObtenerIngreso(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            if (registro == null) return NotFound("El ingreso solicitado no existe.");

            // Validación de seguridad: solo el dueño o el admin pueden verlo
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (!User.IsInRole("Admin") && registro.UsuarioId != userId) return Forbid();

            return Ok(registro);
        }

        [HttpPost]
        public async Task<ActionResult<IngresoDto>> Crear([FromBody] IngresoCrearRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var dato = new IngresoCrearDto
            {
                Monto = request.Monto,
                Descripcion = request.Descripcion,
                Fecha = request.Fecha,
                OrigenIngresoId = request.OrigenIngresoId,
                UsuarioId = userId
            };

            var registroCreado = await _service.CrearAsync(dato);
            return CreatedAtRoute("ObtenerIngreso", new { id = registroCreado.Id }, registroCreado);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<IngresoDto>> Editar(int id, [FromBody] IngresoEditarRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            // Seguridad: Solo el dueño o admin puede editar
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (!User.IsInRole("Admin") && registroExistente.UsuarioId != userId) return Forbid();

            var dato = new IngresoEditarDto
            {
                Monto = request.Monto,
                Descripcion = request.Descripcion,
                Fecha = request.Fecha,
                OrigenIngresoId = request.OrigenIngresoId
            };

            var registroActualizado = await _service.ActualizarAsync(id, dato);
            return Ok(registroActualizado);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            // Seguridad: Solo el dueño o admin puede eliminar
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (!User.IsInRole("Admin") && registroExistente.UsuarioId != userId) return Forbid();

            await _service.EliminarAsync(id);
            return NoContent();
        }
    }
}
