using Dapper;
using Microsoft.Data.Sqlite;
using Caja.Core.Entidades;
using System.Data;
using Caja.Core.Entidades;

namespace Caja.Data
{
    public class VentaRepository
    {
        private readonly string _connectionString;

        public VentaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool GuardarVentaLocal(VentaLocal venta, List<VentaDetalleLocal> detalles)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                db.Open();
                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        // Ahora incluimos ClienteId e ITBIS (calculado al 18% o según el Core)
                        string sqlVenta = @"
                    INSERT INTO MovimientosCaja (Id, ClienteId, SesionCajaId, Fecha, TotalMonto, ITBIS, EstadoSincronizacion)
                    VALUES (@Id, @ClienteId, @SesionCajaId, @Fecha, @TotalMonto, @ITBIS, @EstadoSincronizacion)";

                        db.Execute(sqlVenta, venta, trans);

                        // El detalle ahora debe diferenciar entre ServicioId y ProductoId
                        string sqlDetalle = @"
                    INSERT INTO DetalleVentaLocal (VentaId, ServicioId, ProductoId, PrecioCobrado, EmpleadoId)
                    VALUES (@VentaId, @ServicioId, @ProductoId, @PrecioCobrado, @EmpleadoId)";

                        db.Execute(sqlDetalle, detalles, trans);

                        trans.Commit();
                        return true;
                    }
                    catch { trans.Rollback(); return false; }
                }
            }
        }
    }
}
