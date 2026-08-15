using AutoMapper;
using SCGP.Application.DTOs.OrigenIngreso;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;
using SCGP.Domain.Entities;

namespace SCGP.Application.Service
{
    public class OrigenIngresoService : IOrigenIngresoService
    {
        private readonly IOrigenIngresoRepository _repository;
        private readonly IMapper _mapper;

        public OrigenIngresoService(IOrigenIngresoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OrigenIngresoDto> ActualizarAsync(int id, OrigenIngresoEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new InvalidOperationException("Origen de Ingreso no encontrado");

            _mapper.Map(dto, registro);

            await _repository.ActualizarAsync(registro);

            return _mapper.Map<OrigenIngresoDto>(registro);
        }

        public async Task<IEnumerable<OrigenIngresoDto>> BuscarOrigenesIngresoDtosAsync(string valor, int pagina, int tamaño)
        {
            var registros = await _repository.BuscarOrigenesIngresoAsync(valor, pagina, tamaño);
            return _mapper.Map<IEnumerable<OrigenIngresoDto>>(registros);
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            return await _repository.ContarBusquedaAsync(valor);
        }

        public async Task<OrigenIngresoDto> CrearAsync(OrigenIngresoCrearDto dto)
        {
            if (await _repository.ExisteNombreAsync(dto.Nombre))
                throw new InvalidOperationException("Ya existe un Origen de Ingreso con el mismo nombre");

            var entidad = _mapper.Map<OrigenIngreso>(dto);

            await _repository.CrearAsync(entidad);

            return _mapper.Map<OrigenIngresoDto>(entidad);
        }

        public async Task<IEnumerable<OrigenIngresoDto>> ObtenerOrigenesIngresoDtosAsync(int pagina, int tamaño)
        {
            var registros = await _repository.ObtenerOrigenesIngresoAsync(pagina, tamaño);
            return _mapper.Map<IEnumerable<OrigenIngresoDto>>(registros);
        }

        public async Task<OrigenIngresoDto?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor que cero.", nameof(id));

            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new KeyNotFoundException("Origen de Ingreso no encontrado");

            return _mapper.Map<OrigenIngresoDto>(registro);
        }

        public async Task EliminarAsync(int id)
        {
            var registro =
                await _repository.ObtenerPorIdAsync(id);


            if (registro == null)
            {
                throw new KeyNotFoundException(
                    "Origen de Ingreso no encontrado.");
            }


            await _repository.EliminarAsync(registro);
        }
    }
}
