using Caja.Core.DTOs;
using Caja.Core.Entidades;
using Caja.Core.ModelsCore;

namespace Caja.Core.Interfaces
{
    public interface ICajaService
    {
        // Métodos de Sesión
        bool IniciarCaja(int usuarioId, int sucursalId, decimal montoInicial, string nombreUsuario);
        bool EstaAbierta();
        string GetSesionActualId();
        decimal GetBalanceActual();
        // Métodos de Venta (Adaptados al Core)
        bool RegistrarVentaCompleta(VentaLocal venta, List<VentaDetalleLocal> detalles);

        // Catálogos
        List<Cliente> ObtenerClientesLocales();
        List<Servicio> ObtenerServiciosLocales();
        List<Empleado> ObtenerEmpleadosLocales();

        // Si necesitas estos para tu historial, déjalos; si no, bórralos de la interfaz
        List<VentaLocal> ObtenerHistorialLocal();
        bool TieneVentasPendientes();
        string ObtenerEstadoCajaTexto();
        bool CerrarCaja(decimal montoFisico, string usuario);
        List<VentaLocal> ObtenerHistorial(DateTime? fecha, string factura, string cliente,
                                        string cajero, string condicion, string metodo, string estadoSinc);
        List<FacturaDto> ObtenerDatosReporte(string ventaId);
        bool RegistrarCotizacion(CotizacionDto cotizacion);
        Task<bool> RegistrarCotizacionAsync(CotizacionDto cotizacion);
        List<CuentaPorCobrarDto> ObtenerListadoCxC();
        bool RegistrarAbono(int cxcId, decimal monto);
        // En la Interfaz e Implementación
        List<PagoHistorialDto> ObtenerHistorialPagos(int? clienteId = null, string noFactura = null, DateTime? fecha = null);
        // Obtiene los abonos que aún no se han enviado al Core
        List<AbonoSincronizacionDto> ObtenerAbonosPendientesSincronizar();

        // Actualiza el estado en SQLite una vez el API responde OK
        bool MarcarAbonoSincronizado(int localId);
        // Agrega esta línea a la interfaz
        List<MovimientoCaja> ObtenerHistorialCompleto(DateTime? fecha, string factura, string cliente, string empleado, string metodo, string condicion, string sinc);
        decimal ObtenerMontoAperturaSesionActiva();
        List<MovimientoCaja> ObtenerVentasConDetalles(DateTime fecha);
    }
}
