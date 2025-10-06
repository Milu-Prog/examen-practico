using AutoMapper;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Producto, ProductoDto>();
            CreateMap<CrearProductoDto, Producto>();
            CreateMap<Cliente, ClienteDto>();
            CreateMap<CrearClienteDto, Cliente>();
            CreateMap<RecetaMedica, RecetaDto>();
            CreateMap<Usuario, UsuarioDto>();
        }
    }
}
