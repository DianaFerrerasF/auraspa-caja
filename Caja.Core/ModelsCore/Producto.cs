using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class Producto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioBase { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockActual { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockMinimo { get; set; }
    }
}
