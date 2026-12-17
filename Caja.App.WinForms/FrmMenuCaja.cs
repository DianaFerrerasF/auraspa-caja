using Caja.Core.Interfaces;
using Caja.Integracion;
using Caja.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using Caja.Core.Entidades;

namespace Caja.App.WinForms
{
    public partial class FrmMenuCaja : Form
    {
        private readonly IAuthService _authService;
        private readonly ICajaService _cajaService;
        private readonly ILogService _logService;
        private string _nombreCajero;
        private readonly ISyncService _syncService;
        private readonly ICoreApiCliente _apiCliente; // Tu clase CoreApiClienteHttp
        private System.Windows.Forms.Timer _syncTimer;
        private System.Windows.Forms.Timer _timerConexion;
        private void InicializarSincronizador()
        {
            _syncTimer = new System.Windows.Forms.Timer();
            _syncTimer.Interval = 300000; // 300,000 ms = 5 Minutos (puedes bajarlo a 60000 para 1 min)
            _syncTimer.Tick += async (s, e) => await EjecutarSincronizacion();
            _syncTimer.Start();
        }
        private async Task EjecutarSincronizacion()
        {
            try
            {
                // Detenemos el timer para que no se solape si la subida tarda mucho
                _syncTimer.Stop();

                // 1. Sincronizamos las ventas pendientes primero (prioridad)
                // await _apiCliente.SincronizarVentasAsync(); 

                // 2. Sincronizamos los abonos de CxC
                await _apiCliente.SincronizarAbonosAsync();

                // Aquí podrías actualizar un pequeño icono de "Nube" en tu barra de estado
                // indicando que todo está al día.
            }
            catch
            {
                // Si falla (ej. internet caído), no hacemos nada. 
                // El abono sigue 'Pendiente' en SQLite.
            }
            finally
            {
                // Reiniciamos el reloj para el siguiente ciclo
                _syncTimer.Start();
            }
        }
        public FrmMenuCaja(IAuthService authService, ICajaService cajaService,
                   ILogService logService, ISyncService syncService,
                   ICoreApiCliente apiCliente) // <-- Agregar aquí
        {
            InitializeComponent();
            _authService = authService;
            _cajaService = cajaService;
            _logService = logService;
            _syncService = syncService;
            _apiCliente = apiCliente; // <-- Asignar aquí

            int idCajero = _authService.GetUsuarioActualId() ?? 0;
            _nombreCajero = (idCajero == 1) ? "Diana Ferreras" : "Usuario Desconocido";
        }
        private void InicializarMonitorConexion()
        {
            _timerConexion = new System.Windows.Forms.Timer();
            _timerConexion.Interval = 10000; // Revisar cada 10 segundos
            _timerConexion.Tick += async (s, e) => await ActualizarEstadoConexionAsync();
            _timerConexion.Start();
        }
        private async Task ActualizarEstadoConexionAsync()
        {
            // 1. Verificar pulso con el servidor central
            bool estaConectado = await _syncService.VerificarEstadoServidorAsync();
            bool hayPendientes = _cajaService.TieneVentasPendientes();

            if (estaConectado)
            {
                // Si hay internet, intentamos sincronizar
                if (hayPendientes)
                {
                    lblEstadoConexion.Text = "Conectado (Sincronizando...)";
                    lblEstadoConexion.ForeColor = Color.Orange;

                    await _syncService.SincronizarVentasPendientesAsync();

                    // Re-verificamos después de la carga
                    bool siguenPendientes = _cajaService.TieneVentasPendientes();
                    lblEstadoConexion.Text = siguenPendientes ? "Conectado (Pendientes)" : "Conectado (Sincronizado)";
                    lblEstadoConexion.ForeColor = siguenPendientes ? Color.Orange : Color.Green;
                }
                else
                {
                    lblEstadoConexion.Text = "Conectado";
                    lblEstadoConexion.ForeColor = Color.Green;
                }
            }
            else
            {
                // Si no hay internet, el estado depende de si hay datos guardados localmente
                lblEstadoConexion.Text = hayPendientes ? "Desconectado (Con Pendientes)" : "Desconectado";
                lblEstadoConexion.ForeColor = Color.Red;
            }
        }
        private void FrmMenuCaja_Load(object sender, EventArgs e)
        {
            CargarInformacionMenu();
            ActualizarIndicadorEstadoCaja();
            InicializarMonitorConexion();
            InicializarSincronizador(); // <-- ¡Activar el reloj de abonos!
        }
        private void CargarInformacionMenu()
        {
            // 1. Datos de Identidad (Panel Izquierdo)
            int idCajero = _authService.GetUsuarioActualId() ?? 0;
            lblUsuario.Text = (idCajero == 1) ? "Diana Ferreras" : "Cajero";

            // 2. Datos de Contexto (Cabecera Derecha)
            lblFechaActual.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblHoraActual.Text = DateTime.Now.ToString("HH:mm:ss");
            lblSucursal.Text = $"Sucursal: #{_authService.GetSucursalActualId() ?? 0}";
            ActualizarEstadoConexionAsync();
        }
        private void btnApertura_Click(object sender, EventArgs e)
        {
            // 1. Pedir el monto mediante un InputBox (usando Microsoft.VisualBasic)
            // El formato es: Interaction.InputBox(Mensaje, Título, ValorPorDefecto)
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Bienvenida al sistema, Diana.\n\nPor favor, ingrese el monto en efectivo con el que iniciará la caja hoy:",
                "Apertura de Caja - Nail Center",
                "0.00");

