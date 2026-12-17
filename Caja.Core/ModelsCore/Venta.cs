using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class Venta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public int? SesionCajaId { get; set; }
        public SesionCaja? SesionCaja { get; set; }

        public int? CotizacionId { get; set; }
        public Cotizacion? Cotizacion { get; set; }
        public DateTime FechaHora { get; set; } = DateTime.Now;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalMonto { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPagado { get; set; }

        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}

