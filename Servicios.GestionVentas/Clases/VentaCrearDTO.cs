namespace Servicios.GestionVentas.Clases
{
    public class VentaCrearDTO
    {
        public List<VentaItemDTO> Items { get; set; } = new();
    }

    public class VentaItemDTO
    {
        public Guid IdProducto { get; set; }
        public int Cantidad { get; set; }
    }
}
