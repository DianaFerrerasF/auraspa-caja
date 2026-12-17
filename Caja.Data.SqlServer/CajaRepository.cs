using Caja.Core.DTOs;
using Caja.Core.Entidades; // Asegúrate de tener aquí tus entidades
using Caja.Core.ModelsCore;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using System.Data;

namespace Caja.Data
{
    public class CajaRepository
    {
        private readonly string _connectionString;
        private readonly string _webConnectionString;

        public CajaRepository(string connectionString, string? webConnectionString = null)
        {
            _connectionString = connectionString;
            _webConnectionString = string.IsNullOrWhiteSpace(webConnectionString)
                ? "Server=(localdb)\\mssqllocaldb;Database=SalonUnasCoreDb;Trusted_Connection=True;MultipleActiveResultSets=true"
                : webConnectionString;
        }

        // Método para registrar la Apertura de Caja (Inicio de día)
        public bool AbrirSesion(SesionCaja sesion)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Quitamos el Id del INSERT para que SQLite asigne un número automáticamente
                string sql = @"
        INSERT INTO SesionesCaja (UsuarioId, UsuarioApertura, SucursalId, FechaApertura, MontoInicial, Estado)
        VALUES (@UsuarioId, @UsuarioApertura, @SucursalId, @FechaApertura, @MontoInicial, @Estado)";

                var parametros = new
                {
                    UsuarioId = sesion.UsuarioId,
                    UsuarioApertura = "Cajero",
                    SucursalId = sesion.SucursalId,
                    FechaApertura = sesion.FechaApertura.ToString("yyyy-MM-dd HH:mm:ss"),
                    MontoInicial = sesion.MontoInicial,
                    Estado = sesion.Estado
                };

