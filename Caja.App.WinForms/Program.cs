using Caja.Integracion;
using Caja.Services;
using Caja.Core.Interfaces;
using Caja.Data; // <--- AGREGAR ESTO PARA VER EL REPOSITORIO

namespace Caja.App.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // ?? FORZAR EL PERMISO PARA EL REPORTE RDLC EN .NET 8
AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);

            ApplicationConfiguration.Initialize();

            // 0. Base de Datos
            DatabaseBootstrap.Setup();

            // 1. Instanciar el Repositorio (Pieza base)
            var cajaRepository = new CajaRepository(DatabaseBootstrap.ConnectionString);


            // 2. Instanciar Servicios que no dependen de otros
            ILogService logService = new LogService();

            // 3. Crear el Cliente API y el CajaService 
            // Nota: Como se necesitan mutuamente, los instanciamos con cuidado
            // Primero el servicio con el repo
            var cajaService = new CajaService(null, logService, cajaRepository);

            // Ahora el Cliente API pasando el servicio (Arregla Error 1 de la captura)
            ICoreApiCliente apiCliente = new CoreApiClienteHttp(cajaService);
            cajaService.ConfigurarApiCliente(apiCliente);

            // 4. Inyectar el apiCliente ahora que existe
            IAuthService authService = new AuthService(apiCliente);
            ISyncService syncService = new SyncService(cajaService, apiCliente, cajaRepository);

            // 5. El punto de entrada visual (Arregla Error 2 de la captura)
            // Pasamos los 4 argumentos que FrmLoginCaja espera ahora
            Application.Run(new FrmLoginCaja(authService, cajaService, logService, apiCliente, syncService));
        }
    }
}
