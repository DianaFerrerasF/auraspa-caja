using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Realiza el login validando credenciales contra el sistema central (Integración).
        /// </summary>
        bool Login(string username, string password);

        /// <summary>
        /// Finaliza la sesión actual del cajero.
        /// </summary>
        void Logout();

        /// <summary>
        /// Retorna el ID del usuario autenticado para fines de auditoría.
        /// </summary>
        int? GetUsuarioActualId();

        /// <summary>
        /// Retorna el ID de la sucursal a la que pertenece el cajero logueado.
        /// </summary>
        int? GetSucursalActualId();

        /// <summary>
        /// Verifica si hay una sesión activa en la aplicación.
        /// </summary>
        bool IsAuthenticated { get; }
    }
}