                int filasAfectadas = db.Execute(sql, parametros);
                return filasAfectadas > 0;
            }
        }

        // Método para obtener la sesión activa (Si existe)
        public dynamic ObtenerSesionActiva()
        {
            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                string sql = "SELECT * FROM SesionesCaja WHERE Estado = 'Abierta' LIMIT 1";
                return db.QueryFirstOrDefault(sql);
            }
        }
        public List<Cliente> GetClientes()
        {
            using (var db = new SqliteConnection(_connectionString))
                return db.Query<Cliente>("SELECT * FROM Clientes").ToList();
        }

        public void UpsertClientes(List<Cliente> clientes)
        {
            if (clientes == null || clientes.Count == 0) return;
            using (var db = new SqliteConnection(_connectionString))
            {
                db.Open();
                foreach (var c in clientes)
                {
                    db.Execute(@"INSERT OR REPLACE INTO Clientes (Id, Documento, Nombres, Apellidos)
                                 VALUES (@Id, @Documento, @Nombres, @Apellidos)", c);
                }
            }
        }

        public List<Servicio> GetServicios()
        {
            using (var db = new SqliteConnection(_connectionString))
                return db.Query<Servicio>("SELECT * FROM Servicios").ToList();
        }

        public List<Empleado> GetEmpleados()
        {
            using (var db = new SqliteConnection(_connectionString))
                return db.Query<Empleado>("SELECT * FROM Empleados").ToList();
        }

        public bool GuardarVentaLocal(VentaLocal venta, List<VentaDetalleLocal> detalles)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                db.Open();
                using (var transaccion = db.BeginTransaction())
                {
                    try
                    {
                        int sesionReal = db.QueryFirstOrDefault<int>("SELECT Id FROM SesionesCaja WHERE Estado = 'Abierta' ORDER BY Id DESC LIMIT 1", null, transaccion);
                        venta.SesionCajaId = Convert.ToString(sesionReal);
                        // 1. Insertar Cabecera (Asegúrate de incluir CondicionPago en el SQL)
                        string sqlCabecera = @"INSERT INTO MovimientosCaja 
                (Id, SesionCajaId, ClienteId, ClienteNombre, Fecha, TotalMonto, MetodoPago, CondicionPago, EstadoSincronizacion, UsuarioCajero) 
                VALUES (@Id, @SesionCajaId, @ClienteId, @ClienteNombre, @Fecha, @Total, @MetodoPago, @CondicionPago, @EstadoSincronizacion, @UsuarioCajero)";

                        db.Execute(sqlCabecera, venta, transaccion);

                        // 2. Insertar Detalles
                        string sqlDetalle = @"INSERT INTO DetalleVentaLocal (VentaId, ServicioId, EmpleadoId, PrecioCobrado, Cantidad) 
                                     VALUES (@VentaId, @ServicioId, @EmpleadoId, @PrecioCobrado, @Cantidad)";
                        db.Execute(sqlDetalle, detalles, transaccion);

                        // 3. Lógica de CxC activada por CondicionPago
                        if (venta.CondicionPago == "Crédito")
                        {
                            string sqlCxC = @"
                        INSERT INTO CuentasPorCobrar (VentaId, ClienteId, MontoTotal, SaldoPendiente, FechaVencimiento)
                        VALUES (@VentaId, @ClienteId, @MontoTotal, @MontoTotal, @FechaVencimiento)";

                            db.Execute(sqlCxC, new
                            {
                                VentaId = venta.Id,
                                ClienteId = venta.ClienteId,
                                MontoTotal = venta.Total,
                                FechaVencimiento = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd")
                            }, transaccion);
                        }

                        transaccion.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        
                        Console.WriteLine("Error en BD: " + ex.Message); 
                        return false;
                    }
                }
            }
        }

        public decimal CalcularBalanceActual(int sesionId)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Suma el monto inicial + ventas de esa sesión
                string sql = @"SELECT 
                        (SELECT MontoInicial FROM SesionesCaja WHERE Id = @id) + 
                        IFNULL(SUM(TotalMonto), 0) 
                       FROM MovimientosCaja WHERE SesionCajaId = @id";
                return db.ExecuteScalar<decimal>(sql, new { id = sesionId });
            }
        }
        public decimal ObtenerBalanceActual()
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                db.Open();

                // 1. Buscamos la sesión que está abierta actualmente
                string sqlSesion = "SELECT Id, MontoInicial FROM SesionesCaja WHERE Estado = 'Abierta' ORDER BY Id DESC LIMIT 1";
                var sesion = db.QueryFirstOrDefault(sqlSesion);

                // Si por alguna razón no hay sesión abierta, devolvemos 0
                if (sesion == null) return 0;

                // 2. Sumamos todas las ventas que se hicieron en EFECTIVO durante esta sesión
                string sqlVentas = @"
                    SELECT SUM(TotalMonto) 
                    FROM MovimientosCaja 
                    WHERE SesionCajaId = @SesionId 
                      AND CondicionPago = 'Contado' 
                      AND MetodoPago = 'Efectivo'";

                // Usamos ExecuteScalar con decimal? por si no hay ventas todavía (devuelve null)
                decimal ventasEfectivo = db.ExecuteScalar<decimal?>(sqlVentas, new { SesionId = sesion.Id }) ?? 0;

                // El total en caja es el fondo inicial + lo que se ha vendido en efectivo
                return Convert.ToDecimal(sesion.MontoInicial) + ventasEfectivo;
            }
        }
        public List<VentaLocal> ObtenerTodasLasVentas()
        {
            // Llamamos al filtro vacío para reutilizar la lógica de los JOINs
            return ObtenerVentasFiltradas(null, "", "", "Todos", "Todos", "Todos", "Todos");
        }
        public bool HayVentasPendientes()
        {
            using (var db = new SqliteConnection(_connectionString))
                return db.ExecuteScalar<int>("SELECT COUNT(*) FROM MovimientosCaja WHERE EstadoSincronizacion = 'Pendiente'") > 0;
        }

        public bool CerrarSesion(int id, decimal montoFisico)
        {
            using (var db = new SqliteConnection(_connectionString))
                return db.Execute("UPDATE SesionesCaja SET Estado = 'Cerrado', MontoFinal = @monto WHERE Id = @id", new { id, monto = montoFisico }) > 0;
        }
        public bool ActualizarEstadoFactura(string id, string estado)
        {
            using (var db = new SqliteConnection(_connectionString))
                return db.Execute("UPDATE MovimientosCaja SET EstadoPago = @estado WHERE Id = @id", new { id, estado }) > 0;
        }
        // En el proyecto Caja.Data.SqlServer
        public List<VentaLocal> ObtenerVentasFiltradas(DateTime? fecha, string factura, string cliente,
                                               string cajero, string condicion, string metodo, string estadoSinc)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Query Dinámico: El estado de pago viene de la lógica de CxC si es a crédito
                string sql = @"
            SELECT 
                m.Id, 
                m.SesionCajaId, 
                m.ClienteId, 
                m.ClienteNombre, 
                m.Fecha, 
                m.TotalMonto as Total, 
                m.MetodoPago, 
                m.CondicionPago, 
                m.EstadoSincronizacion,
                m.UsuarioCajero,
                CASE 
                    WHEN m.CondicionPago = 'Crédito' THEN IFNULL(cxc.Estado, 'Pendiente')
                    ELSE 'Pagado' 
                END AS EstadoPago
            FROM MovimientosCaja m
            LEFT JOIN CuentasPorCobrar cxc ON m.Id = cxc.VentaId
            WHERE (@fecha IS NULL OR date(m.Fecha) = date(@fecha))
              AND (@factura = '' OR m.Id LIKE '%' || @factura || '%')
              AND (@cliente = '' OR m.ClienteNombre LIKE '%' || @cliente || '%')
              AND (@cajero = 'Todos' OR m.UsuarioCajero = @cajero)
              AND (@condicion = 'Todos' OR m.CondicionPago = @condicion)
              AND (@metodo = 'Todos' OR m.MetodoPago = @metodo)
              AND (@estadoSinc = 'Todos' OR m.EstadoSincronizacion = @estadoSinc)
            ORDER BY m.Fecha DESC";

                return db.Query<VentaLocal>(sql, new
                {
                    fecha = fecha?.ToString("yyyy-MM-dd"),
                    factura,
                    cliente,
                    cajero,
                    condicion,
                    metodo,
                    estadoSinc
                }).ToList();
            }
        }
        public List<VentaLocal> ObtenerVentasParaSincronizar()
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Solo traemos las que nunca se han enviado
                return db.Query<VentaLocal>(
                    "SELECT * FROM MovimientosCaja WHERE EstadoSincronizacion = 'Pendiente'"
                ).ToList();
            }
        }

        public List<VentaDetalleLocal> ObtenerDetallesVenta(string ventaId)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                return db.Query<VentaDetalleLocal>(
                    @"SELECT
                        VentaId,
                        ServicioId,
                        EmpleadoId,
                        PrecioCobrado,
                        Cantidad
                      FROM DetalleVentaLocal
                      WHERE VentaId = @ventaId",
                    new { ventaId }).ToList();
            }
        }

        public void MarcarComoSincronizado(string guidLocal)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                db.Execute(
                    "UPDATE MovimientosCaja SET EstadoSincronizacion = 'Sincronizado' WHERE Id = @id",
                    new { id = guidLocal }
                );
            }
        }
        public List<FacturaDto> ObtenerDatosParaReporte(string ventaId)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Cambiamos v.NumeroFactura por v.Id, y unimos Nombres y Apellidos del cliente
                string sql = @"
        SELECT 
            v.Id AS NumeroFactura, 
            v.Fecha, 
            v.UsuarioCajero as Cajero,
            c.Nombres || ' ' || c.Apellidos as Cliente,
            s.Nombre as ServicioNombre,
            dv.PrecioCobrado as Precio,
            v.TotalMonto as TotalFactura
        FROM MovimientosCaja v
        INNER JOIN Clientes c ON v.ClienteId = c.Id
        INNER JOIN DetalleVentaLocal dv ON v.Id = dv.VentaId
        INNER JOIN Servicios s ON dv.ServicioId = s.Id
        WHERE v.Id = @id";

                return db.Query<FacturaDto>(sql, new { id = ventaId }).ToList();
            }
        }
        public bool GuardarCotizacionLocal(CotizacionDto cotizacion)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                db.Open();
                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        // 1. Insertar Cabecera de la Cotización
                        string sqlCabecera = @"INSERT INTO Cotizaciones (Id, ClienteId, ClienteNombre, Fecha, SubTotal, ITBIS, Total, ValidezDias) 
                                      VALUES (@Id, @ClienteId, @ClienteNombre, @Fecha, @Total * 0.82, @Total * 0.18, @Total, 15)";
                        db.Execute(sqlCabecera, new
                        {
                            cotizacion.Id,
                            cotizacion.ClienteId,
                            cotizacion.ClienteNombre,
                            Fecha = cotizacion.Fecha.ToString("yyyy-MM-dd HH:mm:ss"),
                            cotizacion.Total
                        }, trans);

                        // 2. Insertar los detalles
                        string sqlDetalle = @"INSERT INTO CotizacionDetalle (CotizacionId, ServicioId, Descripcion, PrecioUnitario, Cantidad, SubTotal) 
                                     VALUES (@CotizacionId, @ServicioId, @Descripcion, @PrecioUnitario, @Cantidad, @SubTotal)";

                        foreach (var det in cotizacion.Detalles)
                        {
                            db.Execute(sqlDetalle, new
                            {
                                CotizacionId = cotizacion.Id,
                                det.ServicioId,
                                det.Descripcion,
                                det.PrecioUnitario,
                                det.Cantidad,
                                det.SubTotal
                            }, trans);
                        }

                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        // Aquí podrías usar tu LogService si lo tienes inyectado en el repo
                        return false;
                    }
                }
            }
        }
        public List<CuentaPorCobrarDto> ObtenerCuentasPendientes()
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Unimos CuentasPorCobrar con Clientes para tener el nombre
                string sql = @"
            SELECT 
                cxc.Id, 
                cxc.VentaId, 
                cxc.ClienteId, 
                cl.Nombres || ' ' || cl.Apellidos AS ClienteNombre, 
                cxc.MontoTotal, 
                cxc.MontoPagado, 
                cxc.SaldoPendiente, 
                cxc.FechaVencimiento, 
                cxc.Estado
            FROM CuentasPorCobrar cxc
            INNER JOIN Clientes cl ON cxc.ClienteId = cl.Id
            WHERE cxc.SaldoPendiente > 0
            ORDER BY cxc.FechaVencimiento ASC";

                return db.Query<CuentaPorCobrarDto>(sql).ToList();
            }
        }
        public bool RegistrarAbonoLocal(int cxcId, decimal montoAbono)
        {
            using (var db = new Microsoft.Data.Sqlite.SqliteConnection(_connectionString))
            {
                db.Open();
                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        // 1. OBTENER EL SALDO ACTUAL (Para que C# sepa cuánto debe)
                        // Esto quita el error de "SaldoPendiente does not exist"
                        decimal saldoActual = db.QueryFirstOrDefault<decimal>(
                            "SELECT SaldoPendiente FROM CuentasPorCobrar WHERE Id = @id",
                            new { id = cxcId }, trans);

                        // 2. DETERMINAR EL TIPO DE PAGO
                        string tipo = (saldoActual - montoAbono) <= 0 ? "Completo" : "Parcial";

                        // 3. ACTUALIZAR LA TABLA PRINCIPAL
                        string sqlUpdate = @"
                    UPDATE CuentasPorCobrar 
                    SET MontoPagado = MontoPagado + @monto,
                        SaldoPendiente = SaldoPendiente - @monto,
                        Estado = @estado
                    WHERE Id = @id";

                        db.Execute(sqlUpdate, new
                        {
                            id = cxcId,
                            monto = montoAbono,
                            estado = (tipo == "Completo" ? "Pagado" : "Parcial")
                        }, trans);

                        // 4. INSERTAR EN EL HISTORIAL
                        string sqlHistorial = @"
                    INSERT INTO PagosCxC (CxCId, MontoAbonado, FechaPago, TipoPago)
                    VALUES (@cxcId, @monto, @fecha, @tipo)";

                        db.Execute(sqlHistorial, new
                        {
                            cxcId = cxcId,
                            monto = montoAbono,
                            fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                            tipo = tipo
                        }, trans);

                        trans.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }
        public List<PagoHistorialDto> ObtenerHistorialPagos(int? clienteId = null, string noFactura = null, DateTime? fecha = null)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // El query ahora incluye filtros para VentaId y FechaPago
                string sql = @"
            SELECT 
                p.Id, 
                cxc.VentaId, 
                cl.Nombres || ' ' || cl.Apellidos AS ClienteNombre, 
                p.MontoAbonado, 
                p.FechaPago, 
                p.TipoPago
            FROM PagosCxC p
            INNER JOIN CuentasPorCobrar cxc ON p.CxCId = cxc.Id
            INNER JOIN Clientes cl ON cxc.ClienteId = cl.Id
            WHERE (@clienteId IS NULL OR cxc.ClienteId = @clienteId)
              AND (@noFactura IS NULL OR cxc.VentaId LIKE '%' || @noFactura || '%')
              AND (@fecha IS NULL OR date(p.FechaPago) = date(@fecha))
            ORDER BY p.FechaPago DESC";

                return db.Query<PagoHistorialDto>(sql, new
                {
                    clienteId,
                    noFactura,
                    fecha = fecha?.ToString("yyyy-MM-dd")
                }).ToList();
            }
        }
        public List<AbonoSincronizacionDto> ObtenerAbonosPendientesSincronizar()
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // Traemos los abonos pendientes y el CoreVentaId de la tabla MovimientosCaja
                string sql = @"
            SELECT 
                p.Id AS LocalId,
                m.CoreVentaId,
                p.MontoAbonado,
                p.FechaPago,
                p.TipoPago
            FROM PagosCxC p
            INNER JOIN CuentasPorCobrar cxc ON p.CxCId = cxc.Id
            INNER JOIN MovimientosCaja m ON cxc.VentaId = m.Id
            WHERE p.EstadoSincronizacion = 'Pendiente'
              AND m.CoreVentaId IS NOT NULL"; // Solo sincronizamos si la venta ya existe en el Core

                return db.Query<AbonoSincronizacionDto>(sql).ToList();
            }
        }
        public bool ActualizarEstadoSincronizacionAbono(int localId, string estado)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                string sql = "UPDATE PagosCxC SET EstadoSincronizacion = @estado WHERE Id = @localId";
                return db.Execute(sql, new { localId, estado }) > 0;
            }
        }
        public List<MovimientoCaja> ObtenerHistorialCompleto(DateTime? fecha, string factura, string cliente, string empleado, string metodo, string condicion, string sinc)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                string sqlVentas = @"
        SELECT
            m.Id,
            m.Id AS NumeroFactura,
            CAST(m.SesionCajaId AS TEXT) AS SesionCajaId,
            m.Fecha AS FechaRegistro,
            m.UsuarioCajero,
            COALESCE(m.ClienteNombre, TRIM(IFNULL(cl.Nombres, '') || ' ' || IFNULL(cl.Apellidos, '')), 'Cliente local') AS ClienteNombre,
            CASE
                WHEN m.CondicionPago = 'Crédito' THEN IFNULL(cxc.Estado, 'Pendiente')
                ELSE 'Pagado'
            END AS EstadoPago,
            m.Fecha,
            m.MetodoPago,
            m.CondicionPago,
            cxc.FechaVencimiento,
            CAST(IFNULL(m.TotalMonto, 0) AS REAL) AS Monto,
            'VENTA' AS Tipo,
            'Cliente: ' || COALESCE(m.ClienteNombre, TRIM(IFNULL(cl.Nombres, '') || ' ' || IFNULL(cl.Apellidos, '')), 'Cliente local')
                || ' | Pedido caja: '
                || COALESCE((
                    SELECT GROUP_CONCAT(CAST(dv.Cantidad AS TEXT) || 'x ' || COALESCE(s.Nombre, 'Servicio #' || CAST(dv.ServicioId AS TEXT)), ', ')
                    FROM DetalleVentaLocal dv
                    LEFT JOIN Servicios s ON s.Id = dv.ServicioId
                    WHERE dv.VentaId = m.Id
                ), 'Sin detalle') AS Concepto,
            m.EstadoSincronizacion
        FROM MovimientosCaja m
        LEFT JOIN Clientes cl ON cl.Id = m.ClienteId
        LEFT JOIN CuentasPorCobrar cxc ON cxc.VentaId = m.Id
        WHERE (@fecha IS NULL OR date(m.Fecha) = date(@fecha))
          AND (@factura = '' OR m.Id LIKE '%' || @factura || '%')
          AND (@cliente = '' OR COALESCE(m.ClienteNombre, TRIM(IFNULL(cl.Nombres, '') || ' ' || IFNULL(cl.Apellidos, '')), '') LIKE '%' || @cliente || '%')
          AND (@empleado = 'Todos' OR m.UsuarioCajero = @empleado)
          AND (@metodo = 'Todos' OR m.MetodoPago = @metodo)
          AND (@condicion = 'Todos' OR m.CondicionPago = @condicion)
          AND (@sinc = 'Todos' OR m.EstadoSincronizacion = @sinc)";

                string sqlSesiones = @"
        SELECT
            CAST(Id AS TEXT) AS Id,
            'SES-' || CAST(Id AS TEXT) AS NumeroFactura,
            CAST(Id AS TEXT) AS SesionCajaId,
            FechaApertura AS FechaRegistro,
            UsuarioApertura AS UsuarioCajero,
            UsuarioApertura AS ClienteNombre,
            Estado AS EstadoPago,
            FechaApertura AS Fecha,
            'N/A' AS MetodoPago,
            'N/A' AS CondicionPago,
            NULL AS FechaVencimiento,
            CAST(IFNULL(MontoInicial, 0) AS REAL) AS Monto,
            'SESION' AS Tipo,
            'Apertura/Cierre de turno - Usuario: ' || IFNULL(UsuarioApertura, 'Caja') AS Concepto,
            'Sincronizado' AS EstadoSincronizacion
        FROM SesionesCaja
        WHERE (@fecha IS NULL OR date(FechaApertura) = date(@fecha))
          AND (@factura = '' OR ('SES-' || CAST(Id AS TEXT)) LIKE '%' || @factura || '%')
          AND (@cliente = '' OR IFNULL(UsuarioApertura, '') LIKE '%' || @cliente || '%')
          AND (@empleado = 'Todos' OR UsuarioApertura = @empleado)
          AND (@metodo = 'Todos')
          AND (@condicion = 'Todos')
          AND (@sinc = 'Todos' OR @sinc = 'Sincronizado')";

                var parameters = new
                {
                    fecha = fecha?.ToString("yyyy-MM-dd"),
                    factura = factura ?? string.Empty,
                    cliente = cliente ?? string.Empty,
                    empleado,
                    metodo,
                    condicion,
                    sinc
                };

                var movimientos = db.Query<MovimientoCaja>(sqlVentas, parameters).ToList();
                movimientos.AddRange(db.Query<MovimientoCaja>(sqlSesiones, parameters));
                movimientos.AddRange(ObtenerMovimientosWeb(fecha, factura, cliente, empleado, metodo, condicion, sinc));

                return movimientos
                    .OrderByDescending(item => item.FechaRegistro)
                    .ToList();
            }
        }

        public decimal ObtenerMontoAperturaSesionActiva()
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                string sql = "SELECT MontoInicial FROM SesionesCaja WHERE UPPER(Estado) = 'ABIERTA' ORDER BY Id DESC LIMIT 1";
                return db.QueryFirstOrDefault<decimal>(sql);
            }
        }

        public List<MovimientoCaja> ObtenerVentasConDetalles(DateTime fecha)
        {
            using (var db = new SqliteConnection(_connectionString))
            {
                // 1. Buscamos las ventas del día (Solo al contado)
                string sqlVentas = @"
SELECT
    Id,
    Id AS NumeroFactura,
    Fecha AS FechaRegistro,
    TotalMonto AS Monto,
    ClienteNombre AS Concepto,
    UsuarioCajero
FROM MovimientosCaja
WHERE date(Fecha) = date(@fecha) AND CondicionPago = 'Contado'";

                var ventas = db.Query<MovimientoCaja>(sqlVentas, new { fecha = fecha.ToString("yyyy-MM-dd") }).ToList();

                // 2. Para cada venta, buscamos qué se hizo exactamente
                foreach (var venta in ventas)
                {
                    string sqlDetalle = @"
    SELECT
        vd.VentaId,
        vd.Cantidad,
        s.Nombre as ServicioNombre,
        vd.PrecioCobrado
    FROM DetalleVentaLocal vd
    JOIN Servicios s ON vd.ServicioId = s.Id
    WHERE vd.VentaId = @id";

                    venta.Detalles = db.Query<Caja.Core.Entidades.VentaDetalleLocal>(sqlDetalle, new { id = venta.Id }).ToList();
                }
                return ventas;
            }
        }

        private List<MovimientoCaja> ObtenerMovimientosWeb(DateTime? fecha, string factura, string cliente, string empleado, string metodo, string condicion, string sinc)
        {
            try
            {
                using var db = new SqlConnection(_webConnectionString);
                string sql = @"
        SELECT
            CAST(o.Id AS nvarchar(50)) AS Id,
            CONCAT('WEB-', o.Id) AS NumeroFactura,
            'WEB' AS SesionCajaId,
            o.FechaEmision AS FechaRegistro,
            'Web' AS UsuarioCajero,
            COALESCE(NULLIF(LTRIM(RTRIM(CONCAT(ISNULL(cl.Nombres, ''), ' ', ISNULL(cl.Apellidos, '')))), ''), u.NombreUsuario, u.Email, 'Cliente web') AS ClienteNombre,
            o.Estado AS EstadoPago,
            o.FechaEmision AS Fecha,
            o.MetodoPago,
            'Contado' AS CondicionPago,
            CAST(NULL AS datetime2) AS FechaVencimiento,
            o.TotalPagado AS Monto,
            'WEB' AS Tipo,
            CONCAT(
                'Cliente: ',
                COALESCE(NULLIF(LTRIM(RTRIM(CONCAT(ISNULL(cl.Nombres, ''), ' ', ISNULL(cl.Apellidos, '')))), ''), u.NombreUsuario, u.Email, 'Cliente web'),
                ' | Pedido web: ',
                COALESCE(det.DetallePedido, 'Sin detalle')
            ) AS Concepto,
            'Sincronizado' AS EstadoSincronizacion
        FROM Ordenes o
        INNER JOIN Usuarios u ON u.Id = o.UsuarioId
        LEFT JOIN Clientes cl ON cl.Id = u.ClienteId
        OUTER APPLY (
            SELECT STRING_AGG(CONCAT(CAST(d.Cantidad AS nvarchar(20)), 'x ', d.NombreItem), ', ') AS DetallePedido
            FROM DetallesOrden d
            WHERE d.OrdenId = o.Id
        ) det
        WHERE (@fecha IS NULL OR CONVERT(date, o.FechaEmision) = @fecha)
          AND (@factura = '' OR CAST(o.Id AS nvarchar(50)) LIKE '%' + @factura + '%' OR CONCAT('WEB-', o.Id) LIKE '%' + @factura + '%')
          AND (@cliente = '' OR COALESCE(NULLIF(LTRIM(RTRIM(CONCAT(ISNULL(cl.Nombres, ''), ' ', ISNULL(cl.Apellidos, '')))), ''), u.NombreUsuario, u.Email, '') LIKE '%' + @cliente + '%')
          AND (@empleado = 'Todos' OR @empleado = 'Web')
          AND (@metodo = 'Todos' OR o.MetodoPago LIKE '%' + @metodo + '%')
          AND (@condicion = 'Todos' OR @condicion = 'Contado')
          AND (@sinc = 'Todos' OR @sinc = 'Sincronizado')";

                return db.Query<MovimientoCaja>(sql, new
                {
                    fecha = fecha?.Date,
                    factura = factura ?? string.Empty,
                    cliente = cliente ?? string.Empty,
                    empleado,
                    metodo,
                    condicion,
                    sinc
                }).ToList();
            }
            catch
            {
                return new List<MovimientoCaja>();
            }
        }
    }
}
