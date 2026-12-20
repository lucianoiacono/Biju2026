using System.Security.Claims;
using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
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
            // El usuario sale de la sesión iniciada (no de lo que mande el navegador)
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return Unauthorized();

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
            if (venta == null)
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

        private int? ObtenerUsuarioId()
        {
            var valor = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(valor, out var id) ? id : null;
        }
    }
}
