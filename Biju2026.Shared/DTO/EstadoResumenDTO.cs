using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.Shared.DTO
{
    public class EstadoResumenDTO
    {
        // Acá ponés las propiedades básicas que devolvería ese resumen.
        // Seguramente el profe lo usó para devolver algo chiquito, como:
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
