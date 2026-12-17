using Caja.Integracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Services
{
 public class AuthService : IAuthService
    {
        private readonly ICoreApiCliente _apiCliente;

        // Usamos solo estas para no confundirnos
        private int? _usuarioActualId;
        private int? _sucursalActualId;
        private bool _isAuthenticated;

        public AuthService(ICoreApiCliente apiCliente)
        {
            _apiCliente = apiCliente;
            _isAuthenticated = false;
        }

        public bool IsAuthenticated => _isAuthenticated;

        public bool Login(string username, string password)
        {
            try
            {
                if (_apiCliente.Autenticar(username, password))
                {
                    _usuarioActualId = 1;
                    _sucursalActualId = 101;
                    _isAuthenticated = true;
                    return true;
                }
            }
            catch
            {
                // Si integracion/Core no estan disponibles, se permite el usuario local de contingencia.
            }

            // --- USUARIO BASE PARA PRUEBAS ---
            if (username == "admin" && password == "nails123")
            {
                _usuarioActualId = 1;      // <--- CAMBIADO: Antes tenías _usuarioLogueadoId
                _sucursalActualId = 101;
                _isAuthenticated = true;   // <--- IMPORTANTE: Activar el flag
                return true;
            }

            return false;
        }

        public void Logout()
        {
            _usuarioActualId = null;
            _sucursalActualId = null;
            _isAuthenticated = false;
        }

        // Ahora estos métodos sí devolverán los datos que guardaste en Login
        public int? GetUsuarioActualId() => _usuarioActualId;
        public int? GetSucursalActualId() => _sucursalActualId;
    }
}
