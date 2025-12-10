using Microsoft.EntityFrameworkCore;
using Servicios.GestionVentas.Clases;
using Servicios.GestionVentas.Interfaces;

namespace Servicios.GestionVentas.Repositorios
{
    public class VentaRepository : IRepository<Venta>
    {
        private readonly Servicios.GestionVentas.Contexto.AppDbContext _db;
        public VentaRepository(Servicios.GestionVentas.Contexto.AppDbContext db) => _db = db;

        public async Task AddAsync(Venta entity, CancellationToken ct = default)
            => await _db.Venta.AddAsync(entity, ct);

        public async Task<Venta?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.Venta.Include(v => v.Detalle).FirstOrDefaultAsync(v => v.Id == id, ct);

        public void Remove(Venta entity) => _db.Venta.Remove(entity);
        public void Update(Venta entity) => _db.Venta.Update(entity);

        public async Task<List<Venta>> ListAsync(CancellationToken ct = default)
            => await _db.Venta.Include(v => v.Detalle).ToListAsync(ct);
    }
}
