using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCGP.Api.Request;
using SCGP.Application.DTOs.Categoria;
using SCGP.Application.Interface.Service;
using SCGP.Application.Response;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Requiere estar logueado para cualquier acción
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _service;
        private readonly IMapper _mapper;

        public CategoriaController(ICategoriaService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Usuario")] // Ambos pueden ver las categorías
        public async Task<ActionResult<RespuestaPaginada<CategoriaDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var registros = await _service.ObtenerCategoriasDtosAsync(pagina, tamaño);
            var total = await _service.ContarAsync();
            return Ok(new RespuestaPaginada<CategoriaDto>(registros, total, pagina, tamaño));
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Admin, Usuario")] // Ambos pueden buscar categorías
        public async Task<ActionResult<RespuestaPaginada<CategoriaDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamaño = 10)
        {
            var registros = await _service.BuscarCategoriasDtosAsync(valor, pagina, tamaño);
            var total = await _service.ContarBusquedaAsync(valor);
            return Ok(new RespuestaPaginada<CategoriaDto>(registros, total, pagina, tamaño));
        }

        [HttpGet("{id:int}", Name = "ObtenerCategoria")]
        [Authorize(Roles = "Admin, Usuario")]
        public async Task<ActionResult<CategoriaDto>> ObtenerCategoria(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            if (registro == null) return NotFound("La categoría no existe.");
            return Ok(registro);
        }

        // --- SOLO EL ADMIN PUEDE MODIFICAR ---

        [HttpPost]
        [Authorize(Roles = "Admin")] // Solo Admin crea categorías
        public async Task<ActionResult<CategoriaDto>> Crear([FromBody] CategoriaCrearRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dato = new CategoriaCrearDto
            {
                NombreCategoria = request.NombreCategoria,
                Descripcion = request.Descripcion
            };

            var registroCreado = await _service.CrearAsync(dato);
            return CreatedAtRoute("ObtenerCategoria", new { id = registroCreado.Id }, registroCreado);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")] // Solo Admin edita categorías
        public async Task<ActionResult<CategoriaDto>> Editar(int id, [FromBody] CategoriaEditarRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var registroExistente = await _service.ObtenerPorIdAsync(id);
            if (registroExistente == null) return NotFound();

            var dato = new CategoriaEditarDto
            {
                NombreCategoria = request.NombreCategoria,
                Descripcion = request.Descripcion
            };

            var registroActualizado = await _service.ActualizarAsync(id, dato);
            return Ok(registroActualizado);
        }

        // --- SOLO EL ADMIN PUEDE ELIMINAR ---

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _service.EliminarAsync(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
