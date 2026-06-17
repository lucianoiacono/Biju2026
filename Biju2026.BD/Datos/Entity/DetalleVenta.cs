using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class DetalleVenta : EntityBase
    {
        public int VentaId { get; set; }
        public Venta Venta { get; set; } // Relación con la cabecera

        public int ProductoId { get; set; }
        public Producto Producto { get; set; } // Relación con el artículo vendido

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
