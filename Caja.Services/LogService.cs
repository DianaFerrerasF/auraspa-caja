using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;
using Caja.Services;

public enum LogNivel
{
    INFO,    // Acciones normales (Login, Venta finalizada)
    WARNING, // Cosas sospechosas (Intento de cobro sin fondo suficiente)
    ERROR,   // Excepciones (Fallo de conexión, JSON corrupto)
    AUDIT    // Cambios críticos (Anulación de factura, Cambio de precio)
}

public class LogService : ILogService
{
    private readonly string _pathBase;
    private static readonly object _lock = new object();

    public LogService()
    {
        _pathBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        if (!Directory.Exists(_pathBase)) Directory.CreateDirectory(_pathBase);
    }

    public void Escribir(LogNivel nivel, string mensaje, string usuario = "Sistema", Exception ex = null)
    {
        string nombreArchivo = $"{DateTime.Now:yyyy-MM-dd}.log";
        string rutaCompleta = Path.Combine(_pathBase, nombreArchivo);

        StringBuilder sb = new StringBuilder();
        sb.Append($"[{DateTime.Now:HH:mm:ss}] [{nivel}] [User: {usuario}] - {mensaje}");

        if (ex != null)
        {
            sb.Append($" | EXCEPCIÓN: {ex.Message} | ORIGEN: {ex.StackTrace}");
        }

        lock (_lock)
        {
            File.AppendAllLines(rutaCompleta, new[] { sb.ToString() });
        }
    }
    public void RegistrarEventoAuditoria(string accion, string usuario, string detalle)
    {
        try
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Auditoria");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, $"Audit_{DateTime.Now:yyyyMMdd}.log");

            // Formato profesional: Timestamp | Usuario | Acción | Descripción
            string lineaLog = $"{DateTime.Now:HH:mm:ss} | {usuario.ToUpper()} | {accion.PadRight(15)} | {detalle}";

            File.AppendAllLines(filePath, new[] { lineaLog });
        }
        catch { /* Evitamos que el log detenga la app si falla el disco */ }
    }
}
