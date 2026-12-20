using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class Cliente : EntityBase
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El apellido no puede tener más de 50 caracteres.")]
        public string Apellido { get; set; } = string.Empty;
        [Required(ErrorMessage = "El celular es obligatorio.")]
        public string Celular { get; set; } = string.Empty;
        [Required(ErrorMessage = "El mail es obligatorio.")]
        public string Mail { get; set; } = string.Empty;
        public string Nota { get; set; } = string.Empty;

        // Quién cargó el cliente. Cada vendedora ve solo los suyos; el admin ve todos.
        // Vacío en los clientes anteriores a este cambio (los ve solo el admin).
        public int? UsuarioId { get; set; }
    } 
}
