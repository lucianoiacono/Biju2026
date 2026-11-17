using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos.Entity;

namespace Biju2026.Repositorio
{
    public interface IVentaRepositorio : IRepositorio<Venta>
    {
        // Más adelante acá agregaremos el método específico para guardar con detalles
        Task<Venta?> RegistrarVentaConDetalles(Venta venta);
    }
}
