using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class SesionCaja
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public int SucursalId { get; set; }
        public Sucursal Sucursal { get; set; } = null!;

        public DateTime FechaApertura { get; set; } = DateTime.Now;
        public DateTime? FechaCierre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoInicial { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MontoFinalFisico { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MontoFinalSistema { get; set; }

        [Column(TypeName = "decimal(18,2)")]

        public decimal? Diferencia { get; set; }

        public string Estado { get; set; } = "Abierta"; // Estados: "Abierta", "Cerrada"

    }
}
