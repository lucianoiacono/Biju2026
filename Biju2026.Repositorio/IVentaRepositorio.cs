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

        // usuarioId = null devuelve las ventas de todos (admin)
        Task<List<Venta>> ObtenerHistorial(int? usuarioId);

        // Ventas de todos desde una fecha, solo con fecha y productos: sirve para calcular
        // qué reponer sin mostrar montos ni clientes de otras personas
        Task<List<Venta>> ObtenerRitmo(DateTime desde);

        Task<Venta?> ActualizarMontoAbonado(int id, decimal montoAbonado);

        Task<PagoVenta?> RegistrarPago(int ventaId, decimal monto, DateTime fecha);

    }
}
