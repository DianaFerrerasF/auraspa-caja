using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class Servicio
    {
        public int Id { get; set; }

        // Al usar string, EntityFramework Core lo convertirá a NVARCHAR o VARCHAR en SQL
        public string Nombre { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioBase { get; set; }
    }
}