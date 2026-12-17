using Caja.Core.DTOs;
using Caja.Core.Entidades;
using Caja.Core.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Integracion
{
    /// <summary>
    /// Cliente HTTP de la Caja hacia la Capa de Integración (AuraSpa.Integracion.Api).
    /// La capa de integración enruta todo al Core (CoreUnas) y, si el Core está offline,
    /// encola las transacciones para sincronizarlas luego. De esta forma la Caja nunca
    /// habla directo con el Core: siempre va a través de la integración.
    /// </summary>
    public class CoreApiClienteHttp : ICoreApiCliente
    {
        private readonly HttpClient _httpClient;
        private readonly ICajaService _cajaService;
        private string? _jwt;

        public CoreApiClienteHttp(ICajaService cajaService)
        {
            var handler = new HttpClientHandler
            {
                // En desarrollo local permitimos certificados self-signed de la integración.
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(IntegracionConfig.BaseUrl),
                Timeout = TimeSpan.FromSeconds(Math.Max(5, IntegracionConfig.TimeoutSegundos))
            };
            _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            _httpClient.DefaultRequestHeaders.Add("X-Channel", IntegracionConfig.Canal);
            _httpClient.DefaultRequestHeaders.Add("X-Integration-Name", "Caja.NailsCenter");

            if (!string.IsNullOrWhiteSpace(IntegracionConfig.ApiKey))
            {
                _httpClient.DefaultRequestHeaders.Add(
                    IntegracionConfig.ApiKeyHeader, IntegracionConfig.ApiKey);
            }

            _cajaService = cajaService;
        }

        public bool Autenticar(string usuario, string password)
        {
            try
            {
                var loginData = new { nombreUsuario = usuario, password };
                var json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = _httpClient.PostAsync("api/integracion/auth/login", content).Result;
                var body = response.Content.ReadAsStringAsync().Result;
                RegistrarLog(json, $"{response.StatusCode} {body}");

                if (!response.IsSuccessStatusCode) return false;

                try
                {
                    dynamic? parsed = JsonConvert.DeserializeObject<dynamic>(body);
                    string? token = parsed?.token ?? parsed?.Token ?? parsed?.access_token;
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        _jwt = token;
                        _httpClient.DefaultRequestHeaders.Remove("Authorization");
                        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                    }
                }
                catch { /* si no viene token, seguimos autenticados por API key */ }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool EnviarFactura(FacturaDto factura)
        {
            try
            {
                var payload = new
                {
                    clienteId = factura.ClienteId,
                    sesionCajaId = (int?)null,
                    condicionPago = NormalizarCondicionPago(factura.MetodoPago),
                    totalMonto = factura.Total,
                    totalPagado = factura.Total,
                    origen = IntegracionConfig.Canal,
                    detalles = factura.Items?.Select(i => new
                    {
                        servicioId = (int?)i.ServicioProductoId,
                        productoId = (int?)null,
                        empleadoId = (int?)null,
                        cantidad = i.Cantidad,
                        precioCobrado = i.Precio * Math.Max(i.Cantidad, 1)
                    }).ToList()
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = _httpClient.PostAsync("api/integracion/ventas", content).Result;

                RegistrarLog(json, response.StatusCode.ToString());

                // La integración devuelve 202 Accepted cuando el Core está caído y se encoló:
                // eso también cuenta como "la capa de integración ya lo tiene".
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public bool EnviarMovimiento(MovimientoCaja movimiento)
        {
            try
            {
                var json = JsonConvert.SerializeObject(movimiento);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = _httpClient.PostAsync("api/integracion/caja/movimientos", content).Result;
                RegistrarLog(json, response.StatusCode.ToString());
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public List<ServicioDto> ObtenerServiciosActualizados()
        {
            try
            {
                var response = _httpClient.GetAsync("api/integracion/catalogo/servicios").Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<List<ServicioDto>>(json) ?? new List<ServicioDto>();
                }
            }
            catch { }
            return new List<ServicioDto>();
        }

        public List<Caja.Core.ModelsCore.Cliente> ObtenerClientesActualizados()
        {
            try
            {
                var response = _httpClient.GetAsync("api/integracion/catalogo/clientes").Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<List<Caja.Core.ModelsCore.Cliente>>(json)
                           ?? new List<Caja.Core.ModelsCore.Cliente>();
                }
            }
            catch { }
            return new List<Caja.Core.ModelsCore.Cliente>();
        }

        public async Task<bool> VerificarConexionAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("health");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EnviarVentaAlCoreAsync(VentaLocal venta, IReadOnlyList<VentaDetalleLocal> detalles)
        {
            try
            {
                var payload = new
                {
                    clienteId = venta.ClienteId,
                    sesionCajaId = (int?)null,
                    condicionPago = string.IsNullOrWhiteSpace(venta.CondicionPago)
                        ? NormalizarCondicionPago(venta.MetodoPago)
                        : venta.CondicionPago,
                    origen = IntegracionConfig.Canal,
                    totalMonto = venta.Total,
                    totalPagado = EsCredito(venta.CondicionPago) ? 0m : venta.Total,
                    fechaHora = venta.Fecha,
                    metodoPago = venta.MetodoPago,
                    usuarioCajero = venta.UsuarioCajero,
                    localId = venta.Id,
                    detalles = detalles.Select(d => new
                    {
                        servicioId = (int?)d.ServicioId,
                        productoId = (int?)null,
                        empleadoId = (int?)null,
                        cantidad = Math.Max(d.Cantidad, 1),
                        precioCobrado = d.PrecioCobrado * Math.Max(d.Cantidad, 1)
                    }).ToList()
                };

                var response = await _httpClient.PostAsJsonAsync("api/integracion/ventas", payload);
                RegistrarLog(JsonConvert.SerializeObject(payload), response.StatusCode.ToString());
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<HttpResponseMessage> EnviarCotizacionAsync(CotizacionDto cotizacion)
        {
            var response = await _httpClient.PostAsJsonAsync("api/integracion/cotizaciones", cotizacion);
            RegistrarLog(JsonConvert.SerializeObject(cotizacion), response.StatusCode.ToString());
            return response;
        }

        public async Task<List<Caja.Core.DTOs.OrdenWebDto>> ObtenerOrdenesPendientesWebAsync(int clienteId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/integracion/ordenes-web/pendientes/{clienteId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Caja.Core.DTOs.OrdenWebDto>>(json)
                           ?? new List<Caja.Core.DTOs.OrdenWebDto>();
                }
            }
            catch { }
            return new List<Caja.Core.DTOs.OrdenWebDto>();
        }

        public async Task<bool> PagarOrdenWebAsync(int ordenId, string metodoPago)
        {
            try
            {
                var payload = new { MetodoPago = metodoPago };
                var response = await _httpClient.PutAsJsonAsync(
                    $"api/integracion/ordenes-web/{ordenId}/pagar", payload);
                RegistrarLog($"PagarOrdenWeb {ordenId} metodo={metodoPago}", response.StatusCode.ToString());
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task SincronizarAbonosAsync()
        {
            var abonosPendientes = _cajaService.ObtenerAbonosPendientesSincronizar();
            if (abonosPendientes.Count == 0) return;

            foreach (var abono in abonosPendientes)
            {
                try
                {
                    // Todos los abonos pasan por la integración; ella los enruta al Core
                    // o los encola si está offline.
                    var response = await _httpClient.PostAsJsonAsync("api/integracion/ventas", abono);
                    RegistrarLog(JsonConvert.SerializeObject(abono), response.StatusCode.ToString());

                    if (response.IsSuccessStatusCode)
                    {
                        _cajaService.MarcarAbonoSincronizado(abono.LocalId);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Fallo de sincronización para Abono {abono.LocalId}: {ex.Message}");
                }
            }
        }

        private static string NormalizarCondicionPago(string? metodo) => metodo?.ToUpperInvariant() switch
        {
            "EFECTIVO" => "AlContado",
            "TARJETA" => "AlContado",
            "TRANSFERENCIA" => "AlContado",
            "CONTADO" => "AlContado",
            "TARJETA DE DEBITO" => "AlContado",
            "TARJETA DE CRÉDITO" => "CREDITO",
            "CREDITO" => "CREDITO",
            "CRÉDITO" => "CREDITO",
            _ => "AlContado"
        };

        private static bool EsCredito(string? condicionPago)
        {
            var valor = condicionPago?.Trim().ToUpperInvariant();
            return valor == "CREDITO" || valor == "CRÉDITO";
        }

        private void RegistrarLog(string peticion, string respuesta)
        {
            try
            {
                string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                string filePath = Path.Combine(directoryPath, $"Log_{DateTime.Now:yyyyMMdd}.txt");
                string logEntry =
                    $"[{DateTime.Now:HH:mm:ss}] REQUEST : {peticion}{Environment.NewLine}" +
                    $"[{DateTime.Now:HH:mm:ss}] RESPONSE: {respuesta}{Environment.NewLine}" +
                    $"{new string('-', 50)}{Environment.NewLine}";

                File.AppendAllText(filePath, logEntry);
            }
            catch
            {
                // Log no crítico.
            }
        }
    }
}
