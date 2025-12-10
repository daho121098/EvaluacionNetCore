using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Servicios.GestionVentas.Clases;
using Servicios.GestionVentas.Interfaces;

namespace Servicios.GestionVentas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly IServicioVentas _servicio;

        public VentasController(IServicioVentas servicio) => _servicio = servicio;

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] VentaCrearDTO dto, CancellationToken ct)
        {
            var venta = await _servicio.CrearVentaAsync(dto, ct);
            return CreatedAtAction(nameof(Obtener), new { id = venta.Id }, venta);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Obtener(Guid id, CancellationToken ct)
        {
            var venta = await _servicio.GetVentaPorIdAsync(id, ct);
            if (venta == null)
                return NotFound();

            return Ok(venta);
        }
    }
}
