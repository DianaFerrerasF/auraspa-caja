using Caja.Core.Entidades;
using Caja.Core.Interfaces;
using Caja.Data;
using Caja.Integracion;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Caja.Services
{
    public class SyncService : ISyncService
    {
        private readonly ICajaService _cajaService;
        private readonly ICoreApiCliente _apiCliente;
        private readonly CajaRepository _repo;

        public SyncService(ICajaService cajaService, ICoreApiCliente apiCliente, CajaRepository repo)
        {
            _cajaService = cajaService;
            _apiCliente = apiCliente;
            _repo = repo;
        }

        // SOLUCIÓN AL ERROR DE LA IMAGEN: Implementamos el miembro faltante
        public async Task<bool> VerificarEstadoServidorAsync()
        {
            // Delegamos la responsabilidad al cliente API que ya tiene el HttpClient
            return await _apiCliente.VerificarConexionAsync();
        }

        public async Task SincronizarClientesAsync()
        {
            if (!await VerificarEstadoServidorAsync()) return;
            var clientes = _apiCliente.ObtenerClientesActualizados();
            if (clientes.Count > 0)
                _repo.UpsertClientes(clientes);
        }

        public async Task SincronizarVentasPendientesAsync()
        {
            // 1. Verificamos si hay conexión antes de empezar
            if (!await VerificarEstadoServidorAsync()) return;

            // 2. Obtenemos de SQLite lo que diga 'Pendiente'
            var pendientes = _repo.ObtenerVentasParaSincronizar();

            foreach (var venta in pendientes)
            {
                var detalles = _repo.ObtenerDetallesVenta(venta.Id);

                // 3. Intentar enviar al API del Core
                bool exito = await _apiCliente.EnviarVentaAlCoreAsync(venta, detalles);

                if (exito)
                {
                    // 4. Si el Core respondió OK, actualizamos localmente
                    _repo.MarcarComoSincronizado(venta.Id);
                }
            }
        }
    }
}
