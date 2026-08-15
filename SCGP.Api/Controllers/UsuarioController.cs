using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCGP.Application.DTOs.Usuario; // Cambiado de Ecommerce a SCGP
using SCGP.Application.Interface.Service;
using SCGP.Application.Response;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RespuestaPaginada<UsuarioDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.ObtenerTodosAsync(pagina, tamanio);
            var total = await _service.ContarAsync();
            return Ok(new RespuestaPaginada<UsuarioDto>(registros, total, pagina, tamanio));
        }

        [HttpGet("{id}", Name = "ObtenerUsuario")]
        [Authorize(Roles = "Admin")]
        // CORRECCIÓN: Usamos UsuarioDto y el id es int
        public async Task<ActionResult<UsuarioDto>> ObtenerUsuario(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);

            if (registro == null)
            {
                return NotFound();
            }

            return Ok(registro);
        }

        [HttpGet("resumen-financiero")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<
    RespuestaPaginada<UsuarioResumenDto>>>
        ObtenerResumenFinanciero(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanio = 10)
            {
                var registros =
                    await _service
                        .ObtenerResumenUsuariosAsync(
                            pagina,
                            tamanio);


                var total =
                    await _service
                        .ContarAsync();


                return Ok(
                    new RespuestaPaginada<UsuarioResumenDto>(
                        registros,
                        total,
                        pagina,
                        tamanio));
            }
    }
}
