using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;

namespace Biju2026.Repositorio
{
    public class ProductoRepositorio : Repositorio<Producto> , IProductoRepositorio
    {
        // Cambiá "AppDbContext" por el nombre real de tu DbContext si se llama distinto
        public ProductoRepositorio(AppDbContext context) : base(context)
        {
        }
    }
}
