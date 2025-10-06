using AutoMapper;
using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class PedidoServicio : IPedidoServicio
    {
        private readonly IPedidoRepositorio _repo;
        private readonly IProductoRepositorio _prodRepo;
        public PedidoServicio(IPedidoRepositorio repo, IProductoRepositorio prodRepo) { _repo = repo; _prodRepo = prodRepo; }

        public async Task<Pedido> CrearPedidoAsync(CrearPedidoDto dto)
        {
            if (dto.Items == null || !dto.Items.Any()) throw new ArgumentException("El pedido debe tener items");
            var pedido = new Pedido { ClienteId = dto.ClienteId, Total = 0 };
            foreach(var item in dto.Items)
            {
                var prod = await _prodRepo.ObtenerPorIdAsync(item.ProductoId);
                if (prod == null) throw new KeyNotFoundException($"Producto {item.ProductoId} no encontrado");
                if (prod.Stock < item.Cantidad) throw new InvalidOperationException($"Stock insuficiente para {prod.Nombre}");
                prod.Stock -= item.Cantidad;
                var detalle = new DetallePedido { ProductoId = prod.Id, Cantidad = item.Cantidad, PrecioUnitario = prod.Precio };
                pedido.Detalles.Add(detalle);
                pedido.Total += detalle.PrecioUnitario * detalle.Cantidad;
                await _prodRepo.ActualizarAsync(prod);
            }
            if (dto.RecetaMedicaId.HasValue) pedido.RecetaMedicaId = dto.RecetaMedicaId;
            var created = await _repo.CrearAsync(pedido);
            return created;
        }

        public async Task<Pedido> ObtenerPorIdAsync(int id) => await _repo.ObtenerPorIdAsync(id);
    }
}
