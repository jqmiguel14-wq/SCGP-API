using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SCGP.Application.DTOs.Usuario;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;
using SCGP.Domain.Entities;

namespace SCGP.Application.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IMapper _mapper;
        private readonly UserManager<Usuario> _userManager;


        public UsuarioService(
            IUsuarioRepository repository,
            IMapper mapper,
            UserManager<Usuario> userManager)
        {
            _repository = repository;
            _mapper = mapper;
            _userManager = userManager;
        }



        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }



        public async Task<UsuarioDto?> ObtenerPorIdAsync(int id)
        {
            var usuario =
                await _repository.ObtenerPorIdAsync(id);


            if (usuario == null)
                return null;


            var dto =
                _mapper.Map<UsuarioDto>(usuario);


            var roles =
                await _userManager.GetRolesAsync(usuario);


            dto.Rol =
                roles.FirstOrDefault()
                ?? "Usuario";


            return dto;
        }



        public async Task<IEnumerable<UsuarioDto>> ObtenerTodosAsync(
            int pagina,
            int tamano)
        {
            var registros =
                await _repository
                    .ObtenerTodosAsync(
                        pagina,
                        tamano);


            var resultado =
                new List<UsuarioDto>();


            foreach (var usuario in registros)
            {
                var dto =
                    _mapper.Map<UsuarioDto>(usuario);


                var roles =
                    await _userManager
                        .GetRolesAsync(usuario);


                dto.Rol =
                    roles.FirstOrDefault()
                    ?? "Usuario";


                resultado.Add(dto);
            }


            return resultado;
        }



        // =====================================
        // RESUMEN FINANCIERO DE USUARIOS
        // =====================================

        public async Task<IEnumerable<UsuarioResumenDto>>
            ObtenerResumenUsuariosAsync(
                int pagina,
                int tamano)
        {
            var usuarios =
                await _repository
                    .ObtenerUsuariosConMovimientosAsync(
                        pagina,
                        tamano);


            var resultado =
                new List<UsuarioResumenDto>();


            foreach (var usuario in usuarios)
            {
                var roles =
                    await _userManager
                        .GetRolesAsync(usuario);


                var totalIngresos =
                    usuario.Ingresos
                        .Sum(i => i.Monto);


                var totalGastos =
                    usuario.Gastos
                        .Sum(g => g.Monto);


                resultado.Add(
                    new UsuarioResumenDto
                    {
                        Id = usuario.Id,

                        UserName =
                            usuario.UserName
                            ?? string.Empty,

                        Email =
                            usuario.Email
                            ?? string.Empty,

                        Rol =
                            roles.FirstOrDefault()
                            ?? "Usuario",

                        TotalIngresos =
                            totalIngresos,

                        TotalGastos =
                            totalGastos,

                        Balance =
                            totalIngresos
                            - totalGastos
                    });
            }


            return resultado;
        }
    }
}