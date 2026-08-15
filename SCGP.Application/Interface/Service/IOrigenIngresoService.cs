using SCGP.Application.DTOs.OrigenIngreso;

namespace SCGP.Application.Interface.Service
{
    public interface IOrigenIngresoService
    {
        Task<OrigenIngresoDto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<OrigenIngresoDto>> ObtenerOrigenesIngresoDtosAsync(int pagina, int tamaño);
        Task<IEnumerable<OrigenIngresoDto>> BuscarOrigenesIngresoDtosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        Task<OrigenIngresoDto> CrearAsync(OrigenIngresoCrearDto dto);
        Task<OrigenIngresoDto> ActualizarAsync(int id, OrigenIngresoEditarDto dto);
        Task EliminarAsync(int id);
    }
}
