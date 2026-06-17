using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.BD.Datos.Entity
{
    public class Cliente : EntityBase
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Celular { get; set; }
        public string Mail { get; set; }
        public string Nota { get; set; }
    }
}
