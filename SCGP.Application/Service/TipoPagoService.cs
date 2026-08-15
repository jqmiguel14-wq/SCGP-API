using AutoMapper;
using SCGP.Application.DTOs.TipoPago;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;
using SCGP.Domain.Entities;

namespace SCGP.Application.Service
{
    public class TipoPagoService : ITipoPagoService
    {
        private readonly ITipoPagoRepository _repository;
        private readonly IMapper _mapper;

        public TipoPagoService(ITipoPagoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<TipoPagoDto> ActualizarAsync(int id, TipoPagoEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new InvalidOperationException("Tipo de Pago no encontrado");

            _mapper.Map(dto, registro);

            await _repository.ActualizarAsync(registro);

            return _mapper.Map<TipoPagoDto>(registro);
        }

        public async Task<IEnumerable<TipoPagoDto>> BuscarTiposPagoDtosAsync(string valor, int pagina, int tamaño)
        {
            var registros = await _repository.BuscarTiposPagoAsync(valor, pagina, tamaño);
            return _mapper.Map<IEnumerable<TipoPagoDto>>(registros);
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            return await _repository.ContarBusquedaAsync(valor);
        }

        public async Task<TipoPagoDto> CrearAsync(TipoPagoCrearDto dto)
        {
            if (await _repository.ExisteNombreAsync(dto.Nombre))
                throw new InvalidOperationException("Ya existe un Tipo de Pago con el mismo nombre");

            var entidad = _mapper.Map<TipoPago>(dto);

            await _repository.CrearAsync(entidad);

            return _mapper.Map<TipoPagoDto>(entidad);
        }

        public async Task<IEnumerable<TipoPagoDto>> ObtenerTiposPagoDtosAsync(int pagina, int tamaño)
        {
            var registros = await _repository.ObtenerTiposPagoAsync(pagina, tamaño);
            return _mapper.Map<IEnumerable<TipoPagoDto>>(registros);
        }

        public async Task<TipoPagoDto?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor que cero.", nameof(id));

            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new KeyNotFoundException("Tipo de Pago no encontrado");

            return _mapper.Map<TipoPagoDto>(registro);
        }
    }
}
