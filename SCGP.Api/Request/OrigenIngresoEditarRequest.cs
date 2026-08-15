using System.ComponentModel.DataAnnotations;

namespace SCGP.Api.Request
{
    public class OrigenIngresoEditarRequest
    {
        [Required(ErrorMessage = "El nombre del origen de ingreso es obligatorio")]
        [MaxLength(50, ErrorMessage = "El nombre no debe exceder los 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
