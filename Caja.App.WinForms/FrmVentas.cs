using Caja.Core.Entidades;
using Caja.Services;
using Caja.Core.Interfaces;
using Caja.Integracion;
using Microsoft.Reporting.WinForms;
using System.Drawing;
using System.Drawing.Printing;
using Caja.Core.ModelsCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caja.App.WinForms
{
    public partial class FrmVentas : Form
    {
      
        private readonly ICajaService _cajaService;
        private readonly IAuthService _authService;
        private readonly ISyncService _syncService;
        private readonly ICoreApiCliente _apiCliente;

        public FrmVentas(ICajaService cajaService, IAuthService authService, ISyncService syncService, ICoreApiCliente apiCliente)
        {
            InitializeComponent();
            _cajaService = cajaService;
            _authService = authService;
            _syncService = syncService;
            _apiCliente  = apiCliente;
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            btnFacturar.Enabled = false;
            btnEditarEfectivoRecibido.Enabled = false;

            ConfigurarMetodosPago();
            CargarDatosSesion();
            CargarCatalogos();

            lblSubtotal.Text = "0.00";
            lblITBIS.Text = "0.00";
            lblTotal.Text = "0.00";

            ActualizarLabelFondo();

            // Botón para consultar y cobrar órdenes pendientes de la web
            var btnOrdenesWeb = new Button
            {
                Name      = "btnOrdenesWeb",
                Text      = "Órdenes Web",
                Location  = new System.Drawing.Point(240, 64),
                Size      = new System.Drawing.Size(82, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 120, 215),
                ForeColor = System.Drawing.Color.White,
                Font      = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btnOrdenesWeb.FlatAppearance.BorderSize = 0;
            btnOrdenesWeb.Click += BtnOrdenesWeb_Click;
            gbSesion.Controls.Add(btnOrdenesWeb);

            // Sincronizar clientes del Core en background y recargar combobox al terminar
            _ = Task.Run(async () =>
            {
                try { await _syncService.SincronizarClientesAsync(); }
                catch { }
                BeginInvoke((Action)(() =>
                {
                    var clientes = _cajaService.ObtenerClientesLocales();
                    cmbCliente.DataSource = null;
                    cmbCliente.DataSource = clientes;
                    cmbCliente.DisplayMember = "Nombres";
                    cmbCliente.ValueMember = "Id";
                }));
            });
        }
        private void ConfigurarMetodosPago()
        {
            // Llenar Método de Pago
            cmbMetodoPago.Items.Clear();
            cmbMetodoPago.Items.Add("Efectivo");
            cmbMetodoPago.Items.Add("Tarjeta");
            cmbMetodoPago.Items.Add("Transferencia");
            cmbMetodoPago.SelectedIndex = 0;

            // Llenar Condición de Pago
            cmbCondicionPago.Items.Clear();
            cmbCondicionPago.Items.Add("Contado");
            cmbCondicionPago.Items.Add("Crédito");
            cmbCondicionPago.SelectedIndex = 0;
        }
        private void ActualizarLabelFondo()
        {
            decimal fondo = _cajaService.GetBalanceActual();
            // Usamos el formato N2 para que se vea profesional (RD$ 1,500.00)
            lblFondoCaja.Text = $"RD$ {fondo:N2}";
        }
        private void CargarDatosSesion()
        {
            int idCajero = _authService.GetUsuarioActualId() ?? 0;
            txtCajero.Text = (idCajero == 1) ? "Diana Ferreras" : "Usuario Desconocido";
            txtCajero.ReadOnly = true;

            // PUNTO 3: Llenado automático de Sucursal
            int idSucursal = _authService.GetSucursalActualId() ?? 0;
            txtSucursal.Text = $"Sucursal #{idSucursal}"; // Asegúrate de que el control se llame txtSucursal
            txtSucursal.ReadOnly = true;

            // PUNTO 4: Llenar ComboBox de Categoría (Ejemplo estático para Nail Center)
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Manicura");
            cmbCategoria.Items.Add("Pedicura");
            cmbCategoria.Items.Add("Uñas Acrílicas");
            cmbCategoria.Items.Add("Tratamientos");
            cmbCategoria.SelectedIndex = 0; // Selecciona el primero por defecto


        }
        private void btnAnadir_Click(object sender, EventArgs e)
        {
            if (cmbServicio.SelectedItem == null || cmbManicurista.SelectedItem == null) return;

            var seleccionado = (Caja.Core.ModelsCore.Servicio)cmbServicio.SelectedItem;
            int cantidad = (int)numCantidad.Value;
            decimal precio = seleccionado.PrecioBase;

            // Capturamos el ID de la manicurista
            int idManicurista = (int)cmbManicurista.SelectedValue;

            decimal subtotalBruto = precio * cantidad;
            decimal itbis = subtotalBruto * 0.18m;
            decimal subtotalNeto = subtotalBruto + itbis;

            int n = dgvCarrito.Rows.Add();
            dgvCarrito.Rows[n].Cells["Id"].Value = seleccionado.Id;
            dgvCarrito.Rows[n].Cells["Descripcion"].Value = seleccionado.Nombre;
            dgvCarrito.Rows[n].Cells["Cantidad"].Value = cantidad;
            dgvCarrito.Rows[n].Cells["PrecioUnitario"].Value = precio.ToString("N2");
            dgvCarrito.Rows[n].Cells["ITBIS"].Value = itbis.ToString("N2");
            dgvCarrito.Rows[n].Cells["SubTotal"].Value = subtotalNeto.ToString("N2");

            // AGREGAMOS ESTA LÍNEA PARA QUE EL GUARDADO NO FALLE:
            dgvCarrito.Rows[n].Cells["EmpleadoId"].Value = idManicurista;

            ActualizarTotalesFinales();
        }
        private void ActualizarTotalesFinales()
        {
            decimal acumuladoSubtotal = 0;
            decimal acumuladoITBIS = 0;
            decimal acumuladoTotal = 0;

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                // Usamos el nombre sin espacios "PrecioUnitario"
                if (row.Cells["SubTotal"].Value != null)
                {
                    decimal precioUnit = decimal.Parse(row.Cells["PrecioUnitario"].Value.ToString());
                    int cant = int.Parse(row.Cells["Cantidad"].Value.ToString());

                    acumuladoSubtotal += precioUnit * cant;
                    acumuladoITBIS += decimal.Parse(row.Cells["ITBIS"].Value.ToString());
                    acumuladoTotal += decimal.Parse(row.Cells["SubTotal"].Value.ToString());
                }
            }

            lblSubtotal.Text = acumuladoSubtotal.ToString("N2");
            lblITBIS.Text = acumuladoITBIS.ToString("N2");
            lblTotal.Text = acumuladoTotal.ToString("N2");
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificamos que haya una fila seleccionada
            if (dgvCarrito.SelectedRows.Count > 0)
            {
                // Eliminamos la fila seleccionada
                dgvCarrito.Rows.RemoveAt(dgvCarrito.SelectedRows[0].Index);

                // REGLA DE ORO: Siempre recalculamos totales tras un cambio
                ActualizarTotalesFinales();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila en la tabla para eliminar.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.Rows.Count > 0)
            {
                var confirmacion = MessageBox.Show("¿Está seguro de que desea vaciar el carrito?",
                                                 "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    dgvCarrito.Rows.Clear();

                    numCantidad.Value = 1; // Reseteamos la cantidad a 1
                    ActualizarTotalesFinales();
                }
            }
        }
        private void btnFacturar_Click(object sender, EventArgs e)
        {
            // Validación Inicial de Carrito
            if (dgvCarrito.Rows.Count == 0) return;

            decimal total = decimal.Parse(lblTotal.Text);
            string metodo = cmbMetodoPago.Text;
            string condicion = cmbCondicionPago.Text;

            // Sugerencia 1: Bloqueo de Finalización si falta efectivo
            if (metodo == "Efectivo" && condicion == "Contado")
            {
                decimal recibido = decimal.Parse(lblEfectivoRecibido.Text);
                if (recibido < total)
                {
                    MessageBox.Show("No se puede finalizar: El efectivo recibido es insuficiente.",
                                    "Validación de Pago", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CapturarEfectivo(); // Obligamos a pedirlo de nuevo
                    return;
                }
            }

            // Si pasó la validación, procedemos
            var confirm = MessageBox.Show($"¿Confirmar venta de {total:N2}?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                ProcesarVentaEnCaja();
            }
        }
        private void ProcesarVentaEnCaja()
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.");
                return;
            }

            string idVentaGenerado = Guid.NewGuid().ToString();
            decimal totalVenta = decimal.Parse(lblTotal.Text);
            int clienteId = (int)cmbCliente.SelectedValue;

            // 2. Crear el objeto de Venta Local (AQUÍ ESTABA EL ERROR)
            var nuevaVenta = new VentaLocal
            {
                Id = idVentaGenerado,
                SesionCajaId = _cajaService.GetSesionActualId(),
                ClienteId = clienteId,
                ClienteNombre = cmbCliente.Text,
                Fecha = DateTime.Now,
                Total = totalVenta,
                MetodoPago = cmbMetodoPago.Text,
                CondicionPago = cmbCondicionPago.Text,
                UsuarioCajero = txtCajero.Text,
                EstadoSincronizacion = "Pendiente"
            };

            // 3. Convertir el DataGridView a una lista de Detalles
            List<VentaDetalleLocal> detalles = new List<VentaDetalleLocal>();
            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                if (row.IsNewRow) continue;

                detalles.Add(new VentaDetalleLocal
                {
                    VentaId = idVentaGenerado,
                    ServicioId = (int)row.Cells["Id"].Value,
                    EmpleadoId = (int)row.Cells["EmpleadoId"].Value,
                    PrecioCobrado = decimal.Parse(row.Cells["PrecioUnitario"].Value.ToString()),
                    Cantidad = int.Parse(row.Cells["Cantidad"].Value.ToString())
                });
            }

            // 4. Persistencia en SQLite
            bool exito = _cajaService.RegistrarVentaCompleta(nuevaVenta, detalles);

            if (exito)
            {
                MessageBox.Show("Venta registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    GenerarFacturaTicket(nuevaVenta.Id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("La venta se guardó bien, pero hubo un problema imprimiendo la factura: " + ex.Message, "Aviso de Reporte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // 1. ACTUALIZAR INTERFAZ
                dgvCarrito.Rows.Clear();
                lblSubtotal.Text = "0.00";
                lblITBIS.Text = "0.00";
                lblTotal.Text = "0.00";
                lblEfectivoRecibido.Text = "0.00";
                lblDevuelta.Text = "0.00";

                // 2. ACTUALIZAR FONDO DE CAJA (Arreglamos el string para que se vea igual que en Load)
                lblFondoCaja.Text = $"Disponible en Caja: RD$ {_cajaService.GetBalanceActual():N2}";

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _syncService.SincronizarVentasPendientesAsync();
                    }
                    catch
                    {
                        // La venta ya esta guardada localmente; el monitor de caja reintentara luego.
                    }
                });
            }
            else
            {
                MessageBox.Show("Hubo un error al guardar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GenerarFacturaTicket(string idVenta)
        {
            // 1. Ya no consultamos la BD. Usaremos dgvCarrito directamente.
            if (dgvCarrito.Rows.Count == 0 || (dgvCarrito.Rows.Count == 1 && dgvCarrito.Rows[0].IsNewRow))
            {
                MessageBox.Show("No hay artículos en el carrito para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Crear el Documento de Impresión
            PrintDocument printDoc = new PrintDocument();

            // Configurar tamaño del papel (Ticket de 80mm)
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("TicketPOS", 315, 800);
            printDoc.DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);

            // 3. Dibujar el contenido del Ticket
            printDoc.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                Font fontTitulo = new Font("Courier New", 14, FontStyle.Bold);
                Font fontSubtitulo = new Font("Courier New", 10, FontStyle.Bold);
                Font fontNormal = new Font("Courier New", 9, FontStyle.Regular);
                Font fontNegrita = new Font("Courier New", 9, FontStyle.Bold);
                Brush brush = Brushes.Black;

                int y = 20;
                int x = 10;
                int ancho = 290;

                StringFormat centerFormat = new StringFormat() { Alignment = StringAlignment.Center };

                // --- ENCABEZADO ---
                g.DrawString("NAILS CENTER", fontTitulo, brush, new RectangleF(x, y, ancho, 20), centerFormat); y += 25;
                g.DrawString("RNC: 130-XXXXXX-X", fontNormal, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 15;
                g.DrawString("Tel: 809-555-0000", fontNormal, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 25;

                // --- DATOS DE LA FACTURA ---
                string numFactura = idVenta.Length >= 8 ? idVenta.Substring(0, 8).ToUpper() : idVenta;
                g.DrawString($"Factura : {numFactura}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Fecha   : {DateTime.Now:dd/MM/yyyy hh:mm tt}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Cajero  : {txtCajero.Text}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Cliente : {cmbCliente.Text}", fontNormal, brush, x, y); y += 25;

                // --- CABECERA DE SERVICIOS ---
                g.DrawString("---------------------------------", fontNormal, brush, x, y); y += 15;
                g.DrawString("CANT DESCRIPCION            TOTAL", fontNegrita, brush, x, y); y += 15;
                g.DrawString("---------------------------------", fontNormal, brush, x, y); y += 15;

                // --- LEER DETALLE DEL CARRITO VISUAL (MAGIA PURA) ---
                foreach (DataGridViewRow row in dgvCarrito.Rows)
                {
                    if (row.IsNewRow) continue; // Ignorar la fila en blanco del final

                    // Leemos los datos de las columnas
                    string cant = row.Cells["Cantidad"].Value?.ToString() ?? "1";
                    string desc = row.Cells["Descripcion"].Value?.ToString() ?? "Servicio";
                    string precioStr = row.Cells["SubTotal"].Value?.ToString() ?? "0.00"; // Puedes usar PrecioUnitario si prefieres

                    // Formateamos para que queden alineados como columnas
                    cant = cant.PadRight(4); // 4 espacios para la cantidad
                    desc = desc.Length > 16 ? desc.Substring(0, 16) : desc.PadRight(16); // 16 para la descripción
                    precioStr = precioStr.PadLeft(11); // 11 para el precio empujado a la derecha

                    g.DrawString($"{cant} {desc} {precioStr}", fontNormal, brush, x, y); y += 15;
                }

                g.DrawString("---------------------------------", fontNormal, brush, x, y); y += 15;

                // --- TOTALES ---
                string strSubtotal = string.IsNullOrWhiteSpace(lblSubtotal.Text) ? "0.00" : lblSubtotal.Text;
                string strITBIS = string.IsNullOrWhiteSpace(lblITBIS.Text) ? "0.00" : lblITBIS.Text;
                string strTotal = string.IsNullOrWhiteSpace(lblTotal.Text) ? "0.00" : lblTotal.Text;
                string strEfectivo = string.IsNullOrWhiteSpace(lblEfectivoRecibido.Text) ? "0.00" : lblEfectivoRecibido.Text;
                string strDevuelta = string.IsNullOrWhiteSpace(lblDevuelta.Text) ? "0.00" : lblDevuelta.Text;

                g.DrawString($"SUBTOTAL:".PadRight(20) + strSubtotal.PadLeft(13), fontNormal, brush, x, y); y += 15;
                g.DrawString($"ITBIS (18%):".PadRight(20) + strITBIS.PadLeft(13), fontNormal, brush, x, y); y += 15;
                g.DrawString($"TOTAL A PAGAR:".PadRight(20) + strTotal.PadLeft(13), fontNegrita, brush, x, y); y += 25;

                g.DrawString($"EFECTIVO:".PadRight(20) + strEfectivo.PadLeft(13), fontNormal, brush, x, y); y += 15;
                g.DrawString($"CAMBIO:".PadRight(20) + strDevuelta.PadLeft(13), fontNormal, brush, x, y); y += 25;

                // --- PIE DE PÁGINA ---
                g.DrawString("¡Gracias por su preferencia!", fontSubtitulo, brush, new RectangleF(x, y, ancho, 20), centerFormat);
            };

            // 4. Mostrar el Visor en Pantalla
            try
            {
                preview.Document = printDoc;
                preview.Width = 400;
                preview.Height = 600;
                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error visualizando impresión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CapturarEfectivo()
        {
            decimal totalAPagar = decimal.Parse(lblTotal.Text);
            decimal fondoEnCaja = _cajaService.GetBalanceActual();

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Total: {totalAPagar:N2}\nDisponible en Caja: {fondoEnCaja:N2}\n\nIngrese monto recibido:",
                "Validación de Efectivo", "");

            if (decimal.TryParse(input, out decimal recibido))
            {
                decimal devuelta = recibido - totalAPagar;

                if (recibido < totalAPagar)
                {
                    MessageBox.Show("Monto insuficiente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnFacturar.Enabled = false; // Mantenemos bloqueado
                }
                else if (devuelta > fondoEnCaja)
                {
                    MessageBox.Show("No hay menudo suficiente en caja para esta devuelta.", "Fondo Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    btnFacturar.Enabled = false;
                }
                else
                {
                    // ¡TODO CORRECTO! Habilitamos el botón de finalizar
                    lblEfectivoRecibido.Text = recibido.ToString("N2");
                    lblDevuelta.Text = devuelta.ToString("N2");
                    btnFacturar.Enabled = true;
                }
            }
        }
        private void ValidarEstadoBotones()
        {
            bool esEfectivoContado = cmbMetodoPago.Text == "Efectivo" && cmbCondicionPago.Text == "Contado";

            // Si es Efectivo/Contado, el botón Editar se habilita para que ingresen el monto
            btnEditarEfectivoRecibido.Enabled = esEfectivoContado;

            if (esEfectivoContado)
            {
                // Bloqueamos finalizar hasta que el cajero use el botón "Editar" y valide el monto
                btnFacturar.Enabled = false;
                lblEfectivoRecibido.Text = "0.00";
                lblDevuelta.Text = "0.00";
            }
            else
            {
                // Si es Tarjeta o Crédito, no hay devuelta, así que habilitamos directamente
                // (Siempre que haya algo en el carrito)
                btnFacturar.Enabled = dgvCarrito.Rows.Count > 0;
            }
        }
        private void cmbCondicionPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidarEstadoBotones();
        }
        private void btnEditarEfectivoRecibido_Click(object sender, EventArgs e)
        {
            CapturarEfectivo();
        }
        private void cmbMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidarEstadoBotones();
        }
        private void label15_Click(object sender, EventArgs e)
        {

        }
        private void gbSesion_Enter(object sender, EventArgs e)
        {

        }
        private void CargarCatalogos()
        {
            try
            {
                // 1. Cargar Clientes
                var clientes = _cajaService.ObtenerClientesLocales();
                cmbCliente.DataSource = clientes;
                cmbCliente.DisplayMember = "Nombres"; // Lo que ve el usuario
                cmbCliente.ValueMember = "Id";       // El ID que necesita el Core

                // 2. Cargar Servicios
                var servicios = _cajaService.ObtenerServiciosLocales();
                cmbServicio.DataSource = servicios;
                cmbServicio.DisplayMember = "Nombre";
                cmbServicio.ValueMember = "Id";

                // 3. Cargar Empleados (Manicuristas)
                var empleados = _cajaService.ObtenerEmpleadosLocales();
                cmbManicurista.DataSource = empleados;
                cmbManicurista.DisplayMember = "Nombres";
                cmbManicurista.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar catálogos: " + ex.Message);
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void BtnOrdenesWeb_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue is not int clienteId)
            {
                MessageBox.Show("Seleccione un cliente primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Caja.Core.DTOs.OrdenWebDto> ordenes;
            try
            {
                ordenes = await _apiCliente.ObtenerOrdenesPendientesWebAsync(clienteId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error consultando órdenes web:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ordenes.Count == 0)
            {
                MessageBox.Show("Este cliente no tiene órdenes web pendientes de pago.",
                    "Sin Pendientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Órdenes pendientes — Cliente: {cmbCliente.Text}");
            sb.AppendLine(new string('─', 44));
            foreach (var o in ordenes)
                sb.AppendLine($"  Orden #{o.Id:D4}  |  RD$ {o.TotalPagado:N2}  |  {o.FechaEmision:dd/MM/yyyy}");
            sb.AppendLine();
            sb.AppendLine("¿Cobrar la primera orden pendiente con el método de pago seleccionado?");

            var confirmar = MessageBox.Show(sb.ToString(), "Órdenes Web Pendientes",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            var ordenPagar  = ordenes[0];
            string metodoPago = cmbMetodoPago.Text;

            bool exito = await _apiCliente.PagarOrdenWebAsync(ordenPagar.Id, metodoPago);
            if (exito)
            {
                MessageBox.Show(
                    $"¡Orden #{ordenPagar.Id:D4} cobrada!\nTotal: RD$ {ordenPagar.TotalPagado:N2}\nMétodo: {metodoPago}",
                    "Pago Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarLabelFondo();
            }
            else
            {
                MessageBox.Show("No se pudo procesar el pago. Verifique la conexión e intente de nuevo.",
                    "Error de Pago", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

