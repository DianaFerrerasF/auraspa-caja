using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class FacturaDto
    {
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public int SucursalId { get; set; }
        public List<FacturaDetalleDto> Items { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
    }

    public class FacturaDetalleDto
    {
        public int ServicioProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}
