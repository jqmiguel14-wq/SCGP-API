using SCGP.Application.DTOs.TipoPago;

namespace SCGP.Application.Interface.Service
{
    public interface ITipoPagoService
    {
        Task<TipoPagoDto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<TipoPagoDto>> ObtenerTiposPagoDtosAsync(int pagina, int tamaño);
        Task<IEnumerable<TipoPagoDto>> BuscarTiposPagoDtosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        Task<TipoPagoDto> CrearAsync(TipoPagoCrearDto dto);
        Task<TipoPagoDto> ActualizarAsync(int id, TipoPagoEditarDto dto);
    }
}
