namespace SCGP.Application.DTOs.Usuario
{
    public class UsuarioResumenDto
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public decimal TotalIngresos { get; set; }

        public decimal TotalGastos { get; set; }

        public decimal Balance { get; set; }
    }
}