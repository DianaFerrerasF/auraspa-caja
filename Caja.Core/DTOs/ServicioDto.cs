using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Core.DTOs
{
    public class ServicioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // Ej: "Uñas Acrílicas"
        public decimal Precio { get; set; }
        public string Categoria { get; set; } // Ej: "Manos", "Pies"
    }
}
