using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class CuentaPorCobrarDto
    {
        public int Id { get; set; }
        public string VentaId { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal SaldoPendiente => MontoTotal - MontoPagado;
        public DateTime FechaVencimiento { get; set; }
        public string Estado { get; set; } // "Pendiente", "Parcial", "Pagado"
    }
}
