namespace Caja.Core.DTOs
{
    public class CotizacionDto
    {
        public string Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // Esta lista contendrá los servicios cotizados
        public List<CotizacionDetalleDto> Detalles { get; set; } = new List<CotizacionDetalleDto>();
    }

    public class CotizacionDetalleDto
    {
        public int ServicioId { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal => Cantidad * PrecioUnitario;
    }
}
