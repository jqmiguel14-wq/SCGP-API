
namespace SCGP.Application.DTOs.Usuario
{
    public class UsuarioDto
    {
        public int Id { get; set; } 
        public string UserName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;
    }
}
