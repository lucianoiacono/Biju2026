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
        public string MedioPago { get; set; }

        // Relación con Usuario (Quién vendió)
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } // Propiedad de navegación como "public Pais Pais"

        // Relación con Cliente
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } // Propiedad de navegación

        // Lista de artículos de esta venta
        public List<DetalleVenta> Detalles { get; set; }
    }
}
