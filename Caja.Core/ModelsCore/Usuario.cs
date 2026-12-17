using System.ComponentModel.DataAnnotations;

namespace Caja.Core.ModelsCore
{
    public class Usuario : IValidatableObject
    {
        public int Id { get; set; }

        public int? EmpleadoId { get; set; }
        public Empleado? Empleado { get; set; }

        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public int PerfilId { get; set; }
        public Perfil Perfil { get; set; } = null!;

        public bool Activo { get; set; } = true;
        public int IntentosFallidos { get; set; } = 0;
        public bool Bloqueado { get; set; } = false;
        public DateTime? FechaUltimoCambioPassword { get; set; }

        // REGLA DE VALIDACION para que un Usuario deba estar asociado a un Empleado o a un Cliente, pero no a ambos ni a ninguno
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Regla 1: No pueden estar los dos vacíos
            if (EmpleadoId == null && ClienteId == null)
            {
                yield return new ValidationResult(
                    "Error: El usuario debe estar asociado obligatoriamente a un Empleado o a un Cliente.",
                    new[] { nameof(EmpleadoId), nameof(ClienteId) });
            }

            // Regla 2: No pueden estar los dos llenos al mismo tiempo
            else if (EmpleadoId != null && ClienteId != null)
            {
                yield return new ValidationResult(
                    "Error: Un usuario no puede ser Empleado y Cliente al mismo tiempo. Envíe solo uno.",
                    new[] { nameof(EmpleadoId), nameof(ClienteId) });
            }
        }
    }
}
