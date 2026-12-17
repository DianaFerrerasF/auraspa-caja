namespace Caja.Core.ModelsCore
{
    public class Empleado
    {
        public int Id { get; set; }
        public int SucursalId { get; set; }
        public Sucursal Sucursal { get; set; } = null!;

        public byte TipoDocumento { get; set; } // Usamos byte para ahorrar espacio, equivale a TINYINT en SQL

        // Al usar string, EntityFramework Core lo convertirá a NVARCHAR o VARCHAR en SQL
        public string Documento { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        // Esta propiedad hace el equivalente al getDate()
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
