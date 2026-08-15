using AutoMapper;
using SCGP.Application.DTOs.Gasto;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;
using SCGP.Domain.Entities;

namespace SCGP.Application.Service
{
    public class GastoService : IGastoService
    {
        private readonly IGastoRepository _repository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly ITipoPagoRepository _tipoPagoRepository;
        private readonly IMapper _mapper;

        public GastoService(
            IGastoRepository repository,
            ICategoriaRepository categoriaRepository,
            ITipoPagoRepository tipoPagoRepository,
            IMapper mapper)
        {
            _repository = repository;
            _categoriaRepository = categoriaRepository;
            _tipoPagoRepository = tipoPagoRepository;
            _mapper = mapper;
        }

        // MÉTODOS DE USUARIO 

        public async Task<IEnumerable<GastoDto>> ObtenerGastosPorUsuarioDtosAsync(int usuarioId, int pagina, int tamaño)
        {
            var registros = await _repository.ObtenerGastosPorUsuarioAsync(usuarioId, pagina, tamaño);
            return _mapper.Map<IEnumerable<GastoDto>>(registros);
        }

        public async Task<int> ContarPorUsuarioAsync(int usuarioId)
        {
            return await _repository.ContarPorUsuarioAsync(usuarioId);
        }

        public async Task<IEnumerable<GastoDto>> BuscarGastosPorUsuarioDtosAsync(int usuarioId, string valor, int pagina, int tamaño)
        {
            var registros = await _repository.BuscarGastosPorUsuarioAsync(usuarioId, valor, pagina, tamaño);
            return _mapper.Map<IEnumerable<GastoDto>>(registros);
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor)
        {
            return await _repository.ContarBusquedaPorUsuarioAsync(usuarioId, valor);
        }


        public async Task<GastoDto> CrearAsync(GastoCrearDto dto)
        {
            var categoriaExiste =
                await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId);

            if (categoriaExiste == null)
            {
                throw new KeyNotFoundException(
                    "La categoría especificada no existe.");
            }

            var tipoPagoExiste =
                await _tipoPagoRepository.ObtenerPorIdAsync(dto.TipoPagoId);

            if (tipoPagoExiste == null)
            {
                throw new KeyNotFoundException(
                    "El tipo de pago especificado no existe.");
            }

            if (!tipoPagoExiste.Activo)
            {
                throw new InvalidOperationException(
                    "El tipo de pago seleccionado está inactivo.");
            }

            var entidad = _mapper.Map<Gasto>(dto);

            await _repository.CrearAsync(entidad);

            var resultado =
                await _repository.ObtenerPorIdAsync(entidad.Id);

            if (resultado == null)
            {
                throw new InvalidOperationException(
                    "El gasto fue creado, pero no pudo recuperarse.");
            }

            return _mapper.Map<GastoDto>(resultado);
        }

        public async Task<GastoDto> ActualizarAsync(
            int id,
            GastoEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);

            if (registro == null)
            {
                throw new KeyNotFoundException(
                    "El gasto no fue encontrado.");
            }

            var categoriaExiste =
                await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId);

            if (categoriaExiste == null)
            {
                throw new KeyNotFoundException(
                    "La categoría especificada no existe.");
            }

            var tipoPagoExiste =
                await _tipoPagoRepository.ObtenerPorIdAsync(dto.TipoPagoId);

            if (tipoPagoExiste == null)
            {
                throw new KeyNotFoundException(
                    "El tipo de pago especificado no existe.");
            }

            if (!tipoPagoExiste.Activo)
            {
                throw new InvalidOperationException(
                    "El tipo de pago seleccionado está inactivo.");
            }

            _mapper.Map(dto, registro);

            await _repository.ActualizarAsync(registro);

            var resultado =
                await _repository.ObtenerPorIdAsync(registro.Id);

            if (resultado == null)
            {
                throw new InvalidOperationException(
                    "El gasto fue actualizado, pero no pudo recuperarse.");
            }

            return _mapper.Map<GastoDto>(resultado);
        }

        public async Task<decimal> ObtenerTotalPorUsuarioAsync(
            int usuarioId)
                {
                    return await _repository
                        .ObtenerTotalPorUsuarioAsync(usuarioId);
                }

        public async Task<IEnumerable<GastoDto>> ObtenerGastosDtosAsync(int pagina, int tamaño)
        {
            var registros = await _repository.ObtenerGastosAsync(pagina, tamaño);
            return _mapper.Map<IEnumerable<GastoDto>>(registros);
        }

        public async Task<IEnumerable<GastoDto>> BuscarGastosDtosAsync(string valor, int pagina, int tamaño)
        {
            var registros = await _repository.BuscarGastosAsync(valor, pagina, tamaño);
            return _mapper.Map<IEnumerable<GastoDto>>(registros);
        }

        public async Task<GastoDto?> ObtenerPorIdAsync(int id)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            return _mapper.Map<GastoDto>(registro);
        }

        public async Task<int> ContarAsync() => await _repository.ContarAsync();

        public async Task<int> ContarBusquedaAsync(string valor) => await _repository.ContarBusquedaAsync(valor);

        public async Task EliminarAsync(int id)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro != null) await _repository.EliminarAsync(registro);
        }
    }
}