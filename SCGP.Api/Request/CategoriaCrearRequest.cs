using System.ComponentModel.DataAnnotations;

namespace SCGP.Api.Request
{
    public class CategoriaCrearRequest
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [MaxLength(50, ErrorMessage  = "El nombre de la categoría no debe exceder los 50 caracteres")]
        public string NombreCategoria { get; set; } = string.Empty;

        [MaxLength(300, ErrorMessage = "La descripción no debe exceder los 300 caracteres")]
        public string? Descripcion { get; set; }
    }
}
