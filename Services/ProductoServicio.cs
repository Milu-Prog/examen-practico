using AutoMapper;
using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class ProductoServicio : IProductoServicio
    {
        private readonly IProductoRepositorio _repo;
        private readonly IMapper _mapper;
        public ProductoServicio(IProductoRepositorio repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        public async Task<IEnumerable<ProductoDto>> ObtenerTodosAsync(int pagina, int tamanio, string busqueda, string categoria)
        {
            var list = await _repo.ObtenerTodosAsync(pagina, tamanio, busqueda, categoria);
            return _mapper.Map<IEnumerable<ProductoDto>>(list);
        }

        public async Task<ProductoDto> ObtenerPorIdAsync(int id)
        {
            var p = await _repo.ObtenerPorIdAsync(id);
            return _mapper.Map<ProductoDto>(p);
        }

        public async Task<ProductoDto> CrearAsync(CrearProductoDto dto)
        {
            var producto = _mapper.Map<Producto>(dto);
            var created = await _repo.CrearAsync(producto);
            return _mapper.Map<ProductoDto>(created);
        }

        public async Task ActualizarAsync(int id, CrearProductoDto dto)
        {
            var producto = await _repo.ObtenerPorIdAsync(id);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado");
            _mapper.Map(dto, producto);
            await _repo.ActualizarAsync(producto);
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await _repo.ObtenerPorIdAsync(id);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado");
            await _repo.EliminarAsync(producto);
        }

        public async Task<IEnumerable<ProductoDto>> ObtenerBajoStockAsync(int limite)
        {
            var list = await _repo.ObtenerBajoStockAsync(limite);
            return _mapper.Map<IEnumerable<ProductoDto>>(list);
        }
    }
}
