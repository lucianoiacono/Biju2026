using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biju2026.BD.Datos.Entity
{
    // Pedido hecho desde la tienda pública (todavía no es una venta)
    public class Pedido : EntityBase
    {
        public DateTime Fecha { get; set; }

        [Required]
        [MaxLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(25)]
        public string Celular { get; set; } = string.Empty;

        [MaxLength(300)]
        public string Nota { get; set; } = string.Empty;

        // Nuevo, Confirmado, Entregado o Cancelado (ver Biju2026.Shared.EstadoPedido)
        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "Nuevo";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        // Vendedora que atiende el pedido (vacío si no se pudo asignar)
        public int? UsuarioId { get; set; }

        public List<PedidoItem> Items { get; set; } = new List<PedidoItem>();
    }

    public class PedidoItem : EntityBase
    {
        public int PedidoId { get; set; }

        public int ProductoId { get; set; }

        // Se guarda el nombre y el precio del momento del pedido, por si después cambian
        [MaxLength(100)]
        public string NombreProducto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }

        public int Cantidad { get; set; }
    }
}
