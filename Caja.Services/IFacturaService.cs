using Caja.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Services
{
    public interface IFacturaService
    {
        bool CrearFactura(FacturaDto factura);
    }
}
