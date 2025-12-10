using Servicios.GestionVentas.Clases;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace Servicios.GestionVentas.Contexto
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Producto> Producto => Set<Producto>();
        public DbSet<Venta> Venta => Set<Venta>();
        public DbSet<DetalleVenta> DetalleVenta => Set<DetalleVenta>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Producto>(b =>
            {
                b.ToTable("Producto");
                b.HasKey(p => p.Id);
                b.Property(p => p.Codigo).HasMaxLength(50).IsRequired();
                b.HasIndex(p => p.Codigo).HasDatabaseName("IX_Producto_Codigo");
                b.Property(p => p.Precio).HasPrecision(18, 2);
            });

            builder.Entity<Venta>(b =>
            {
                b.ToTable("Venta");
                b.HasKey(v => v.Id);
                b.Property(v => v.Total).HasPrecision(18, 2);
                b.HasMany(v => v.Detalle).WithOne(d => d.Venta).HasForeignKey(d => d.IdVenta);
            });

            builder.Entity<DetalleVenta>(b =>
            {
                b.ToTable("DetalleVenta");
                b.HasKey(d => d.Id);
                b.HasOne(d => d.Producto).WithMany().HasForeignKey(d => d.IdProducto);
                b.Property(d => d.PrecioUnitario).HasPrecision(18, 2);
                b.HasIndex(d => d.IdVenta).HasDatabaseName("IX_DetalleVenta_IdVenta");
                b.HasIndex(d => d.IdProducto).HasDatabaseName("IX_DetalleVenta_IdProducto");
            });
        }
    }
}
