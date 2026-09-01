using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class DetalleVenta : EntityBase
    {
        public int VentaId { get; set; }
        public Venta? Venta { get; set; } 

        public int ProductoId { get; set; }
        public Producto? Producto { get; set; } 

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
