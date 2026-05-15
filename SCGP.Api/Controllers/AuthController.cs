using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SCGP.Application.DTOs.Usuario;
using SCGP.Application.Interface.Service;

namespace SCGP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("registro")]
        public async Task<ActionResult<UsuarioDto>> Crear([FromBody] UsuarioRegistroDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var registroCreado = await _service.RegistrarUsuarioAsync(dto);
            return Ok(registroCreado);
        }


        [HttpPost("login")]
        public async Task<ActionResult<UsuarioDto>> Login([FromBody] UsuarioLoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var respuesta = await _service.LoginAsync(dto);
            return Ok(respuesta);
        }


        [HttpPost("refresh")]
        public async Task<ActionResult<UsuarioDto>> Refresh([FromBody] RefreshTokenDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.RefreshtToken))
                return BadRequest("Refresh token requerido");

            var respuesta = await _service.RefreshTokenAsync(dto.RefreshtToken);
            return Ok(respuesta);
        }
    }
}
