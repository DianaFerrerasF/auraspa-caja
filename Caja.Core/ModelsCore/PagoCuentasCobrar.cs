using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class PagoCuentasCobrar
    {
        public int Id { get; set; }

        public int CuentasCobrarId { get; set; }
        public CuentasCobrar CuentasCobrar { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public string MetodoPago { get; set; } = "Efectivo"; // Métodos de pago: "Efectivo", "Tarjeta", "Transferencia", etc.

        public DateTime FechaHora { get; set; } = DateTime.Now;

    }
}
