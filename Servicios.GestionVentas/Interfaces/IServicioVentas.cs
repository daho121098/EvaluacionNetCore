using Servicios.GestionVentas.Clases;

namespace Servicios.GestionVentas.Interfaces
{
    public interface IServicioVentas
    {
        Task<Venta> CrearVentaAsync(Servicios.GestionVentas.Clases.VentaCrearDTO dto, CancellationToken ct = default);
        Task<Venta?> GetVentaPorIdAsync(Guid id, CancellationToken ct = default);

    }
}
