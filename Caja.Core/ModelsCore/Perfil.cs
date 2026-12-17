namespace Caja.Core.ModelsCore
{
    public class Perfil
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty; // Ej: Administrador, Cajero, Cliente Web
        public string? Descripcion { get; set; }
    }
}
