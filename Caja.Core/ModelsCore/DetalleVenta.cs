using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Caja.Core.ModelsCore
{
    public class DetalleVenta
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;
        public int? ServicioId { get; set; }
        public Servicio? Servicio { get; set; }

        public int? ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int? EmpleadoId { get; set; }
        public Empleado? Empleado { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioCobrado { get; set; } // default precio base

        // REGLA DE VALIDACION para que un DetalleCotizacion deba estar asociado a un Servicio o a un Producto, pero no a ambos ni a ninguno
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Regla 1: No pueden estar los dos vacíos
            if (ServicioId == null && ProductoId == null)
            {
                yield return new ValidationResult(
                    "Error: El detalle de cotización debe estar asociado obligatoriamente a un Servicio o a un Producto.",
                    new[] { nameof(ServicioId), nameof(ProductoId) });
            }

            // Regla 2: No pueden estar los dos llenos al mismo tiempo
            else if (ServicioId != null && ProductoId != null)
            {
                yield return new ValidationResult(
                    "Error: Un detalle de cotización no puede estar asociado a un Servicio y a un Producto al mismo tiempo. Envíe solo uno.",
                    new[] { nameof(ServicioId), nameof(ProductoId) });
            }
        }
    }
}
