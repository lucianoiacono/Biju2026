using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
using Biju2026.server.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biju2026.server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly IVentaRepositorio _repositorio;
        private readonly IClienteRepositorio _clientes;

        public VentasController(IVentaRepositorio repositorio, IClienteRepositorio clientes)
        {
            _repositorio = repositorio;
            _clientes = clientes;
        }

        [HttpGet]
        public async Task<ActionResult<List<Venta>>> Get()
        {
            // La vendedora recibe solo sus ventas; el admin, todas
            var ventas = await _repositorio.ObtenerHistorial(User.FiltroDeUsuario());
            return Ok(ventas);
        }

        // GET: api/Ventas/ritmo
        // Qué se vendió en los últimos días entre todas (solo fecha, producto y cantidad, sin montos
        // ni clientes). Sirve para saber qué reponer, porque el stock es compartido.
        [HttpGet("ritmo")]
        public async Task<ActionResult<List<VentaHistorialDTO>>> Ritmo()
        {
            var desde = HoraArgentina.Ahora().Date.AddDays(-Reposicion.DiasAnalizados);
            var ventas = await _repositorio.ObtenerRitmo(desde);

            var resultado = ventas.Select(v => new VentaHistorialDTO
            {
                Id = v.Id,
                Fecha = v.Fecha,
                Detalles = v.Detalles.Select(d => new DetalleVentaHistorialDTO
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad
                }).ToList()
            }).ToList();

            return Ok(resultado);
        }

        [HttpPost]
        public async Task<ActionResult<Venta>> Post(Venta venta)
        {
            // El usuario sale de la sesión iniciada (no de lo que mande el navegador)
            var usuarioId = User.UsuarioId();
            if (usuarioId == null)
                return Unauthorized();

            // Una vendedora solo puede venderle a sus propios clientes
            var cliente = await _clientes.SelectById(venta.ClienteId);
            if (cliente == null || (!User.EsAdmin() && cliente.UsuarioId != usuarioId))
                return BadRequest("El cliente elegido no existe.");

            // La fecha la pone el servidor, en hora de Argentina
            venta.Fecha = HoraArgentina.Ahora();
            venta.UsuarioId = usuarioId.Value;
            venta.Usuario = null;
            venta.Cliente = null;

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

            // dto.MontoAbonado es lo que se entrega ahora (se suma a lo ya abonado).
            if (dto.MontoAbonado <= 0)
                return BadRequest("El monto a abonar debe ser mayor a cero.");

            var venta = await _repositorio.SelectById(id);
            if (venta == null || (!User.EsAdmin() && venta.UsuarioId != User.UsuarioId()))
                return NotFound("Venta no encontrada.");

            var saldoPendiente = venta.MontoTotal - venta.MontoAbonado;
            if (saldoPendiente < 0) saldoPendiente = 0;

            if (dto.MontoAbonado > saldoPendiente)
                return BadRequest("El monto a abonar no puede superar el saldo pendiente.");

            var pago = await _repositorio.RegistrarPago(id, dto.MontoAbonado, HoraArgentina.Ahora());
            if (pago == null)
                return NotFound("Venta no encontrada.");

            return Ok(pago);
        }
    }
}
