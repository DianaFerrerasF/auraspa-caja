using Caja.Core.DTOs;
using Caja.Core.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Integracion
{
    public interface ICoreApiCliente
    {
        bool Autenticar(string usuario, string password);
        // ASEGÚRATE DE QUE ESTA LÍNEA ESTÉ EXACTAMENTE ASÍ:
        bool EnviarFactura(FacturaDto factura);
        bool EnviarMovimiento(Caja.Core.Entidades.MovimientoCaja movimiento);
        List<ServicioDto> ObtenerServiciosActualizados();
        List<Caja.Core.ModelsCore.Cliente> ObtenerClientesActualizados();
        Task<bool> VerificarConexionAsync();
        Task<bool> EnviarVentaAlCoreAsync(VentaLocal venta, IReadOnlyList<VentaDetalleLocal> detalles);
        Task<HttpResponseMessage> EnviarCotizacionAsync(CotizacionDto cotizacion);
        Task SincronizarAbonosAsync();
        Task<List<Caja.Core.DTOs.OrdenWebDto>> ObtenerOrdenesPendientesWebAsync(int clienteId);
        Task<bool> PagarOrdenWebAsync(int ordenId, string metodoPago);
    }
}
