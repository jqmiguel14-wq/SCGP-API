
using AutoMapper;
using SCGP.Application.DTOs.Categoria;
using SCGP.Application.DTOs.Gasto;
using SCGP.Application.DTOs.Ingreso;
using SCGP.Application.DTOs.Usuario;
using SCGP.Domain.Entities;

namespace SCGP.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Mapeo de categoria
            CreateMap<Categoria, CategoriaDto>();

            CreateMap<CategoriaCrearDto, Categoria>();

            CreateMap<CategoriaEditarDto, Categoria>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            #endregion

            #region Mapeo de Gasto
            CreateMap<Gasto, GastoDto>()
                .ForMember(dest => dest.NombreCategoria,
                           opt => opt.MapFrom(src => src.Categoria.NombreCategoria));

            CreateMap<GastoCrearDto, Gasto>();

            CreateMap<GastoEditarDto, Gasto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore());
            #endregion

            #region Mapeo de Ingreso
            CreateMap<Ingreso, IngresoDto>();
            CreateMap<IngresoCrearDto, Ingreso>();

            CreateMap<IngresoEditarDto, Ingreso>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore());
            #endregion

            #region Mapeo de Usuario

            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dest => dest.Rol, opt => opt.Ignore());

            CreateMap<UsuarioRegistroDto, Usuario>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));

            #endregion
        }
    }
}
