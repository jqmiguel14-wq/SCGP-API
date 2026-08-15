

using SCGP.Application.DTOs.Usuario;

namespace SCGP.Application.Interface.Service
{
    public interface IUsuarioService
    {
        Task<UsuarioDto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<UsuarioDto>> ObtenerTodosAsync(int pagina, int tamano);
        Task<int> ContarAsync();
        Task<IEnumerable<UsuarioResumenDto>> ObtenerResumenUsuariosAsync(
        int pagina,
        int tamano);
    }
}
