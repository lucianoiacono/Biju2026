using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;
using Biju2026.Shared.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly IVentaRepositorio _repositorio;

        public VentasController(IVentaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<Venta>>> Get()
        {
            var ventas = await _repositorio.ObtenerHistorial();
            return Ok(ventas);
        }


        [HttpPost]
        public async Task<ActionResult<Venta>> Post(Venta venta)
        {
            // Le asignamos la fecha del servidor en el momento exacto
            venta.Fecha = DateTime.Now;
            venta.UsuarioId = 1;
            venta.Usuario = null;
            venta.Cliente = null;
            // Llamamos a nuestro método especial
            try
            {
                var nuevaVenta = await _repositorio.RegistrarVentaConDetalles(venta);
                return Ok(nuevaVenta);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}/pago")]
        public async Task<ActionResult> ActualizarPago(int id, [FromBody] VentaPagoDTO dto)
        {
            if (dto == null)
                return BadRequest("Datos de pago inválidos.");

            // dto.MontoAbonado represents the amount delivered now (payment increment).
            if (dto.MontoAbonado <= 0)
                return BadRequest("El monto a abonar debe ser mayor a cero.");

            var venta = (await _repositorio.ObtenerHistorial()).FirstOrDefault(v => v.Id == id);
            if (venta == null)
                return NotFound("Venta no encontrada.");

            var saldoPendiente = venta.MontoTotal - venta.MontoAbonado;
            if (saldoPendiente < 0) saldoPendiente = 0;

            if (dto.MontoAbonado > saldoPendiente)
                return BadRequest("El monto a abonar no puede superar el saldo pendiente.");

            var pago = await _repositorio.RegistrarPago(id, dto.MontoAbonado, DateTime.Now);
            if (pago == null)
                return NotFound("Venta no encontrada.");

            return Ok(pago);
        }
    }
    //[ApiController]
    //[Route("api/[controller]")]
    //public class VentasController : ControllerBase
    //{
    //    private readonly AppDbContext _context;

    //    public VentasController(AppDbContext context)
    //    {
    //        _context = context;
    //    }

    //    // GET: api/Ventas 
    //    [HttpGet]
    //    public async Task<ActionResult<List<Venta>>> Get()
    //    {
    //        var ventas = await _context.Ventas
    //            .Include(v => v.Cliente)
    //            .Include(v => v.Usuario)
    //            .Include(v => v.Detalles)
    //                .ThenInclude(d => d.Producto)
    //            .ToListAsync();

    //        return Ok(ventas);
    //    }

    //    // GET: api/Ventas/5
    //    [HttpGet("{id:int}")]
    //    public async Task<ActionResult<Venta>> GetById(int id)
    //    {
    //        var venta = await _context.Ventas
    //            .Include(v => v.Cliente)
    //            .Include(v => v.Usuario)
    //            .Include(v => v.Detalles)
    //                .ThenInclude(d => d.Producto)
    //            .FirstOrDefaultAsync(v => v.Id == id);

    //        if (venta == null) return NotFound("Venta no encontrada.");
    //        return Ok(venta);
    //    }

    //    // POST: api/Ventas 
    //    [HttpPost]
    //    public async Task<ActionResult<Venta>> Post(Venta venta)
    //    {
    //        if (venta.Detalles == null || !venta.Detalles.Any())
    //        {
    //            return BadRequest("La venta debe contener al menos un detalle de producto.");
    //        }

         
    //        foreach (var detalle in venta.Detalles)
    //        {
    //            var prod = await _context.Productos.FindAsync(detalle.ProductoId);
    //            if (prod == null)
    //            {
    //                return BadRequest($"El producto con ID {detalle.ProductoId} no existe.");
    //            }

    //            if (prod.Stock < detalle.Cantidad)
    //            {
    //                return BadRequest($"Stock insuficiente para el producto {prod.Nombre}. Stock disponible: {prod.Stock}");
    //            }

    //            prod.Stock -= detalle.Cantidad; 
    //            detalle.PrecioUnitario = prod.Precio;
    //        }

    //        venta.Fecha = DateTime.Now;
    //        _context.Ventas.Add(venta);
    //        await _context.SaveChangesAsync();

    //        return CreatedAtAction(nameof(GetById), new { id = venta.Id }, venta);
    //    }
    //}
}