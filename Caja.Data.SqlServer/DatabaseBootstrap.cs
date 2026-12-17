using Caja.Core.Constantes;
using Dapper;
using Microsoft.Data.Sqlite;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

public static class DatabaseBootstrap
{
    // El archivo se guardará en la carpeta donde se ejecute el .exe
    private static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CajaLocal.db");
    public static string ConnectionString => $"Data Source={dbPath}";

    public static void Setup()
    {
        SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            // --- NUEVO: Crear la tabla SesionesCaja con todas sus columnas ---
            connection.Execute(@"
CREATE TABLE IF NOT EXISTS SesionesCaja (
    Id INTEGER PRIMARY KEY AUTOINCREMENT, 
    UsuarioId INTEGER,
    UsuarioApertura TEXT,
    SucursalId INTEGER,
    FechaApertura TEXT,
    FechaCierre TEXT NULL,
    MontoInicial REAL,
    MontoFinal REAL NULL,       
    MontoFinalSistema REAL NULL,
    Diferencia REAL NULL,
    Estado TEXT DEFAULT 'Abierta'
);");

            // 1. Tabla Clientes (Espejo del Core)
            connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Clientes (
                Id INTEGER PRIMARY KEY, 
                Documento TEXT,
                Nombres TEXT,
                Apellidos TEXT
            );");

            // --- NUEVO: Tabla Empleados (Manicuristas) ---
            connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Empleados (
                Id INTEGER PRIMARY KEY,
                SucursalId INTEGER,
                TipoDocumento INTEGER,
                Documento TEXT,
                Nombres TEXT,
                Apellidos TEXT,
                Especialidad TEXT,
                Telefono TEXT,
                FechaRegistro TEXT
            );");

            connection.Execute(@"
            CREATE TABLE IF NOT EXISTS CuentasPorCobrar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                VentaId TEXT,
                ClienteId INTEGER,
                MontoTotal REAL,
                MontoPagado REAL DEFAULT 0,
                SaldoPendiente REAL,
                FechaVencimiento TEXT,
                Estado TEXT DEFAULT 'Pendiente',
                FOREIGN KEY(VentaId) REFERENCES MovimientosCaja(Id)
            );");

            connection.Execute(@"
CREATE TABLE IF NOT EXISTS PagosCxC (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CxCId INTEGER,
    MontoAbonado REAL,
    FechaPago TEXT,
    TipoPago TEXT, -- 'Parcial' o 'Completo'
    FOREIGN KEY(CxCId) REFERENCES CuentasPorCobrar(Id)
);");
            try
            {
                connection.Execute(@"
ALTER TABLE PagosCxC ADD COLUMN EstadoSincronizacion TEXT DEFAULT 'Pendiente';
");
            }
            catch (Exception)
            {
                
            }

            // 2. Tabla Servicios (Espejo del Core)
            connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Servicios (
                Id INTEGER PRIMARY KEY,
                Nombre TEXT,
                PrecioBase DECIMAL(18,2)
            );");

            // 3. Ajuste a MovimientosCaja para incluir los FK del Core
            connection.Execute(@"
            CREATE TABLE IF NOT EXISTS MovimientosCaja (
                 Id TEXT PRIMARY KEY,
                 CoreVentaId INTEGER NULL,
                 ClienteId INTEGER, 
                 SesionCajaId TEXT,
                 Fecha TEXT,
                 TotalMonto DECIMAL(18,2),
                 ITBIS DECIMAL(18,2),
                 EstadoSincronizacion TEXT DEFAULT 'Pendiente',
                 FOREIGN KEY(ClienteId) REFERENCES Clientes(Id)
);");
            // 2. Actualizar la tabla MovimientosCaja con las columnas faltantes
            try { connection.Execute("ALTER TABLE MovimientosCaja ADD COLUMN CondicionPago TEXT DEFAULT 'Contado';"); } catch { }
            try { connection.Execute("ALTER TABLE MovimientosCaja ADD COLUMN MetodoPago TEXT DEFAULT 'Efectivo';"); } catch { }
            try { connection.Execute("ALTER TABLE MovimientosCaja ADD COLUMN ClienteNombre TEXT;"); } catch { }
            try { connection.Execute("ALTER TABLE MovimientosCaja ADD COLUMN UsuarioCajero TEXT;"); } catch { }
            try { connection.Execute("ALTER TABLE MovimientosCaja ADD COLUMN EstadoPago TEXT;"); } catch { }

            connection.Execute(@"
            CREATE TABLE IF NOT EXISTS DetalleVentaLocal (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                VentaId TEXT,
                ServicioId INTEGER,
                EmpleadoId INTEGER,
                PrecioCobrado REAL,
                Cantidad INTEGER,
                FOREIGN KEY(VentaId) REFERENCES MovimientosCaja(Id)
            );");

            // Tabla para la cabecera de la cotización
            string tablaCotizaciones = @"
    CREATE TABLE IF NOT EXISTS Cotizaciones (
        Id TEXT PRIMARY KEY,
        ClienteId INTEGER,
        ClienteNombre TEXT,
        Fecha TEXT,
        SubTotal REAL,
        ITBIS REAL,
        Total REAL,
        ValidezDias INTEGER DEFAULT 15
    );";

            // Tabla para los servicios detallados en la cotización
            string tablaCotizacionDetalle = @"
    CREATE TABLE IF NOT EXISTS CotizacionDetalle (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        CotizacionId TEXT,
        ServicioId INTEGER,
        Descripcion TEXT,
        PrecioUnitario REAL,
        Cantidad INTEGER,
        SubTotal REAL,
        FOREIGN KEY(CotizacionId) REFERENCES Cotizaciones(Id)
    );";


            // Ejecutar las creaciones
            connection.Execute(tablaCotizaciones);
            connection.Execute(tablaCotizacionDetalle);

            // =========================================================
            // DATOS DE PRUEBA (SEEDING) PARA DESARROLLO LOCAL
            // Usamos INSERT OR IGNORE para que si el ID ya existe, no dé error.
            // =========================================================

            connection.Execute(@"
                -- 1. Insertar un Cliente de Prueba
                INSERT OR IGNORE INTO Clientes (Id, Documento, Nombres, Apellidos) 
                VALUES (1, '001-0000000-1', 'Cliente', 'Frecuente');

                -- 2. Insertar un Servicio de Prueba
                INSERT OR IGNORE INTO Servicios (Id, Nombre, PrecioBase) 
                VALUES (1, 'Uñas Acrílicas Set Completo', 1500.00);
                
                INSERT OR IGNORE INTO Servicios (Id, Nombre, PrecioBase) 
                VALUES (2, 'Pedicura Spa', 800.00);

                -- 3. Insertar Empleados (Manicuristas)
                INSERT OR IGNORE INTO Empleados (Id, SucursalId, TipoDocumento, Documento, Nombres, Apellidos, Especialidad, Telefono, FechaRegistro) 
                VALUES (1, 1, 1, '402-1111111-1', 'Laura', 'de la Cruz', 'Manicurista', '809-111-1111', datetime('now'));

                INSERT OR IGNORE INTO Empleados (Id, SucursalId, TipoDocumento, Documento, Nombres, Apellidos, Especialidad, Telefono, FechaRegistro) 
                VALUES (2, 1, 1, '402-2222222-2', 'Anthony', 'Reyes', 'Especialista en Acrílico', '809-222-2222', datetime('now'));
            ");
        }
    }
}
