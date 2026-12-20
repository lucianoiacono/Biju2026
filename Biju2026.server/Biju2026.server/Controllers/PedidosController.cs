using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Controllers
{
    // Pedidos que llegan desde la tienda. Los ven todas las cuentas del panel.
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PedidoDTO>>> Get()
        {
            var pedidos = await _context.Pedidos
                .AsNoTracking()
                .Include(p => p.Items)
                .OrderByDescending(p => p.Fecha)
                .Take(300)
                .ToListAsync();

            return Ok(pedidos.Select(Convertir).ToList());
        }

        [HttpPut("{id:int}/estado")]
        public async Task<ActionResult<PedidoDTO>> CambiarEstado(int id, [FromBody] EstadoPedidoDTO dto)
        {
            if (dto == null || !EstadoPedido.EsValido(dto.Estado))
                return BadRequest("El estado no es válido.");

            var pedido = await _context.Pedidos.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id);
            if (pedido == null)
                return NotFound("Pedido no encontrado.");

            pedido.Estado = dto.Estado;
            await _context.SaveChangesAsync();

            return Ok(Convertir(pedido));
        }

        private static PedidoDTO Convertir(Pedido p)
        {
            return new PedidoDTO
            {
                Id = p.Id,
                Fecha = p.Fecha,
                Nombre = p.Nombre,
                Celular = p.Celular,
                Nota = p.Nota,
                Estado = p.Estado,
                Total = p.Total,
                Items = p.Items.Select(i => new PedidoItemDTO
                {
                    NombreProducto = i.NombreProducto,
                    PrecioUnitario = i.PrecioUnitario,
                    Cantidad = i.Cantidad
                }).ToList()
            };
        }
    }
}
