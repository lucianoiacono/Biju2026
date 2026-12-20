using Biju2026.Shared.DTO;

namespace Biju2026.Shared
{
    public class ProductoReposicion
    {
        public ProductoDTO Producto { get; set; } = new ProductoDTO();

        // Unidades vendidas en los últimos días analizados (ver Reposicion.DiasAnalizados)
        public int VendidasPeriodo { get; set; }

        // Para cuántos días alcanza el stock actual al ritmo de ventas reciente. Null si no hay ventas.
        public decimal? DiasDeStock { get; set; }

        // "Sin stock", "Stock bajo" o "Se agota pronto"
        public string Estado { get; set; } = string.Empty;

        // 0 = más urgente
        public int Prioridad { get; set; }
    }

    public static class Reposicion
    {
        // Ventana de tiempo con la que se calcula el ritmo de ventas
        public const int DiasAnalizados = 30;

        // Se avisa "se agota pronto" si el stock alcanza para esta cantidad de días o menos
        public const int DiasDeAviso = 14;

        public const string SinStock = "Sin stock";
        public const string StockBajo = "Stock bajo";
        public const string SeAgotaPronto = "Se agota pronto";

        /// <summary>
        /// Productos activos que conviene reponer, del más urgente al menos urgente:
        /// sin stock, con stock bajo (igual o menor al umbral) o que se agotan en pocos días
        /// según lo vendido en los últimos 30 días.
        /// </summary>
        public static List<ProductoReposicion> Calcular(
            IEnumerable<ProductoDTO> productos,
            IEnumerable<VentaHistorialDTO> ventas,
            int umbralStockBajo,
            DateTime hoy)
        {
            var desde = hoy.Date.AddDays(-DiasAnalizados);

            var vendidasPorProducto = ventas
                .Where(v => v.Fecha >= desde)
                .SelectMany(v => v.Detalles)
                .GroupBy(d => d.ProductoId)
                .ToDictionary(g => g.Key, g => g.Sum(d => d.Cantidad));

            var resultado = new List<ProductoReposicion>();

            foreach (var producto in productos.Where(p => p.Activo))
            {
                var vendidas = vendidasPorProducto.TryGetValue(producto.Id, out var cantidad) ? cantidad : 0;

                decimal? dias = null;
                if (vendidas > 0 && producto.Stock > 0)
                {
                    dias = (decimal)producto.Stock * DiasAnalizados / vendidas;
                }

                string estado;
                int prioridad;

                if (producto.Stock <= 0)
                {
                    estado = SinStock;
                    prioridad = 0;
                }
                else if (producto.Stock <= umbralStockBajo)
                {
                    estado = StockBajo;
                    prioridad = 1;
                }
                else if (dias.HasValue && dias.Value <= DiasDeAviso)
                {
                    estado = SeAgotaPronto;
                    prioridad = 2;
                }
                else
                {
                    continue;
                }

                resultado.Add(new ProductoReposicion
                {
                    Producto = producto,
                    VendidasPeriodo = vendidas,
                    DiasDeStock = dias,
                    Estado = estado,
                    Prioridad = prioridad
                });
            }

            return resultado
                .OrderBy(r => r.Prioridad)
                .ThenByDescending(r => r.VendidasPeriodo)
                .ThenBy(r => r.Producto.Stock)
                .ThenBy(r => r.Producto.Nombre)
                .ToList();
        }
    }
}
