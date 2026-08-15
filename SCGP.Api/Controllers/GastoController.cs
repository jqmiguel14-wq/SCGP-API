using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCGP.Api.Request;
using SCGP.Application.DTOs.Gasto;
using SCGP.Application.Interface.Service;
using SCGP.Application.Response;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GastoController : ControllerBase
    {
        private readonly IGastoService _service;
        private readonly IMapper _mapper;

        public GastoController(IGastoService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<RespuestaPaginada<GastoDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            // 1. Extraer el ID del usuario del Token (Claim NameIdentifier)
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("No se pudo identificar al usuario.");

            int usuarioIdLogueado = int.Parse(userIdClaim.Value);

            // 2. Verificar el rol real desde el Token
            bool esAdmin = User.IsInRole("Admin");

            if (esAdmin)
            {
                // El administrador ve todos los gastos del sistema
                var registros = await _service.ObtenerGastosDtosAsync(pagina, tamaño);
                var total = await _service.ContarAsync();
                return Ok(new RespuestaPaginada<GastoDto>(registros, total, pagina, tamaño));
            }
            else
            {
                // El cliente solo ve sus propios gastos (Aislamiento de datos)
                var registros = await _service.ObtenerGastosPorUsuarioDtosAsync(usuarioIdLogueado, pagina, tamaño);
                var total = await _service.ContarPorUsuarioAsync(usuarioIdLogueado);
                return Ok(new RespuestaPaginada<GastoDto>(registros, total, pagina, tamaño));
            }
        }

        [HttpGet("mi-total")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<decimal>> ObtenerMiTotal()
        {
            var userIdClaim =
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier);


            if (userIdClaim == null ||
                !int.TryParse(userIdClaim.Value, out int usuarioId))
            {
                return Unauthorized(
                    "No se pudo identificar al usuario.");
            }


            var total =
                await _service
                .ObtenerTotalPorUsuarioAsync(usuarioId);


            return Ok(total);
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<RespuestaPaginada<GastoDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            // 1. Extraer el ID del usuario del Token JWT
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("No se pudo identificar al usuario.");

            int usuarioIdLogueado = int.Parse(userIdClaim.Value);

            // 2. Verificar si el usuario tiene el rol de Admin
            bool esAdmin = User.IsInRole("Admin");

            if (esAdmin)
            {
                // El Administrador busca en todos los gastos del sistema
                var registros = await _service.BuscarGastosDtosAsync(valor, pagina, tamaño);
                var total = await _service.ContarBusquedaAsync(valor);
                return Ok(new RespuestaPaginada<GastoDto>(registros, total, pagina, tamaño));
            }
            else
            {
                // El Cliente busca solo entre sus propios gastos (Aislamiento)
                var registros = await _service.BuscarGastosPorUsuarioDtosAsync(usuarioIdLogueado, valor, pagina, tamaño);
                var total = await _service.ContarBusquedaPorUsuarioAsync(usuarioIdLogueado, valor);
                return Ok(new RespuestaPaginada<GastoDto>(registros, total, pagina, tamaño));
            }
        }

        [HttpGet("{id:int}", Name = "ObtenerGasto")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<GastoDto>> ObtenerGasto(int id)
        {
            // 1. Obtenemos el registro (asegúrate que el servicio devuelva el DTO o busca el objeto base)
            var registro = await _service.ObtenerPorIdAsync(id);
            if (registro == null) return NotFound();

            // 2. Extraer el ID del usuario del Token
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            // 3. VALIDACIÓN DE SEGURIDAD
            // Si el DTO no tiene UsuarioId, podrías necesitar un método en el service: _service.EsPropietario(id, userId)
            // O asegurar que tu DTO incluya el UsuarioId para esta validación.
            if (!User.IsInRole("Admin") && registro.UsuarioId != userId)
            {
                return Forbid();
            }

            return Ok(registro);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<GastoDto>> Crear([FromBody] GastoCrearRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Extraer el ID real del usuario desde el Token
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            var dato = new GastoCrearDto
            {
                Descripcion = request.Descripcion,
                Monto = request.Monto,
                Fecha = request.Fecha,
                CategoriaId = request.CategoriaId,
                TipoPagoId = request.TipoPagoId,
                UsuarioId = userId
            };

            var registroCreado = await _service.CrearAsync(dato);
            return CreatedAtRoute("ObtenerGasto", new { id = registroCreado.Id }, registroCreado);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<GastoDto>> Editar(int id, [FromBody] GastoEditarRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Seguridad: Verificar pertenencia antes de editar
            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            if (!User.IsInRole("Admin") && registroExistente.UsuarioId != userId) return Forbid();

            var dato = new GastoEditarDto
            {
                Descripcion = request.Descripcion,
                Monto = request.Monto,
                Fecha = request.Fecha,
                CategoriaId = request.CategoriaId,
                TipoPagoId = request.TipoPagoId
            };

            var registroActualizado = await _service.ActualizarAsync(id, dato);
            return Ok(registroActualizado);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<IActionResult> Eliminar(int id)
        {
            // Seguridad: Verificar pertenencia antes de borrar
            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            if (!User.IsInRole("Admin") && registroExistente.UsuarioId != userId) return Forbid();

            await _service.EliminarAsync(id);
            return NoContent();
        }
    }
}
