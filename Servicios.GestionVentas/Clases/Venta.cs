using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servicios.GestionVentas.Clases
{
    public class Venta
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public List<DetalleVenta> Detalle { get; set; } = new();
    }
}
