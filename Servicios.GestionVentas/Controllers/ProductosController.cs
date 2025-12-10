using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Servicios.GestionVentas.Clases;
using Servicios.GestionVentas.Interfaces;

namespace Servicios.GestionVentas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public ProductosController(IUnitOfWork uow) => _uow = uow;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
            => Ok(await _uow.Productos.ListAsync(ct));

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var p = await _uow.Productos.GetByIdAsync(id, ct);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Producto producto, CancellationToken ct)
        {
            producto.Id = Guid.NewGuid();
            producto.FechaRegistros = DateTime.UtcNow;
            await _uow.Productos.AddAsync(producto, ct);
            await _uow.SaveChangesAsync(ct);
            return CreatedAtAction(nameof(Get), new { id = producto.Id }, producto);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Producto update, CancellationToken ct)
        {
            var existing = await _uow.Productos.GetByIdAsync(id, ct);
            if (existing == null) return NotFound();

            existing.Nombre = update.Nombre;
            existing.Descripcion = update.Descripcion;
            existing.Precio = update.Precio;
            existing.Codigo = update.Codigo;
            existing.Stock = update.Stock;
            existing.FechaActualizacion = DateTime.UtcNow;

            _uow.Productos.Update(existing);
            await _uow.SaveChangesAsync(ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var existing = await _uow.Productos.GetByIdAsync(id, ct);
            if (existing == null) return NotFound();

            _uow.Productos.Remove(existing);
            await _uow.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
