using SCGP.Domain.Entities;

namespace SCGP.Application.Interface.Repository
{
    public interface IGastoRepository
    {
        Task<Gasto?> ObtenerPorIdAsync(int id);

        // Admin
        Task<IEnumerable<Gasto>> ObtenerGastosAsync(int pagina, int tamaño);
        Task<IEnumerable<Gasto>> BuscarGastosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        // Usuarios
        Task<IEnumerable<Gasto>> ObtenerGastosPorUsuarioAsync(int usuarioId, int pagina, int tamaño);
        Task<IEnumerable<Gasto>> BuscarGastosPorUsuarioAsync(int usuarioId, string valor, int pagina, int tamaño);
        Task<int> ContarPorUsuarioAsync(int usuarioId);
        Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor);
        Task<decimal> ObtenerTotalPorUsuarioAsync(int usuarioId);

        Task CrearAsync(Gasto gasto);
        Task ActualizarAsync(Gasto gasto);
        Task EliminarAsync(Gasto gasto);
    }
}
