using Caja.Core.Constantes;
using Caja.Core.DTOs;
using Caja.Core.Entidades;
using Caja.Data;
using Caja.Integracion;
using Caja.Core.ModelsCore; // Modelos oficiales del Core
using System;
using System.Collections.Generic;
using System.Linq;
using Caja.Core.Interfaces;

namespace Caja.Services
{
    public class CajaService : ICajaService
    {
        private ICoreApiCliente? _apiCliente;
        private readonly ILogService _log;
        private readonly CajaRepository _cajaRepository;

        // Usamos la SesionCaja del ModelsCore
        private static Caja.Core.ModelsCore.SesionCaja _sesionActual;

        public CajaService(ICoreApiCliente? apiCliente, ILogService log, CajaRepository cajaRepository)
        {
            _apiCliente = apiCliente;
            _log = log;
            _cajaRepository = cajaRepository;
            ActualizarEstadoSesionLocal();
        }

        public void ConfigurarApiCliente(ICoreApiCliente apiCliente)
        {
            _apiCliente = apiCliente;
        }

        private void ActualizarEstadoSesionLocal()
        {
            // Busca en SQLite si hay una sesión abierta al iniciar
            var sesionSql = _cajaRepository.ObtenerSesionActiva();
            if (sesionSql != null)
            {
                _sesionActual = new Caja.Core.ModelsCore.SesionCaja
                {
                    // Usamos Convert.ToInt32 para manejar el número que envía SQLite
                    Id = Convert.ToInt32(sesionSql.Id),
                    Estado = sesionSql.Estado,

                    // TIP: Es muy recomendable usar Convert.ToDecimal aquí también 
                    // por si SQLite devuelve un double o un long en lugar de decimal
                    MontoInicial = Convert.ToDecimal(sesionSql.MontoInicial)
                };
            }
        }

        public bool EstaAbierta() => _sesionActual != null && _sesionActual.Estado == "Abierta";

        public string GetSesionActualId() => _sesionActual?.Id.ToString() ?? string.Empty;

        // --- MÉTODOS DE CATÁLOGO (CORREGIDOS) ---
        public List<Cliente> ObtenerClientesLocales() => _cajaRepository.GetClientes();

        public List<Servicio> ObtenerServiciosLocales() => _cajaRepository.GetServicios();

        public List<Empleado> ObtenerEmpleadosLocales() => _cajaRepository.GetEmpleados();

        // --- MÉTODOS DE VENTA ---
        public bool RegistrarVentaCompleta(VentaLocal venta, List<VentaDetalleLocal> detalles)
        {
            try
            {
                // Registramos en SQLite usando la transacción que definimos
                return _cajaRepository.GuardarVentaLocal(venta, detalles);
            }
            catch (Exception ex)
            {
                _log.Escribir(LogNivel.ERROR, "Fallo al registrar venta en SQLite", "Sistema", ex);
                return false;
            }
        }

        public decimal GetBalanceActual()
        {
            // Llama al repositorio que acabamos de actualizar
            return _cajaRepository.ObtenerBalanceActual();
        }
        public bool IniciarCaja(int usuarioId, int sucursalId, decimal montoInicial, string nombreUsuario)
        {
            if (EstaAbierta()) return false;

            var nuevaSesion = new Caja.Core.ModelsCore.SesionCaja
            {
                UsuarioId = usuarioId,
                SucursalId = sucursalId,
                FechaApertura = DateTime.Now,
                MontoInicial = montoInicial,
                Estado = "Abierta"
            };

            // Guardamos en SQLite
            if (_cajaRepository.AbrirSesion(nuevaSesion))
            {
                _sesionActual = nuevaSesion;
                return true;
            }
            return false;
        }
        public List<VentaLocal> ObtenerHistorialLocal()
        {
            try
            {
                // Llamamos al repositorio para obtener todas las ventas guardadas en SQLite
                return _cajaRepository.ObtenerTodasLasVentas();
            }
            catch (Exception ex)
            {
                _log.Escribir(LogNivel.ERROR, "Fallo al recuperar historial desde SQLite", "Sistema", ex);
                return new List<VentaLocal>();
            }
        }
        public bool TieneVentasPendientes() => _cajaRepository.HayVentasPendientes();

        public string ObtenerEstadoCajaTexto() => _sesionActual != null ? _sesionActual.Estado.ToUpper() : "CERRADA";

