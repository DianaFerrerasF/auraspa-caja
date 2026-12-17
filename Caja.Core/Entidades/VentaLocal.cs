using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.Entidades
{
    // Entidad para la Cabecera de la Venta Local
    public class VentaLocal
    {
        public string Id { get; set; }
        public string SesionCajaId { get; set; }
        public int ClienteId { get; set; } // Requerido por el Core
        public string ClienteNombre { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
        public string CondicionPago { get; set; }
        public string EstadoSincronizacion { get; set; }
        public string UsuarioCajero { get; set; }
    }
}
