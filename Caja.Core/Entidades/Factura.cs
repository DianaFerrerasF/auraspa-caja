using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.Entidades
{
    public class Factura
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } // Ejemplo: FAC-001 para reportes
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; } // Quién realizó la venta (Cajero)
        public int SucursalId { get; set; } // Dónde se realizó la venta
        public DateTime Fecha { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }

        public string MetodoPago { get; set; } // CASH, CARD
        public string EstadoSincronizacion { get; set; } // PENDIENTE, SINCRONIZADO

        // Relación con el detalle (Servicios realizados)
        public List<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
    }

    public class FacturaDetalle
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public int ServicioProductoId { get; set; } // ID de "Manicura", "Esmalte", etc.
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal MontoDetalle => Cantidad * PrecioUnitario;
    }
}
