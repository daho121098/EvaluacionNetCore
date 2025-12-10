using Microsoft.EntityFrameworkCore.Storage;
using Servicios.GestionVentas.Contexto;
using Servicios.GestionVentas.Interfaces;
using Servicios.GestionVentas.Repositorios;

namespace Servicios.GestionVentas.Clases
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        public IRepository<Producto> Productos { get; }
        public IRepository<Venta> Ventas { get; }

        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            Productos = new ProductoRepository(db);
            Ventas = new VentaRepository(db);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
            => await _db.Database.BeginTransactionAsync(ct);

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _db.SaveChangesAsync(ct);
    }
}
