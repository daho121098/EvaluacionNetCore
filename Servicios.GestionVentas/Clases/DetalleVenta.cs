using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servicios.GestionVentas.Clases
{
    public class DetalleVenta
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdVenta { get; set; }
        public Venta? Venta { get; set; }

        [Required]
        public Guid IdProducto { get; set; }
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }
    }
}
