using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.Shared.DTO
{
    public class VentaCreacionDTO
    {
        public decimal MontoTotal { get; set; }
        public decimal MontoAbonado { get; set; }
        public string MedioPago { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public int ClienteId { get; set; }
        public List<DetalleVentaDTO> Detalles { get; set; } = new List<DetalleVentaDTO>();
    }
}
