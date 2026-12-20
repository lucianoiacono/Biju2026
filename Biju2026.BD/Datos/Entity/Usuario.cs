using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class Usuario : EntityBase
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Contrasenia { get; set; } = string.Empty;

        // "Admin" o "Vendedora" (ver Biju2026.Shared.Roles)
        [MaxLength(20)]
        public string Rol { get; set; } = "Vendedora";

        // Número de WhatsApp (solo dígitos, con código de país). Quien lo tiene recibe pedidos de la tienda.
        [MaxLength(20)]
        public string WhatsApp { get; set; } = string.Empty;
    }
}
