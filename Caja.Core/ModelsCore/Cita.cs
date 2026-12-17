namespace Caja.Core.ModelsCore
{
    public class Cita
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; } = null!;

        public DateTime FechaHora { get; set; }
        public string Estado { get; set; } = "Pendiente"; //Estados: "Pendiente", "Aprobada", "Rechazada", "Completada"
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
