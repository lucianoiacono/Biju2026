using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.server.Seguridad;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Controllers
{
    // Pedidos que llegan desde la tienda. Cada vendedora ve los suyos; el admin ve todos.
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
            var consulta = _context.Pedidos.AsNoTracking().Include(p => p.Items).AsQueryable();

            // La vendedora ve los pedidos que le tocaron (y los que quedaron sin asignar); el admin, todos
            var filtro = User.FiltroDeUsuario();
            if (filtro != null)
                consulta = consulta.Where(p => p.UsuarioId == filtro || p.UsuarioId == null);

            var pedidos = await consulta
                .OrderByDescending(p => p.Fecha)
                .Take(300)
                .ToListAsync();

            var nombres = await NombresDeUsuarios();
            return Ok(pedidos.Select(p => Convertir(p, nombres)).ToList());
        }

        [HttpPut("{id:int}/estado")]
        public async Task<ActionResult<PedidoDTO>> CambiarEstado(int id, [FromBody] EstadoPedidoDTO dto)
        {
            if (dto == null || !EstadoPedido.EsValido(dto.Estado))
                return BadRequest("El estado no es válido.");

            var pedido = await _context.Pedidos.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id);
            if (pedido == null || !PuedeVer(pedido))
                return NotFound("Pedido no encontrado.");

            pedido.Estado = dto.Estado;
            await _context.SaveChangesAsync();

            return Ok(Convertir(pedido, await NombresDeUsuarios()));
        }

        // Solo el admin puede pasar un pedido de una vendedora a otra
        [HttpPut("{id:int}/vendedora")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<PedidoDTO>> Asignar(int id, [FromBody] AsignarPedidoDTO dto)
        {
            var pedido = await _context.Pedidos.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id);
            if (pedido == null)
                return NotFound("Pedido no encontrado.");

            if (dto == null || !await _context.Usuarios.AnyAsync(u => u.Id == dto.UsuarioId))
                return BadRequest("La vendedora elegida no existe.");

            pedido.UsuarioId = dto.UsuarioId;
            await _context.SaveChangesAsync();

            return Ok(Convertir(pedido, await NombresDeUsuarios()));
        }

        private bool PuedeVer(Pedido pedido)
        {
            return User.EsAdmin() || pedido.UsuarioId == null || pedido.UsuarioId == User.UsuarioId();
        }

        private async Task<Dictionary<int, string>> NombresDeUsuarios()
        {
            return await _context.Usuarios.AsNoTracking().ToDictionaryAsync(u => u.Id, u => u.Nombre);
        }

        private static PedidoDTO Convertir(Pedido p, Dictionary<int, string> nombres)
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
                UsuarioId = p.UsuarioId,
                Vendedora = p.UsuarioId != null && nombres.TryGetValue(p.UsuarioId.Value, out var nombre) ? nombre : string.Empty,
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
