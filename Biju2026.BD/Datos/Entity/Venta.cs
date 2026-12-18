using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class Venta : EntityBase
    {
        public DateTime Fecha { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoAbonado { get; set; }
        public string MedioPago { get; set; } = string.Empty;


        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; } 

       
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; } 

   
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>(); // nose si esta bien el " = new List<DetalleVenta>(); "
        public List<PagoVenta> Pagos { get; set; } = new List<PagoVenta>();
    }
}
