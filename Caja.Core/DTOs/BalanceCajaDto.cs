using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class BalanceCajaDto
    {
        public decimal MontoApertura { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalEgresos { get; set; }
        public decimal SaldoActual => (MontoApertura + TotalIngresos) - TotalEgresos;
    }
}
