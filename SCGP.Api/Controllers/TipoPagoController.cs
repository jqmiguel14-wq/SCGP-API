using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCGP.Api.Request;
using SCGP.Application.DTOs.TipoPago;
using SCGP.Application.Interface.Service;
using SCGP.Application.Response;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TipoPagoController : ControllerBase
    {
        private readonly ITipoPagoService _service;
        private readonly IMapper _mapper;

        public TipoPagoController(ITipoPagoService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<RespuestaPaginada<TipoPagoDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var registros = await _service.ObtenerTiposPagoDtosAsync(pagina, tamaño);
            var total = await _service.ContarAsync();
            return Ok(new RespuestaPaginada<TipoPagoDto>(registros, total, pagina, tamaño));
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<RespuestaPaginada<TipoPagoDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var registros = await _service.BuscarTiposPagoDtosAsync(valor, pagina, tamaño);
            var total = await _service.ContarBusquedaAsync(valor);
            return Ok(new RespuestaPaginada<TipoPagoDto>(registros, total, pagina, tamaño));
        }

        [HttpGet("{id:int}", Name = "ObtenerTipoPago")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<TipoPagoDto>> ObtenerTipoPago(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            if (registro == null) return NotFound("El tipo de pago no existe.");
            return Ok(registro);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TipoPagoDto>> Crear([FromBody] TipoPagoCrearRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dato = new TipoPagoCrearDto
            {
                Nombre = request.Nombre,
                Activo = request.Activo
            };

            var registroCreado = await _service.CrearAsync(dato);
            return CreatedAtRoute("ObtenerTipoPago", new { id = registroCreado.Id }, registroCreado);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TipoPagoDto>> Editar(int id, [FromBody] TipoPagoEditarRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            var dato = new TipoPagoEditarDto
            {
                Nombre = request.Nombre,
                Activo = request.Activo
            };

            var registroActualizado = await _service.ActualizarAsync(id, dato);
            return Ok(registroActualizado);
        }
    }
}
