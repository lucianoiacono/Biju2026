using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.Repositorio
{
    public class VentaRepositorio : Repositorio<Venta>, IVentaRepositorio
    {
        private readonly AppDbContext _context; // Guardamos el contexto para usarlo acá adentro

        public VentaRepositorio(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Venta>> ObtenerHistorial()
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(v => v.Pagos)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }

        public async Task<Venta?> ActualizarMontoAbonado(int id, decimal montoAbonado)
        {
            var venta = await _context.Ventas.FirstOrDefaultAsync(v => v.Id == id);
            if (venta == null)
                return null;

            venta.MontoAbonado = montoAbonado;
            await _context.SaveChangesAsync();
            return venta;
        }

        public async Task<PagoVenta?> RegistrarPago(int ventaId, decimal monto, DateTime fecha)
        {
            var venta = await _context.Ventas.FirstOrDefaultAsync(v => v.Id == ventaId);
            if (venta == null)
                return null;

            var pago = new PagoVenta
            {
                VentaId = ventaId,
                Monto = monto,
                Fecha = fecha
            };

            _context.PagosVentas.Add(pago);
            venta.MontoAbonado += monto;
            await _context.SaveChangesAsync();

            return pago;
        }

        public async Task<Venta?> RegistrarVentaConDetalles(Venta venta)
        {
            // Iniciamos la transacción
            using var transaccion = await _context.Database.BeginTransactionAsync();
            try
            {
                if (venta.Detalles == null || venta.Detalles.Count == 0)
                    throw new InvalidOperationException("La venta debe tener al menos un producto.");

                // 1. Validar y descontar el stock. El precio y el total los define el servidor
                //    con el precio actual del producto: no se confía en lo que llegue del navegador.
                decimal total = 0;
                foreach (var detalle in venta.Detalles)
                {
                    if (detalle.Cantidad <= 0)
                        throw new InvalidOperationException("La cantidad de cada producto debe ser mayor a cero.");

                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException($"El producto con Id {detalle.ProductoId} no existe.");

                    if (!producto.Activo)
                        throw new InvalidOperationException($"El producto '{producto.Nombre}' no está disponible para la venta.");

                    if (producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"Stock insuficiente de '{producto.Nombre}': pediste {detalle.Cantidad} y quedan {producto.Stock}.");

                    producto.Stock -= detalle.Cantidad;

                    detalle.PrecioUnitario = producto.Precio;
                    detalle.Producto = null;
                    detalle.Venta = null;
                    total += detalle.Cantidad * producto.Precio;
                }

                venta.MontoTotal = total;

                if (venta.MontoAbonado < 0 || venta.MontoAbonado > venta.MontoTotal)
                    throw new InvalidOperationException("El monto cobrado no puede ser negativo ni mayor al total de la venta.");

                // El cobro inicial (seña o pago total) queda registrado como un pago más,
                // así el historial de pagos suma siempre lo que figura como abonado.
                venta.Pagos = new List<PagoVenta>();
                if (venta.MontoAbonado > 0)
                {
                    venta.Pagos.Add(new PagoVenta { Fecha = venta.Fecha, Monto = venta.MontoAbonado });
                }
                // 1. Buscamos el primer usuario que exista en la base de datos que está usando la API
                var usuarioReal = _context.Usuarios.FirstOrDefault();

                // 2. Si la tabla está vacía (porque es una base de datos distinta), creamos uno en el acto
                if (usuarioReal == null)
                {
                    usuarioReal = new Usuario { Nombre = "Cajero Sistema", Contrasenia = "123456" };
                    _context.Usuarios.Add(usuarioReal);
                    _context.SaveChanges(); // Guardamos para que SQL le genere un ID real
                }

                // 3. Le asignamos a la venta el ID de ese usuario que sabemos con 100% de seguridad que existe
                venta.UsuarioId = usuarioReal.Id;
                venta.Usuario = null; // Cortamos el lazo fantasma por las dudas

                // 2. Guardar la venta (Entity Framework guarda los detalles automáticamente)
                await _context.Ventas.AddAsync(venta);
              
                await _context.SaveChangesAsync();

                // 3. Si todo salió bien, confirmamos la transacción
                await transaccion.CommitAsync();

                return venta;
            }
            catch (Exception)
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }
    }
}
