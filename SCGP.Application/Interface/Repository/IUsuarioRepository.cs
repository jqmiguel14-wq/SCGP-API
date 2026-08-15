
using SCGP.Domain.Entities;

namespace SCGP.Application.Interface.Repository
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Usuario>> ObtenerTodosAsync(int pagina, int tamano);
        Task<int> ContarAsync();
        Task<IEnumerable<Usuario>> ObtenerUsuariosConMovimientosAsync(
            int pagina,
            int tamano);
    }
}
