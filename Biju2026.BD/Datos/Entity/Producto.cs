using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class Producto : EntityBase
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Activo { get; set; }
    }
}
