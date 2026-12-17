namespace Caja.Core.DTOs
{
    public class OrdenWebDto
    {
        public int Id { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal TotalPagado { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = string.Empty;
    }
}
