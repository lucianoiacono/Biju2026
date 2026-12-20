using System;
using System.Collections.Generic;

namespace Biju2026.Shared.DTO
{
    // Shape returned by GET api/Ventas. Kept in Shared so the Blazor client
    // can read the controller response without referencing the server entities.
    public class VentaHistorialDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoAbonado { get; set; }
        public string MedioPago { get; set; } = string.Empty;

        public ClienteHistorialDTO? Cliente { get; set; }
        public List<DetalleVentaHistorialDTO> Detalles { get; set; } = new List<DetalleVentaHistorialDTO>();
        public List<PagoVentaHistorialDTO> Pagos { get; set; } = new List<PagoVentaHistorialDTO>();

        // Lo que todavía falta cobrar (nunca negativo).
        public decimal Saldo()
        {
            var saldo = MontoTotal - MontoAbonado;
            return saldo < 0 ? 0 : saldo;
        }

        // Todos los pagos de la venta, del más nuevo al más viejo.
        // Si lo abonado es más que la suma de los pagos registrados, la diferencia es el cobro
        // inicial (seña o pago total al vender): las ventas anteriores a la tabla de pagos no
        // lo tienen guardado como pago, y de esta forma también aparece en la lista.
        public List<PagoVentaHistorialDTO> PagosCompletos()
        {
            var lista = new List<PagoVentaHistorialDTO>(Pagos ?? new List<PagoVentaHistorialDTO>());
            var cobroInicial = MontoAbonado - lista.Sum(p => p.Monto);

            if (cobroInicial > 0)
            {
                lista.Add(new PagoVentaHistorialDTO { Id = 0, Fecha = Fecha, Monto = cobroInicial });
            }

            return lista.OrderByDescending(p => p.Fecha).ThenByDescending(p => p.Id).ToList();
        }
    }

    public class ClienteHistorialDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
    }

    public class DetalleVentaHistorialDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public ProductoHistorialDTO? Producto { get; set; }
    }

    public class ProductoHistorialDTO
    {
        public string Nombre { get; set; } = string.Empty;
    }

    public class PagoVentaHistorialDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
    }
}
