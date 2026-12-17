using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class CuentasCobrar
    {
        public int Id { get; set; }

        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public DateTime FechaHora { get; set; } = DateTime.Now;
        public DateTime? FechaPago { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalMonto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPagado { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Saldo { get; private set; }

        public string Estado { get; set; } = "Pendiente"; // Estados: "Pendiente", "Pagada", "Vencida"

    }
}
