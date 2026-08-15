using AutoMapper;
using SCGP.Application.DTOs.Categoria;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;

namespace SCGP.Application.Service
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;
        private readonly IMapper _mapper;


        public CategoriaService(
            ICategoriaRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }



        public async Task<CategoriaDto> ActualizarAsync(
            int id,
            CategoriaEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);

            if (registro == null)
                throw new InvalidOperationException(
                    "Registro no encontrado");


            if (await _repository.ExisteNombreAsync(
                    dto.NombreCategoria,
                    id))
            {
                throw new InvalidOperationException(
                    "Ya existe una categoría con el mismo nombre.");
            }


            _mapper.Map(dto, registro);


            await _repository.ActualizarAsync(registro);


            return _mapper.Map<CategoriaDto>(registro);
        }





        public async Task<IEnumerable<CategoriaDto>> BuscarCategoriasDtosAsync(
            string valor,
            int pagina,
            int tamaño)
        {
            var registros =
                await _repository.BuscarCategoriasAsync(
                    valor,
                    pagina,
                    tamaño);


            return _mapper.Map<IEnumerable<CategoriaDto>>(registros);
        }





        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }





        public async Task<int> ContarBusquedaAsync(
            string valor)
        {
            return await _repository.ContarBusquedaAsync(valor);
        }





        public async Task<CategoriaDto> CrearAsync(
            CategoriaCrearDto dto)
        {
            var entidad =
                _mapper.Map<Domain.Entities.Categoria>(dto);


            await _repository.CrearAsync(entidad);


            return _mapper.Map<CategoriaDto>(entidad);
        }





        public async Task<IEnumerable<CategoriaDto>> ObtenerCategoriasDtosAsync(
            int pagina,
            int tamaño)
        {
            var registros =
                await _repository.ObtenerCategoriasAsync(
                    pagina,
                    tamaño);


            return _mapper.Map<IEnumerable<CategoriaDto>>(registros);
        }





        public async Task<CategoriaDto?> ObtenerPorIdAsync(
            int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El ID de la categoría debe ser mayor que cero.",
                    nameof(id));
            }


            var registro =
                await _repository.ObtenerPorIdAsync(id);


            if (registro == null)
            {
                throw new KeyNotFoundException(
                    "Registro no encontrado.");
            }


            return _mapper.Map<CategoriaDto>(registro);
        }





        public async Task EliminarAsync(
            int id)
        {
            await _repository.EliminarAsync(id);
        }
    }
}