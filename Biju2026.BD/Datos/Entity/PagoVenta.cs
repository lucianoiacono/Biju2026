using System;

namespace Biju2026.BD.Datos.Entity
{
    public class PagoVenta : EntityBase
    {
        public int VentaId { get; set; }
        public Venta? Venta { get; set; }

        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
    }
}
