using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.Entidades
{
    public class MovimientoCaja
    {
        public string Id { get; set; }
        public string NumeroFactura { get; set; } // Ejemplo: "FAC-0001"
        public string SesionCajaId { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string UsuarioCajero { get; set; }
        public string ClienteNombre { get; set; }
        public string EstadoPago { get; set; }
        public DateTime Fecha { get; set; }
        public string MetodoPago { get; set; } //Metodo de Pago "Efectivo", "Tarjeta"
        public string CondicionPago { get; set; } // "Contado" o "Crédito"
        public DateTime? FechaVencimiento { get; set; } // Solo si es Crédito
        public decimal Monto { get; set; }
        public string Tipo { get; set; }
        public string Concepto { get; set; }
        public string EstadoSincronizacion { get; set; } = "Pendiente";
        public List<Caja.Core.Entidades.VentaDetalleLocal> Detalles { get; set; } = new List<Caja.Core.Entidades.VentaDetalleLocal>();
    }
}
