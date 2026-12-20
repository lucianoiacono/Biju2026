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

        // GET: api/Tienda/vendedoras
        // Quiénes atienden pedidos (las cuentas con WhatsApp cargado). Solo los nombres.
        [HttpGet("vendedoras")]
        public async Task<ActionResult<List<VendedoraPublicaDTO>>> Vendedoras()
        {
            var nombres = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.WhatsApp != "")
                .OrderBy(u => u.Nombre)
                .Select(u => u.Nombre)
                .ToListAsync();

            return Ok(nombres.Select(n => new VendedoraPublicaDTO { Nombre = n }).ToList());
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

            // Quién atiende: la vendedora elegida o, si no eligió, la que hace más que no recibe un pedido
            var atiende = await ElegirVendedora(dto.Vendedora);
            if (atiende.Error != null)
                return BadRequest(atiende.Error);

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
                Estado = EstadoPedido.Nuevo,
                UsuarioId = atiende.Usuario?.Id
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
                WhatsAppUrl = ArmarEnlaceWhatsApp(pedido, atiende.Usuario?.WhatsApp)
            });
        }

        private async Task<(Usuario? Usuario, string? Error)> ElegirVendedora(string? elegida)
        {
            var conWhatsApp = await _context.Usuarios.Where(u => u.WhatsApp != "").ToListAsync();

            // Todavía no hay nadie con número cargado: se usa el de la configuración (Tienda:WhatsApp)
            if (conWhatsApp.Count == 0)
                return (null, null);

            elegida = elegida?.Trim();
            if (!string.IsNullOrEmpty(elegida))
            {
                var usuario = conWhatsApp.FirstOrDefault(u => string.Equals(u.Nombre, elegida, StringComparison.OrdinalIgnoreCase));
                if (usuario == null)
                    return (null, "La vendedora elegida no está disponible. Elegí otra o dejá \"La primera disponible\".");

                return (usuario, null);
            }

            // Por turnos: le toca a quien hace más tiempo que no recibe un pedido (o a quien nunca recibió)
            var ids = conWhatsApp.Select(u => u.Id).ToList();
            var ultimos = await _context.Pedidos
                .Where(p => p.UsuarioId != null && ids.Contains(p.UsuarioId.Value))
                .GroupBy(p => p.UsuarioId!.Value)
                .Select(g => new { UsuarioId = g.Key, Ultimo = g.Max(p => p.Fecha) })
                .ToListAsync();

            var ultimoPorUsuario = ultimos.ToDictionary(x => x.UsuarioId, x => x.Ultimo);

            var siguiente = conWhatsApp
                .OrderBy(u => ultimoPorUsuario.TryGetValue(u.Id, out var fecha) ? fecha : DateTime.MinValue)
                .ThenBy(u => u.Id)
                .First();

            return (siguiente, null);
        }

        // El número sale de la vendedora que atiende; si no hay ninguna, de la configuración (Tienda:WhatsApp)
        private string? ArmarEnlaceWhatsApp(Pedido pedido, string? numeroVendedora)
        {
            var numero = AyudasTienda.SoloDigitos(string.IsNullOrWhiteSpace(numeroVendedora) ? _configuracion["Tienda:WhatsApp"] : numeroVendedora);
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
