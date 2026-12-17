using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class PagoDto
    {
        public int FacturaId { get; set; }
        public decimal MontoPagado { get; set; }
        public string MetodoPago { get; set; } // Efectivo, Tarjeta
        public DateTime FechaPago { get; set; }
    }
}
