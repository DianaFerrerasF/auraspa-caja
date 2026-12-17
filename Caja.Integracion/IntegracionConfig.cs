using System;
using System.IO;
using Newtonsoft.Json.Linq;

namespace Caja.Integracion
{
    public static class IntegracionConfig
    {
        private const string DefaultBaseUrl = "http://localhost:5179/";
        private const string DefaultApiKeyHeader = "X-Integration-Key";
        private const string ConfigFileName = "integracion.config.json";

        public static string BaseUrl { get; private set; } = DefaultBaseUrl;
        public static string ApiKeyHeader { get; private set; } = DefaultApiKeyHeader;
        public static string ApiKey { get; private set; } = string.Empty;
        public static string Canal { get; private set; } = "CAJA";
        public static int TimeoutSegundos { get; private set; } = 15;

        static IntegracionConfig()
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
                if (!File.Exists(path)) return;

                var json = JObject.Parse(File.ReadAllText(path));
                BaseUrl = (json["BaseUrl"]?.ToString() ?? DefaultBaseUrl).TrimEnd('/') + "/";
                ApiKeyHeader = json["ApiKeyHeader"]?.ToString() ?? DefaultApiKeyHeader;
                ApiKey = json["ApiKey"]?.ToString() ?? string.Empty;
                Canal = json["Canal"]?.ToString() ?? "CAJA";
                if (int.TryParse(json["TimeoutSegundos"]?.ToString(), out var t)) TimeoutSegundos = t;
            }
            catch
            {
                // Si falla la lectura, se usan los valores por defecto.
            }
        }
    }
}
