using Caja.Core.DTOs;
using Caja.Integracion;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja.Services
{
    public class OfflineService
    {
        private readonly string _connectionString = "Data Source=CajaLocal.db;Version=3;";
        public void GuardarPendiente(string tipo, object objeto)
        {
            var json = JsonConvert.SerializeObject(objeto);
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO TransaccionesPendientes (TipoObjeto, DatosJson) VALUES (@tipo, @json)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@json", json);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void MarcarComoSincronizado(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                // Requisito: Sincronizar y evitar duplicados
                string sql = "UPDATE TransaccionesPendientes SET Estado = 'SINCRONIZADO' WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void SincronizarPendientes(ICoreApiCliente apiCliente)
        {
            var pendientes = ObtenerPendientes(); // Lee de SQLite

            foreach (var item in pendientes)
            {
                bool exito = false;

                if (item.TipoObjeto == "Factura")
                {
                    var factura = JsonConvert.DeserializeObject<FacturaDto>(item.DatosJson);
                    exito = apiCliente.EnviarFactura(factura); // Intenta enviar al API RESTful
                }

                if (exito)
                {
                    // Requisito: Evitar duplicados. Si se envió bien, se marca como sincronizado o se borra.
                    MarcarComoSincronizado(item.Id);
                }
            }
        }
        public List<TransaccionLocal> ObtenerPendientes()
        {
            // Lógica para leer la tabla y retornar lista para sincronizar
            return new List<TransaccionLocal>();
        }
    }
    public class TransaccionLocal
    {
        public int Id { get; set; }
        public string TipoObjeto { get; set; }
        public string DatosJson { get; set; }
    }
}

 

