using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class AbonoSincronizacionDto
    {
        // ID único del abono en tu SQLite (para saber cuál marcar como 'Sincronizado')
        public int LocalId { get; set; }

        // ID de la venta en el Core (el ID que el servidor central reconoce)
        public string CoreVentaId { get; set; }

        public decimal MontoAbonado { get; set; }
        public DateTime FechaPago { get; set; }
        public string TipoPago { get; set; } // Parcial o Completo
        public string MetodoPago { get; set; } // Efectivo, Transferencia, etc.
    }
}
