using Microsoft.AspNetCore.SignalR;
using Servicios.GestionVentas.Interfaces;

namespace Servicios.GestionVentas.Clases
{
    public class ServicioVentas : IServicioVentas
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ServicioVentas> _logger;
        private readonly IHubContext<VentasHub> _hub;

        public ServicioVentas(IUnitOfWork uow, ILogger<ServicioVentas> logger, IHubContext<VentasHub> hub)
        {
            _uow = uow;
            _logger = logger;
            _hub = hub;
        }

        public async Task<Venta> CrearVentaAsync(VentaCrearDTO dto, CancellationToken ct = default)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException("La venta debe contener al menos un item.");

            await using var tx = await _uow.BeginTransactionAsync(ct);
            try
            {
                var venta = new Venta { Id = Guid.NewGuid() };
                decimal total = 0m;

                foreach (var item in dto.Items)
                {
                    var producto = await _uow.Productos.GetByIdAsync(item.IdProducto, ct);
                    if (producto == null)
                        throw new InvalidOperationException($"Producto {item.IdProducto} no encontrado.");

                    if (producto.Stock < item.Cantidad)
                        throw new InvalidOperationException($"Stock insuficiente para {producto.Nombre}.");

                    // Actualiza stock
                    producto.Stock -= item.Cantidad;
                    producto.FechaActualizacion = DateTime.UtcNow;
                    _uow.Productos.Update(producto);

                    // Crear detalle
                    var detalle = new DetalleVenta
                    {
                        Id = Guid.NewGuid(),
                        IdProducto = producto.Id,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = producto.Precio
                    };

                    venta.Detalle.Add(detalle);
                    total += detalle.PrecioUnitario * detalle.Cantidad;
                }

                venta.Total = total;
                await _uow.Ventas.AddAsync(venta, ct);
                await _uow.SaveChangesAsync(ct);

                await tx.CommitAsync(ct);

                // Notificar por SignalR
                await _hub.Clients.All.SendAsync("VentaCreada", new { venta.Id, venta.Total, venta.FechaCreacion }, ct);

                return venta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando venta");
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task<Venta?> GetVentaPorIdAsync(Guid id, CancellationToken ct = default)
        {
            try
            {
                var venta = await _uow.Ventas.GetByIdAsync(id, ct);
                return venta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo venta por ID {Id}", id);
                throw;
            }
        }
    }
}
