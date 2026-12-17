using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class PagoHistorialDto
    {
        public int Id { get; set; }
        public string VentaId { get; set; }
        public string ClienteNombre { get; set; }
        public decimal MontoAbonado { get; set; }
        public string FechaPago { get; set; }
        public string TipoPago { get; set; } // "Parcial" o "Completo"
    }
}