            // 2. Si el usuario le da a Cancelar o deja vacío, salimos
            if (string.IsNullOrEmpty(input)) return;

            // 3. Validar que la entrada sea un número decimal válido y no negativo
            if (decimal.TryParse(input, out decimal monto) && monto >= 0)
            {
                // Validación de monto "exagerado" (puedes ajustar el límite según el negocio)
                if (monto > 50000)
                {
                    MessageBox.Show("El monto ingresado parece inusualmente alto. Por seguridad, verifíquelo con administración.",
                                    "Alerta de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4. Obtener IDs desde el AuthService
                int usuarioId = _authService.GetUsuarioActualId() ?? 0;
                int sucursalId = _authService.GetSucursalActualId() ?? 0;

                // 5. Ejecutar la apertura en el servicio
                bool exito = _cajaService.IniciarCaja(usuarioId, sucursalId, monto, _nombreCajero);

                if (exito)
                {
                    MessageBox.Show($"¡Caja abierta exitosamente!\nSaldo inicial registrado: RD$ {monto:N2}",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Actualizar la interfaz del menú
                    ActualizarIndicadorEstadoCaja();
                    ActualizarEstadoConexionAsync();
                }
                else
                {
                    MessageBox.Show("No se pudo realizar la apertura. Verifique si ya existe una sesión abierta.",
                                    "Error de Apertura", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un monto numérico válido.",
                                "Dato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnVentas_Click(object sender, EventArgs e)
        {
            // Pasamos ambos servicios inyectados al constructor de FrmVentas
            AbrirFormularioHijo(new FrmVentas(_cajaService, _authService, _syncService, _apiCliente), "MÓDULO DE VENTAS");
        }
        // Método genérico para cargar formularios en el panel blanco (pnlPrincipal)
        private void AbrirFormularioHijo(Form formularioHijo, string titulo)
        {
            try
            {
                // 1. Registro en el Log de Auditoría
                // Guardamos qué módulo se abrió y quién lo hizo
                _logService.RegistrarEventoAuditoria("ACCESO_MODULO", _nombreCajero, $"Abrió el módulo: {titulo}");

                // 2. Lógica de visualización existente
                if (this.pnlPrincipal.Controls.Count > 0)
                    this.pnlPrincipal.Controls.Clear();

                formularioHijo.TopLevel = false;
                formularioHijo.FormBorderStyle = FormBorderStyle.None;
                formularioHijo.Dock = DockStyle.Fill;

                this.pnlPrincipal.Controls.Add(formularioHijo);
                this.pnlPrincipal.Tag = formularioHijo;
                formularioHijo.Show();

                lblModulo.Text = titulo;
            }
            catch (Exception ex)
            {
                // Registro de error en caso de que falle la apertura
                _logService.Escribir(LogNivel.ERROR, $"Error al abrir módulo {titulo}", _nombreCajero, ex);
                MessageBox.Show("No se pudo cargar el módulo seleccionado.", "Error de Sistema");
            }
        }
        private void FrmMenuCaja_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Garantiza que el proceso se cierre completamente (evita el error MSB3021)
            Application.Exit();
        }
        private void btnMovimiento_Click(object sender, EventArgs e)
        {
            // CAMBIO CLAVE: Ya no usamos .ShowDialog(), usamos el método genérico
            FrmMovimientos frm = new FrmMovimientos(_cajaService, _authService, _logService);

            // Llamamos a tu método que limpia el panel y mete el form dentro
            AbrirFormularioHijo(frm, "HISTORIAL DE MOVIMIENTOS");
        }
        private void btnCierre_Click(object sender, EventArgs e)
        {
            // 1. Obtenemos lo que el sistema dice que DEBE haber
            decimal montoEsperado = _cajaService.GetBalanceActual();

            // 2. Pedimos al cajero que ingrese lo que TIENE físicamente
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"CONTEO DE CAJA\n\nEl sistema reporta: {montoEsperado:N2}\n\nIngrese el monto total en efectivo encontrado en la gaveta:",
                "Cierre de Turno y Cuadre", "");

            if (string.IsNullOrEmpty(input)) return;

            if (decimal.TryParse(input, out decimal montoFisico))
            {
                decimal diferencia = montoFisico - montoEsperado;
                string mensajeCuadre = (diferencia == 0)
                    ? "¡Caja cuadrada perfectamente!"
                    : $"Diferencia detectada: {diferencia:N2} ({(diferencia > 0 ? "Sobrante" : "Faltante")})";

                var confirmar = MessageBox.Show($"{mensajeCuadre}\n\n¿Desea proceder con el cierre definitivo?",
                                                "Confirmar Cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmar == DialogResult.Yes)
                {
                    try
                    {
                        // 🔴 CORRECCIÓN 1: Usamos el nombre correcto del método del Service
                        decimal montoInicial = _cajaService.ObtenerMontoAperturaSesionActiva();
                        decimal esperado = montoEsperado;
                        decimal fisico = montoFisico;

                        // 3. Ejecutamos el cierre en la Base de Datos
                        bool exito = _cajaService.CerrarCaja(montoFisico, _nombreCajero);

                        if (exito)
                        {
                            _logService.RegistrarEventoAuditoria("CIERRE_CAJA", _nombreCajero, $"Cuadre: {mensajeCuadre}");

                            try
                            {
                                // 🔴 CORRECCIÓN 2: Código limpio. Una sola llamada para traer ventas y detalles.
                                var ventasDetalladas = _cajaService.ObtenerVentasConDetalles(DateTime.Now.Date);

                                // Llamamos a la impresión
                                ImprimirCorteCajaCarta(montoInicial, esperado, fisico, ventasDetalladas);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("La caja se cerró en la base de datos, pero el reporte falló:\n" + ex.Message, "Aviso de Impresión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                            MessageBox.Show("Caja cerrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ActualizarIndicadorEstadoCaja();
                            ActualizarEstadoConexionAsync();
                        }
                        else
                        {
                            // 🔴 CORRECCIÓN 3: Si la base de datos dice "no lo cerré", ahora te enterarás.
                            MessageBox.Show("El sistema no pudo cerrar la caja. Es posible que la sesión ya estuviera cerrada en la base de datos.", "Falla al Cerrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        // 🔴 CORRECCIÓN 4: Si el código explota antes de cerrar, este escudo te dirá por qué.
                        MessageBox.Show("Ocurrió un error inesperado en el sistema:\n" + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Monto inválido. Por favor ingrese solo números.", "Error");
            }
        }

        private void ImprimirCorteCajaCarta(decimal inicial, decimal esperado, decimal fisico, List<MovimientoCaja> ventas)
        {
            PrintDocument pd = new PrintDocument();
            // Configuramos Tamaño Carta (Letter)
            pd.DefaultPageSettings.PaperSize = pd.PrinterSettings.PaperSizes.Cast<PaperSize>().First(size => size.Kind == PaperKind.Letter);
            pd.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);

            pd.PrintPage += (s, e) =>
            {
                Graphics g = e.Graphics;
                Font fTitulo = new Font("Arial", 18, FontStyle.Bold);
                Font fSub = new Font("Arial", 12, FontStyle.Bold);
                Font fHeader = new Font("Arial", 10, FontStyle.Bold);
                Font fCuerpo = new Font("Arial", 10, FontStyle.Regular);
                Font fItalic = new Font("Arial", 9, FontStyle.Italic);

                float x = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                float ancho = e.MarginBounds.Width;

                // --- ENCABEZADO ---
                g.DrawString("NAILS CENTER - REPORTE DE CUADRE DIARIO", fTitulo, Brushes.Black, x, y); y += 35;
                g.DrawLine(Pens.Black, x, y, x + ancho, y); y += 10;
                g.DrawString($"Fecha de Reporte: {DateTime.Now:dd/MM/yyyy HH:mm} | Cajero: {_nombreCajero}", fCuerpo, Brushes.Black, x, y); y += 30;

                // --- RESUMEN ---
                g.DrawRectangle(Pens.Gray, x, y, ancho, 60);
                g.DrawString($"FONDO INICIAL: RD$ {inicial:N2}", fHeader, Brushes.Black, x + 10, y + 10);
                g.DrawString($"VENTAS BRUTAS: RD$ {(esperado - inicial):N2}", fHeader, Brushes.Black, x + 250, y + 10);
                g.DrawString($"TOTAL EN SISTEMA: RD$ {esperado:N2}", fSub, Brushes.Green, x + 10, y + 35);
                g.DrawString($"TOTAL FÍSICO: RD$ {fisico:N2}", fSub, (fisico < esperado ? Brushes.Red : Brushes.Black), x + 270, y + 35);
                y += 80;

                // --- TABLA DETALLADA ---
                g.DrawString("DESGLOSE DE TRANSACCIONES", fSub, Brushes.Black, x, y); y += 25;

                g.FillRectangle(Brushes.LightGray, x, y, ancho, 20);
                g.DrawString("HORA", fHeader, Brushes.Black, x + 5, y + 2);
                g.DrawString("FACTURA / CLIENTE", fHeader, Brushes.Black, x + 80, y + 2);
                g.DrawString("MONTO", fHeader, Brushes.Black, x + ancho - 80, y + 2);
                y += 25;

                foreach (var v in ventas)
                {
                    // Info de la Factura
                    g.DrawString(v.FechaRegistro.ToString("HH:mm"), fHeader, Brushes.Black, x + 5, y);
                    g.DrawString($"{v.NumeroFactura.Substring(0, 8).ToUpper()} - {v.Concepto}", fHeader, Brushes.Black, x + 80, y);
                    g.DrawString(v.Monto.ToString("N2"), fHeader, Brushes.Black, x + ancho - 80, y);
                    y += 18;

                    // Info de los Servicios (Aquí usamos el VentaDetalleLocal)
                    foreach (var item in v.Detalles)
                    {
                        g.DrawString($"   > {item.Cantidad}x {item.ServicioNombre}", fItalic, Brushes.DimGray, x + 90, y);
                        g.DrawString(item.PrecioCobrado.ToString("N2"), fItalic, Brushes.DimGray, x + ancho - 140, y);
                        y += 15;
                    }
                    y += 5;
                    g.DrawLine(Pens.LightGray, x + 80, y, x + ancho, y);
                    y += 10;

                    if (y > e.MarginBounds.Bottom - 50) { e.HasMorePages = true; return; }
                }

                // --- FIRMAS ---
                y = e.MarginBounds.Bottom - 100;
                g.DrawLine(Pens.Black, x, y, x + 200, y);
                g.DrawString("Firma Cajero", fCuerpo, Brushes.Black, x + 50, y + 5);

                g.DrawLine(Pens.Black, x + ancho - 200, y, x + ancho, y);
                g.DrawString("Firma Auditor/Admin", fCuerpo, Brushes.Black, x + ancho - 170, y + 5);
            };

            PrintDialog pdlg = new PrintDialog { Document = pd };
            if (pdlg.ShowDialog() == DialogResult.OK) pd.Print();
        }
        private void tmrReloj_Tick(object sender, EventArgs e)
        {
            lblHoraActual.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        private void ActualizarIndicadorEstadoCaja()
        {
            // 1. Obtenemos el estado y lo forzamos a mayúsculas para evitar errores sutiles.
            // El "??" evita que explote si por alguna razón llega nulo.
            string estado = _cajaService.ObtenerEstadoCajaTexto()?.ToUpper() ?? "";

            // 2. Comparamos con "ABIERTA" (en femenino, igual que en tu base de datos)
            if (estado == "ABIERTA")
            {
                lblEstadoCaja.Text = "ABIERTA";
                lblEstadoCaja.ForeColor = Color.Green;
                btnApertura.Enabled = false; // Bloqueamos apertura si ya está abierta

                // ¡MAGIA! Esto habilita tu botón de cierre
                btnCierre.Enabled = true;
            }
            else
            {
                lblEstadoCaja.Text = "CERRADA";
                lblEstadoCaja.ForeColor = Color.Red;
                btnApertura.Enabled = true;
                btnCierre.Enabled = false; // No se puede cerrar lo que no está abierto
            }
        }
        private void btnCotizacion_Click(object sender, EventArgs e)
        {
            // CAMBIO CLAVE: Ya no usamos .ShowDialog(), usamos el método genérico
            FrmCotizaciones frm = new FrmCotizaciones(_cajaService, _authService);

            // Llamamos a tu método que limpia el panel y mete el form dentro
            AbrirFormularioHijo(frm, "COTIZACIONES");
        }
        private void btnCxC_Click(object sender, EventArgs e)
        {
            // Pasamos el servicio de caja al formulario de CxC
            AbrirFormularioHijo(new FrmCxC(_cajaService), "CUENTAS POR COBRAR");
        }
        private void btnCerrarSesión_Click(object sender, EventArgs e)
        {
            // 1. Validar si la caja está abierta antes de permitir el cierre de sesión
            if (_cajaService.EstaAbierta())
            {
                MessageBox.Show("No puede cerrar sesión mientras la caja esté ABIERTA.\n\nPor favor, realice el Cierre de Caja y Cuadre antes de salir.",
                                "Acción Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Confirmación del usuario
            var confirmacion = MessageBox.Show("¿Está seguro de que desea cerrar su sesión de usuario?",
                                             "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    // 3. Registrar el evento en la auditoría antes de salir
                    _logService.RegistrarEventoAuditoria("LOGOUT", _nombreCajero, "El usuario cerró sesión voluntariamente.");

                    // 4. Ejecutar la lógica de salida en el servicio de autenticación
                    _authService.Logout();

                    // 5. Regresar al formulario de Login
                    // Instanciamos de nuevo el Login pasando las dependencias necesarias
                    FrmLoginCaja login = new FrmLoginCaja(_authService, _cajaService, _logService, _apiCliente, _syncService);
                    login.Show();

                    // Cerramos el menú actual sin terminar la aplicación completa
                    this.Dispose();
                }
                catch (Exception ex)
                {
                    _logService.Escribir(LogNivel.ERROR, "Error durante el cierre de sesión", _nombreCajero, ex);
                    MessageBox.Show("Ocurrió un error al intentar cerrar la sesión.");
                }
            }
        }
        private void lblEstadoCaja_Click(object sender, EventArgs e)
        {

        }
    }
}

