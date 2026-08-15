using AutoMapper;
using SCGP.Application.DTOs.Ingreso;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;
using SCGP.Domain.Entities;

namespace SCGP.Application.Service
{
    public class IngresoService : IIngresoService
    {
        private readonly IIngresoRepository _repository;
        private readonly IMapper _mapper;

        public IngresoService(IIngresoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<IngresoDto>> ObtenerIngresosPorUsuarioDtosAsync(int usuarioId, int pagina, int tamaño)
        {
            var registros = await _repository.ObtenerIngresosPorUsuarioAsync(usuarioId, pagina, tamaño);
            return _mapper.Map<IEnumerable<IngresoDto>>(registros);
        }

        public async Task<int> ContarPorUsuarioAsync(int usuarioId) =>
            await _repository.ContarPorUsuarioAsync(usuarioId);

        public async Task<decimal> ObtenerTotalPorUsuarioAsync(
            int usuarioId)
                {
                    return await _repository
                        .ObtenerTotalPorUsuarioAsync(usuarioId);
                }

        public async Task<IEnumerable<IngresoDto>> BuscarIngresosPorUsuarioDtosAsync(int usuarioId, string valor, int pagina, int tamaño)
        {
            var registros = await _repository.BuscarIngresosPorUsuarioAsync(usuarioId, valor, pagina, tamaño);
            return _mapper.Map<IEnumerable<IngresoDto>>(registros);
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor) =>
            await _repository.ContarBusquedaPorUsuarioAsync(usuarioId, valor);


        public async Task<IEnumerable<IngresoDto>> ObtenerIngresosDtosAsync(int pagina, int tamaño)
        {
            var registros = await _repository.ObtenerIngresosAsync(pagina, tamaño);
            return _mapper.Map<IEnumerable<IngresoDto>>(registros);
        }

        public async Task<int> ContarAsync() => await _repository.ContarAsync();

        public async Task<IEnumerable<IngresoDto>> BuscarIngresosDtosAsync(string valor, int pagina, int tamaño)
        {
            var registros = await _repository.BuscarIngresosAsync(valor, pagina, tamaño);
            return _mapper.Map<IEnumerable<IngresoDto>>(registros);
        }

        public async Task<int> ContarBusquedaAsync(string valor) =>
            await _repository.ContarBusquedaAsync(valor);


        public async Task<IngresoDto?> ObtenerPorIdAsync(int id)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            return _mapper.Map<IngresoDto>(registro);
        }

        public async Task<IngresoDto> CrearAsync(IngresoCrearDto dto)
        {
            var entidad = _mapper.Map<Ingreso>(dto);
            await _repository.CrearAsync(entidad);

            var resultado = await _repository.ObtenerPorIdAsync(entidad.Id);
            return _mapper.Map<IngresoDto>(resultado!);
        }

        public async Task<IngresoDto> ActualizarAsync(int id, IngresoEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null) throw new KeyNotFoundException("El ingreso no fue encontrado.");

            _mapper.Map(dto, registro);
            await _repository.ActualizarAsync(registro);

            var resultado = await _repository.ObtenerPorIdAsync(id);
            return _mapper.Map<IngresoDto>(resultado!);
        }

        public async Task EliminarAsync(int id)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro != null) await _repository.EliminarAsync(registro);
        }
    }
}
