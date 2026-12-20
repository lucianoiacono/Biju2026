using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.Shared.DTO
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? ImagenUrl { get; set; }
        public bool Activo { get; set; }
    }
}
