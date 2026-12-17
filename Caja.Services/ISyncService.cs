using System.Threading.Tasks;

namespace Caja.Core.Interfaces
{
    public interface ISyncService
    {
        Task SincronizarVentasPendientesAsync();
        Task<bool> VerificarEstadoServidorAsync();
        Task SincronizarClientesAsync();
    }
}
