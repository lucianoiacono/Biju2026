using System;
using System.Collections.Generic;

namespace Biju2026.Shared.DTO
{
    // Lo que manda la tienda pública al hacer un pedido
    public class PedidoCrearDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Nota { get; set; } = string.Empty;

        // Nombre de la vendedora elegida; vacío = la primera disponible (por turnos)
        public string? Vendedora { get; set; }

        public List<PedidoItemCrearDTO> Items { get; set; } = new List<PedidoItemCrearDTO>();

        // Campo oculto que una persona real nunca completa (trampa para robots)
        public string? Web { get; set; }
    }

    public class PedidoItemCrearDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }

    // Respuesta al hacer un pedido
    public class PedidoCreadoDTO
    {
        public int Numero { get; set; }
        public string? WhatsAppUrl { get; set; }
    }

    // Lo que ve el panel interno
    public class PedidoDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Nota { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public int? UsuarioId { get; set; }
        public string Vendedora { get; set; } = string.Empty;
        public List<PedidoItemDTO> Items { get; set; } = new List<PedidoItemDTO>();
    }

    public class PedidoItemDTO
    {
        public string NombreProducto { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
    }

    public class AsignarPedidoDTO
    {
        public int UsuarioId { get; set; }
    }

    // Vendedoras que atienden pedidos de la tienda (solo el nombre, nunca el número)
    public class VendedoraPublicaDTO
    {
        public string Nombre { get; set; } = string.Empty;
    }

    public class EstadoPedidoDTO
    {
        public string Estado { get; set; } = string.Empty;
    }

    // Lo único de un producto que se muestra al público (sin costos ni datos internos)
    public class ProductoPublicoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
    }
}
