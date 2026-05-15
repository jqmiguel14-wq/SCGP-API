
using AutoMapper;
using SCGP.Application.DTOs.Usuario;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;

namespace SCGP.Application.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IMapper _mapper;

        public UsuarioService(IUsuarioRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<UsuarioDto?> ObtenerPorIdAsync(int id)
        {
            var usuario = await _repository.ObtenerPorIdAsync(id);
            return _mapper.Map<UsuarioDto>(usuario);
        }

        public async Task<IEnumerable<UsuarioDto>> ObtenerTodosAsync(int pagina, int tamano)
        {
            var registros = await _repository.ObtenerTodosAsync(pagina, tamano);
            return _mapper.Map<IEnumerable<UsuarioDto>>(registros);
        }
    }
}
