using Caja.Core.DTOs;
using Caja.Core.Interfaces;
using Caja.Services;
using System.Drawing;
using System.Drawing.Printing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Caja.App.WinForms.FrmVentas;

namespace Caja.App.WinForms
{
    public partial class FrmCotizaciones : Form
    {
        private readonly ICajaService _cajaService;
        private readonly IAuthService _authService;
        private List<CotizacionDetalleDto> _carritoCotizacion = new List<CotizacionDetalleDto>();
        public FrmCotizaciones(ICajaService cajaService, IAuthService authService)
        {
            InitializeComponent();
            _cajaService = cajaService;
            _authService = authService;
        }
        private void FrmCotizaciones_Load(object sender, EventArgs e)
        {
            // Carga desde SQLite (Tarea 1 cumplida anteriormente)
            CargarCatalogos();

            int idCajero = _authService.GetUsuarioActualId() ?? 0;
            txtCajero.Text = (idCajero == 1) ? "Diana Ferreras" : "Usuario Desconocido";
            txtSucursal.Text = $"Sucursal #{_authService.GetSucursalActualId()}";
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
        private async void btnGuardarCotizacion_Click(object sender, EventArgs e)
        {
            // 1. Validación de seguridad: No guardar si el carrito está vacío
            if (dgvCarrito.Rows.Count == 0)
            {
                MessageBox.Show("Debe añadir al menos un servicio para generar una cotización.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Construcción del DTO de Cotización
                var nuevaCotizacion = new CotizacionDto
                {
                    // Generamos un ID amigable: COT-XXXXXX
                    Id = "COT-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    ClienteId = (int)cmbCliente.SelectedValue,
                    ClienteNombre = cmbCliente.Text,
                    Fecha = DateTime.Now,
                    Total = decimal.Parse(lblTotal.Text)
                };

                // 3. Mapeo de detalles desde el DataGridView
                // IMPORTANTE: Los nombres de las celdas deben coincidir con tu btnAnadir_Click
                foreach (DataGridViewRow row in dgvCarrito.Rows)
                {
                    if (row.IsNewRow) continue;

                    nuevaCotizacion.Detalles.Add(new CotizacionDetalleDto
                    {
                        ServicioId = Convert.ToInt32(row.Cells["ID"].Value),
                        Descripcion = row.Cells["Descripcion"].Value.ToString(),
                        Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value),
                        // Corregido: "PrecioUnitario" para que coincida con tu lógica de facturación
                        PrecioUnitario = decimal.Parse(row.Cells["PrecioUnitario"].Value.ToString())
                    });
                }

                // 4. Procesamiento: Guardado en SQLite + Envío al Core Oficial
                // Usamos await porque el envío al API de tu compañera puede tardar unos segundos
                bool exito = await _cajaService.RegistrarCotizacionAsync(nuevaCotizacion);

                if (exito)
                {
                    MessageBox.Show($"Cotización {nuevaCotizacion.Id} generada exitosamente.",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Generación del Reporte Visual (RDLC)
                    GenerarCotizacionTicket(nuevaCotizacion);

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Hubo un problema al procesar la cotización localmente.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}",
                                "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAnadir_Click(object sender, EventArgs e)
        {
            if (cmbServicio.SelectedItem == null) return;

            // 1. Usamos el modelo REAL del Core en lugar del temporal
            var seleccionado = (Caja.Core.ModelsCore.Servicio)cmbServicio.SelectedItem;
            int cantidad = (int)numCantidad.Value;

            // 2. En el modelo real, la propiedad se llama PrecioBase
            decimal precio = seleccionado.PrecioBase;

            decimal subtotalBruto = precio * cantidad;
            decimal itbis = subtotalBruto * 0.18m;
            decimal subtotalNeto = subtotalBruto + itbis;

            // USAMOS NOMBRES DE COLUMNA EN LUGAR DE ÍNDICES (Evita errores de orden)
            int n = dgvCarrito.Rows.Add();
            dgvCarrito.Rows[n].Cells["ID"].Value = seleccionado.Id;
            dgvCarrito.Rows[n].Cells["Descripcion"].Value = seleccionado.Nombre;
            dgvCarrito.Rows[n].Cells["Cantidad"].Value = cantidad;
            dgvCarrito.Rows[n].Cells["PrecioUnitario"].Value = precio.ToString("N2"); // Sin espacio
            dgvCarrito.Rows[n].Cells["ITBIS"].Value = itbis.ToString("N2");
            dgvCarrito.Rows[n].Cells["SubTotal"].Value = subtotalNeto.ToString("N2");

            ActualizarTotalesFinales();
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
        private void GenerarCotizacionTicket(CotizacionDto cotizacion)
        {
            // 1. Validar que el carrito tenga datos
            if (dgvCarrito.Rows.Count == 0 || (dgvCarrito.Rows.Count == 1 && dgvCarrito.Rows[0].IsNewRow))
            {
                MessageBox.Show("No hay artículos en el carrito para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Crear el Documento de Impresión
            PrintDocument printDoc = new PrintDocument();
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
                g.DrawString("*** COTIZACIÓN ***", fontSubtitulo, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 20;
                g.DrawString("RNC: 130-XXXXXX-X", fontNormal, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 15;
                g.DrawString("Tel: 809-555-0000", fontNormal, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 25;

                // --- DATOS DE LA COTIZACIÓN ---
                g.DrawString($"Número    : {cotizacion.Id}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Fecha     : {cotizacion.Fecha:dd/MM/yyyy hh:mm tt}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Cajero    : {txtCajero.Text}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Cliente   : {cotizacion.ClienteNombre}", fontNormal, brush, x, y); y += 15;
                g.DrawString($"Válido por: 15 días", fontNormal, brush, x, y); y += 25;

                // --- CABECERA DE SERVICIOS ---
                g.DrawString("---------------------------------", fontNormal, brush, x, y); y += 15;
                g.DrawString("CANT DESCRIPCION            TOTAL", fontNegrita, brush, x, y); y += 15;
                g.DrawString("---------------------------------", fontNormal, brush, x, y); y += 15;

                // --- LEER DETALLE DEL CARRITO VISUAL ---
                foreach (DataGridViewRow row in dgvCarrito.Rows)
                {
                    if (row.IsNewRow) continue;

                    string cant = row.Cells["Cantidad"].Value?.ToString() ?? "1";
                    string desc = row.Cells["Descripcion"].Value?.ToString() ?? "Servicio";
                    string precioStr = row.Cells["SubTotal"].Value?.ToString() ?? "0.00";

                    // Formateo de columnas
                    cant = cant.PadRight(4);
                    desc = desc.Length > 16 ? desc.Substring(0, 16) : desc.PadRight(16);
                    precioStr = precioStr.PadLeft(11);

                    g.DrawString($"{cant} {desc} {precioStr}", fontNormal, brush, x, y); y += 15;
                }

                g.DrawString("---------------------------------", fontNormal, brush, x, y); y += 15;

                // --- TOTALES ---
                string strSubtotal = string.IsNullOrWhiteSpace(lblSubtotal.Text) ? "0.00" : lblSubtotal.Text;
                string strITBIS = string.IsNullOrWhiteSpace(lblITBIS.Text) ? "0.00" : lblITBIS.Text;
                string strTotal = cotizacion.Total.ToString("N2");

                g.DrawString($"SUBTOTAL:".PadRight(20) + strSubtotal.PadLeft(13), fontNormal, brush, x, y); y += 15;
                g.DrawString($"ITBIS (18%):".PadRight(20) + strITBIS.PadLeft(13), fontNormal, brush, x, y); y += 15;
                g.DrawString($"TOTAL ESTIMADO:".PadRight(20) + strTotal.PadLeft(13), fontNegrita, brush, x, y); y += 25;

                // --- PIE DE PÁGINA (Avisos Legales) ---
                g.DrawString("Este documento es una cotización", fontNormal, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 15;
                g.DrawString("y no es válido como factura final.", fontNormal, brush, new RectangleF(x, y, ancho, 15), centerFormat); y += 25;
                g.DrawString("¡Esperamos servirle pronto!", fontSubtitulo, brush, new RectangleF(x, y, ancho, 20), centerFormat);
            };

            // 4. Mostrar Diálogo de Impresión
            try
            {
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDoc;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar imprimir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
