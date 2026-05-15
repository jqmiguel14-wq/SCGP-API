
using System.ComponentModel.DataAnnotations;

namespace SCGP.Application.DTOs.Usuario
{
    public class UsuarioLoginDto
    {
        [Required(ErrorMessage = "El email del usuario es requerido.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "La contraseña del usuario es requerida.")]
        public string Password { get; set; } = string.Empty;
    }
}
