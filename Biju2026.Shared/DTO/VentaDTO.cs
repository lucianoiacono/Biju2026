using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.Shared.DTO
{
    public class VentaDTO
    {
        public int Id { get; set; }
        public decimal MontoTotal { get; set; }
        public string MedioPago { get; set; } = string.Empty;
    }
}
