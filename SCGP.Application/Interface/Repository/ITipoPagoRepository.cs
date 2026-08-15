using SCGP.Domain.Entities;

namespace SCGP.Application.Interface.Repository
{
    public interface ITipoPagoRepository
    {
        Task<TipoPago?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<TipoPago>> ObtenerTiposPagoAsync(int pagina, int tamaño);
        Task<IEnumerable<TipoPago>> BuscarTiposPagoAsync(string valor, int pagina, int tamaño);
        Task<bool> ExisteNombreAsync(string nombre);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        Task CrearAsync(TipoPago tipoPago);
        Task ActualizarAsync(TipoPago tipoPago);
    }
}
