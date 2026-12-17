using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Services
{
    public interface ILogService
    {
        // Nivel por defecto: INFO. Soporta registro de excepciones opcionales.
        void Escribir(LogNivel nivel, string mensaje, string usuario = "Sistema", Exception ex = null);
        void RegistrarEventoAuditoria(string accion, string usuario, string detalle);
    }
}