        public bool CerrarCaja(decimal montoFisico, string usuario)
        {
            if (_sesionActual == null) return false;
            _sesionActual.Estado = "Cerrado";
            return _cajaRepository.CerrarSesion(_sesionActual.Id, montoFisico);
        }

        // En el proyecto Caja.Services
        public List<VentaLocal> ObtenerHistorial(DateTime? fecha, string factura, string cliente,
                                                string cajero, string condicion, string metodo, string estadoSinc)
        {
            try
            {
                // Le pasamos los filtros al repositorio para que SQLite haga el trabajo sucio
                return _cajaRepository.ObtenerVentasFiltradas(fecha, factura, cliente, cajero, condicion, metodo, estadoSinc);
            }
            catch (Exception ex)
            {
                _log.Escribir(LogNivel.ERROR, "Error al filtrar historial", "Sistema", ex);
                return new List<VentaLocal>();
            }
        }
        public List<FacturaDto> ObtenerDatosReporte(string ventaId)
        {
            // Llamamos al repositorio que ya tiene el query con JOINs
            return _cajaRepository.ObtenerDatosParaReporte(ventaId);
        }
        public bool RegistrarCotizacion(CotizacionDto cotizacion)
        {
            // Aquí podrías agregar lógica extra, como validar que el cliente sea válido
            return _cajaRepository.GuardarCotizacionLocal(cotizacion);
        }
        public async Task<bool> RegistrarCotizacionAsync(CotizacionDto cotizacion)
        {
            // 1. Guardar localmente en SQLite (¡Esto siempre debe funcionar!)
            bool guardadoLocal = _cajaRepository.GuardarCotizacionLocal(cotizacion);

            if (!guardadoLocal) return false;

            // 2. Intentar enviar al API (Protegido contra nulos y caídas)
            try
            {
                if (_apiCliente != null)
                {
                    var respuesta = await _apiCliente.EnviarCotizacionAsync(cotizacion);
                    // Manejar la respuesta del API...
                }
                else
                {
                    // Si el API es nulo, dejamos la cotización como "Pendiente de Sincronizar" 
                    // pero le decimos al usuario que el guardado local fue un éxito.
                }
            }
            catch (Exception ex)
            {
                // Aquí puedes usar tu _logService para registrar que el API falló,
                // pero NO retornamos false, porque la cotización sí se guardó en SQLite.
            }

            // Retornamos true porque localmente ya está segura
            return true;
        }
        public List<CuentaPorCobrarDto> ObtenerListadoCxC()
        {
            return _cajaRepository.ObtenerCuentasPendientes();
        }
        public bool RegistrarAbono(int cxcId, decimal monto)
        {
            // Aquí llamamos al repositorio que sí tiene la conexión a la DB
            return _cajaRepository.RegistrarAbonoLocal(cxcId, monto);
        }
        // En la Interfaz e Implementación
        public List<PagoHistorialDto> ObtenerHistorialPagos(int? clienteId = null, string noFactura = null, DateTime? fecha = null)
        {
            try
            {
                return _cajaRepository.ObtenerHistorialPagos(clienteId, noFactura, fecha);
            }
            catch (Exception)
            {
                return new List<PagoHistorialDto>();
            }
        }
        public List<AbonoSincronizacionDto> ObtenerAbonosPendientesSincronizar()
        {
            return _cajaRepository.ObtenerAbonosPendientesSincronizar();
        }
        public bool MarcarAbonoSincronizado(int localId)
        {
            // Este método le dice al Repositorio que cambie el estado a 'Sincronizado'
            return _cajaRepository.ActualizarEstadoSincronizacionAbono(localId, "Sincronizado");
        }
        public List<MovimientoCaja> ObtenerHistorialCompleto(DateTime? fecha, string factura, string cliente, string empleado, string metodo, string condicion, string sinc)
        {
            // Aquí llamamos al método del repositorio que ya tiene el UNION ALL
            return _cajaRepository.ObtenerHistorialCompleto(fecha, factura, cliente, empleado, metodo, condicion, sinc);
        }

        public decimal ObtenerMontoAperturaSesionActiva()
        {
            return _cajaRepository.ObtenerMontoAperturaSesionActiva();
        }

        public List<MovimientoCaja> ObtenerVentasConDetalles(DateTime fecha)
        {
            return _cajaRepository.ObtenerVentasConDetalles(fecha);
        }

    }
}
