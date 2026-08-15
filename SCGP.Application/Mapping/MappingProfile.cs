using AutoMapper;
using SCGP.Application.DTOs.Categoria;
using SCGP.Application.DTOs.Gasto;
using SCGP.Application.DTOs.Ingreso;
using SCGP.Application.DTOs.OrigenIngreso;
using SCGP.Application.DTOs.TipoPago;
using SCGP.Application.DTOs.Usuario;
using SCGP.Domain.Entities;

namespace SCGP.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Mapeo de Categoria

            CreateMap<Categoria, CategoriaDto>();

            CreateMap<CategoriaCrearDto, Categoria>();

            CreateMap<CategoriaEditarDto, Categoria>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            #endregion

            #region Mapeo de TipoPago

            CreateMap<TipoPago, TipoPagoDto>();

            CreateMap<TipoPagoCrearDto, TipoPago>();

            CreateMap<TipoPagoEditarDto, TipoPago>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            #endregion

            #region Mapeo de OrigenIngreso

            CreateMap<OrigenIngreso, OrigenIngresoDto>();

            CreateMap<OrigenIngresoCrearDto, OrigenIngreso>();

            CreateMap<OrigenIngresoEditarDto, OrigenIngreso>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            #endregion

            #region Mapeo de Gasto

            CreateMap<Gasto, GastoDto>()
                .ForMember(dest => dest.NombreCategoria,
                    opt => opt.MapFrom(src => src.Categoria.NombreCategoria))
                .ForMember(dest => dest.TipoPago,
                    opt => opt.MapFrom(src => src.TipoPago.Nombre));

            CreateMap<GastoCrearDto, Gasto>();

            CreateMap<GastoEditarDto, Gasto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore());

            #endregion

            #region Mapeo de Ingreso

            CreateMap<Ingreso, IngresoDto>()
                .ForMember(dest => dest.OrigenIngreso,
                    opt => opt.MapFrom(src => src.OrigenIngreso.Nombre));

            CreateMap<IngresoCrearDto, Ingreso>();

            CreateMap<IngresoEditarDto, Ingreso>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore());

            #endregion

            #region Mapeo de Usuario

            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dest => dest.Rol, opt => opt.Ignore());

            CreateMap<UsuarioRegistroDto, Usuario>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Email));

            #endregion
        }
    }
}