using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servicios.GestionVentas.Clases
{
    public class Producto
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(50)]
        public string Codigo { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public DateTime FechaRegistros { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }

    }
}
