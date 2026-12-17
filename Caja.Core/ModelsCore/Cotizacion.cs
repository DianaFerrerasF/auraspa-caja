using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class Cotizacion
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalMonto { get; set; }

        public string Estado { get; set; } = "Pendiente";

        public List<DetalleCotizacion> Detalles { get; set; } = new List<DetalleCotizacion>();

    }
}
