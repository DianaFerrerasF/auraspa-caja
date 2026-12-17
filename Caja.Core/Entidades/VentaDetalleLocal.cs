using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.Entidades
{
    // Entidad para el Detalle de la Venta Local
    public class VentaDetalleLocal
    {
        public string VentaId { get; set; }
        public int ServicioId { get; set; } // Requerido por el Core
        public int EmpleadoId { get; set; } // Requerido por el Core
        public string ServicioNombre { get; set; }
        public decimal PrecioCobrado { get; set; } // Nombre oficial del Core
        public int Cantidad { get; set; }
    }
}
