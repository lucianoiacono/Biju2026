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
