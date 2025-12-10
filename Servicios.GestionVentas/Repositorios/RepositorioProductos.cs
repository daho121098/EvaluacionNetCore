using Microsoft.EntityFrameworkCore;
using Servicios.GestionVentas.Clases;
using Servicios.GestionVentas.Interfaces;

namespace Servicios.GestionVentas.Repositorios
{
    public class ProductoRepository : IRepository<Producto>
    {
        private readonly Servicios.GestionVentas.Contexto.AppDbContext _db;
        public ProductoRepository(Servicios.GestionVentas.Contexto.AppDbContext db) => _db = db;

        public async Task AddAsync(Producto entity, CancellationToken ct = default)
            => await _db.Producto.AddAsync(entity, ct);

        public async Task<Producto?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.Producto.FirstOrDefaultAsync(p => p.Id == id, ct);

        public void Remove(Producto entity) => _db.Producto.Remove(entity);
        public void Update(Producto entity) => _db.Producto.Update(entity);

        public async Task<List<Producto>> ListAsync(CancellationToken ct = default)
            => await _db.Producto.ToListAsync(ct);
    }
}
