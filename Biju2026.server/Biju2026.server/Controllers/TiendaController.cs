using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.server.Publico;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Controllers
{
    // API de la tienda pública: no pide sesión, así que solo expone datos públicos
    // y valida todo lo que llega (los precios y el stock se leen siempre de la base).
    [AllowAnonymous]
    [ApiController]
    [Route("api/Tienda")]
    public class TiendaController : ControllerBase
    {
        private const int MaximoProductos = 30;
        private const int MaximoPorProducto = 20;

        private readonly AppDbContext _context;
        private readonly IConfiguration _configuracion;

        public TiendaController(AppDbContext context, IConfiguration configuracion)
        {
            _context = context;
            _configuracion = configuracion;
        }

        // GET: api/Tienda/productos?ids=1,2,3
        // Datos actuales (precio y stock) de los productos del carrito.
        [HttpGet("productos")]
        public async Task<ActionResult<List<ProductoPublicoDTO>>> Productos([FromQuery] string? ids)
        {
            var lista = (ids ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(texto => int.TryParse(texto, out var numero) ? numero : 0)
                .Where(numero => numero > 0)
                .Distinct()
                .Take(MaximoProductos)
                .ToList();

            if (lista.Count == 0)
                return Ok(new List<ProductoPublicoDTO>());

            var productos = await _context.Productos
                .AsNoTracking()
                .Where(p => p.Activo && lista.Contains(p.Id))
                .ToListAsync();

            return Ok(productos.Select(p => new ProductoPublicoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                ImagenUrl = AyudasTienda.UrlImagen(p.ImagenUrl)
            }).ToList());
        }

        // POST: api/Tienda/pedidos
        [HttpPost("pedidos")]
        [EnableRateLimiting("pedido")]
        public async Task<ActionResult<PedidoCreadoDTO>> CrearPedido([FromBody] PedidoCrearDTO dto)
        {
            if (dto == null)
                return BadRequest("No se pudo enviar el pedido.");

            // Un robot completa todos los campos, incluso el oculto
            if (!string.IsNullOrEmpty(dto.Web))
                return BadRequest("No se pudo enviar el pedido.");

            var nombre = (dto.Nombre ?? string.Empty).Trim();
            if (nombre.Length < 2 || nombre.Length > 60)
                return BadRequest("Escribí tu nombre (entre 2 y 60 letras).");

            var celular = (dto.Celular ?? string.Empty).Trim();
            var digitos = AyudasTienda.SoloDigitos(celular);
            if (celular.Length > 25 || digitos.Length < 8 || digitos.Length > 15)
                return BadRequest("Escribí un número de celular válido, con el código de área.");

            var nota = (dto.Nota ?? string.Empty).Trim();
            if (nota.Length > 300)
                return BadRequest("La nota no puede tener más de 300 caracteres.");

            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("Tu carrito está vacío.");

            if (dto.Items.Count > MaximoProductos)
                return BadRequest("Hay demasiados productos en el pedido.");

            // Si un producto viene repetido se suman las cantidades
            var pedidos = dto.Items
                .GroupBy(i => i.ProductoId)
                .Select(g => new { ProductoId = g.Key, Cantidad = g.Sum(i => i.Cantidad) })
                .ToList();

            if (pedidos.Any(i => i.Cantidad < 1 || i.Cantidad > MaximoPorProducto))
                return BadRequest($"Podés pedir hasta {MaximoPorProducto} unidades de cada producto.");

            var idsPedidos = pedidos.Select(i => i.ProductoId).ToList();
            var productos = await _context.Productos
                .Where(p => p.Activo && idsPedidos.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var pedido = new Pedido
            {
                Fecha = HoraArgentina.Ahora(),
                Nombre = nombre,
                Celular = celular,
                Nota = nota,
                Estado = EstadoPedido.Nuevo
            };

            foreach (var item in pedidos)
            {
                if (!productos.TryGetValue(item.ProductoId, out var producto))
                    return BadRequest("Alguno de los productos ya no está disponible. Revisá tu carrito.");

                if (producto.Stock < item.Cantidad)
                    return BadRequest($"Quedan solo {producto.Stock} de '{producto.Nombre}'. Ajustá la cantidad en tu carrito.");

                pedido.Items.Add(new PedidoItem
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    PrecioUnitario = producto.Precio,
                    Cantidad = item.Cantidad
                });
            }

            pedido.Total = pedido.Items.Sum(i => i.Cantidad * i.PrecioUnitario);

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return Ok(new PedidoCreadoDTO
            {
                Numero = pedido.Id,
                WhatsAppUrl = ArmarEnlaceWhatsApp(pedido)
            });
        }

        // El número de la tienda está en la configuración (Tienda:WhatsApp), no escrito en el código
        private string? ArmarEnlaceWhatsApp(Pedido pedido)
        {
            var numero = AyudasTienda.SoloDigitos(_configuracion["Tienda:WhatsApp"]);
            if (numero.Length < 10 || numero.Length > 15)
                return null;

            var lineas = new List<string>
            {
                $"Hola! Hice un pedido en Safety Pin (#{pedido.Id}):"
            };

            foreach (var item in pedido.Items)
                lineas.Add($"- {item.Cantidad} x {item.NombreProducto} ({Formato.Moneda(item.PrecioUnitario)} c/u)");

            lineas.Add($"Total: {Formato.Moneda(pedido.Total)}");
            lineas.Add($"Nombre: {pedido.Nombre}");

            if (!string.IsNullOrWhiteSpace(pedido.Nota))
                lineas.Add($"Nota: {pedido.Nota}");

            var texto = string.Join("\n", lineas);
            return $"https://wa.me/{numero}?text={Uri.EscapeDataString(texto)}";
        }
    }
}
