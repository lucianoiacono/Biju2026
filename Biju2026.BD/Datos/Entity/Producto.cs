using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class Producto : EntityBase
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        [Required(ErrorMessage = "El precio es obligatorio.")]
        public decimal Precio { get; set; }
        public int Stock { get; set; } // Valor predeterminado en caso de que no se proporcione un valor
        public bool Activo { get; set; }
        public string? ImagenUrl { get; set; }
    }
}
