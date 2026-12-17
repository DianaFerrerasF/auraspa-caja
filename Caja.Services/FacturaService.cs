using Caja.Core.DTOs;
using Caja.Integracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly ICoreApiCliente _apiCliente;
        private readonly OfflineService _offlineService; // 1. DECLARAR LA VARIABLE

        // 2. AGREGAR AL CONSTRUCTOR
        public FacturaService(ICoreApiCliente apiCliente, OfflineService offlineService)
        {
            _apiCliente = apiCliente;
            _offlineService = offlineService;
        }

        public bool CrearFactura(FacturaDto factura)
        {
            var exito = _apiCliente.EnviarFactura(factura);
            if (!exito)
            {
                _offlineService.GuardarPendiente("Factura", factura); // AHORA SÍ EXISTIRÁ
                return true;
            }
            return true;
        }
        private bool GuardarLocalmente(FacturaDto factura)
        {
            // Esta lógica se desarrollará a fondo en la ETAPA 5
            return true;
        }
    }
}
