using Microsoft.EntityFrameworkCore.Storage;
using Servicios.GestionVentas.Clases;

namespace Servicios.GestionVentas.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Producto> Productos { get; }
        IRepository<Venta> Ventas { get; }

        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
    }
}
