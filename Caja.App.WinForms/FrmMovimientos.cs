using Caja.Core.Interfaces;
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

namespace Caja.App.WinForms
{
    public partial class FrmMovimientos : Form
    {
        private readonly ICajaService _cajaService;
        private readonly IAuthService _authService;
        private readonly ILogService _logService;
        private string _nombreUsuarioActual;

        public FrmMovimientos(ICajaService cajaService, IAuthService authService, ILogService logService)
        {
            InitializeComponent();
            _cajaService = cajaService;
            _authService = authService;
            _logService = logService;
        }

        private void FrmMovimientos_Load(object sender, EventArgs e)
        {
            // 1. Identificación y Permisos
            ConfigurarIdentidad();

            // 2. Configuración Visual
            ConfigurarGrid();
            ConfigurarFiltros();

            // 3. Carga Inicial
            RefrescarData();
        }
        private void ConfigurarIdentidad()
        {
            int idUsuario = _authService.GetUsuarioActualId() ?? 0;
            // Si el ID es 1, asumimos que es Diana (Admin)
            _nombreUsuarioActual = (idUsuario == 1) ? "Diana Ferreras" : "Usuario Estándar";

            // Si no es Admin, podrías deshabilitar filtros sensibles
            if (idUsuario != 1)
            {
                cmbEmpleado.Enabled = false; // Solo puede ver lo suyo
                _logService.Escribir(LogNivel.INFO, "Acceso a Movimientos por usuario limitado", _nombreUsuarioActual);
            }
        }
        private void ConfigurarGrid()
        {
            dgvMovimientos.AutoGenerateColumns = false;
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            
            if (dgvMovimientos.Columns.Contains("colId")) dgvMovimientos.Columns["colId"].DataPropertyName = "Id";
            if (dgvMovimientos.Columns.Contains("colConcepto")) dgvMovimientos.Columns["colConcepto"].DataPropertyName = "Concepto";
            if (dgvMovimientos.Columns.Contains("colFecha"))
            {
                dgvMovimientos.Columns["colFecha"].DataPropertyName = "FechaRegistro";
                dgvMovimientos.Columns["colFecha"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            }
            if (dgvMovimientos.Columns.Contains("colTipo")) dgvMovimientos.Columns["colTipo"].DataPropertyName = "Tipo";
            if (dgvMovimientos.Columns.Contains("colUsuario")) dgvMovimientos.Columns["colUsuario"].DataPropertyName = "UsuarioCajero";
            if (dgvMovimientos.Columns.Contains("colMonto")) dgvMovimientos.Columns["colMonto"].DataPropertyName = "Monto";
            if (dgvMovimientos.Columns.Contains("colEstado")) dgvMovimientos.Columns["colEstado"].DataPropertyName = "EstadoSincronizacion";
        }
        private void ConfigurarFiltros()
        {
            // ComboBox Empleado
            cmbEmpleado.Items.Clear();
            cmbEmpleado.Items.AddRange(new string[] { "Todos", "Diana Ferreras", "Anthony Reyes", "Laura de la Cruz", "Web" });
            cmbEmpleado.SelectedIndex = 0;

            // ComboBox Estado de Conexión (Sincronización)
            cmbEstadoSync.Items.Clear();
            cmbEstadoSync.Items.AddRange(new string[] { "Todos", "Sincronizado", "Pendiente Local" });
            cmbEstadoSync.SelectedIndex = 0;

            // Otros filtros
            cmbMetodoPago.Items.AddRange(new string[] { "Todos", "Efectivo", "Tarjeta", "Transferencia" });
            cmbMetodoPago.SelectedIndex = 0;

            cmbCondicionPago.Items.AddRange(new string[] { "Todos", "Contado", "Crédito" });
            cmbCondicionPago.SelectedIndex = 0;

            // Fecha
            dtpFecha.Enabled = false;
            chkUsarFecha.Checked = false;
        }
        private void RefrescarData()
        {
            try
            {
                DateTime? fechaFiltro = chkUsarFecha.Checked ? dtpFecha.Value.Date : (DateTime?)null;

                // 🔴 TRADUCIR EL FILTRO VISUAL AL TEXTO DE LA BASE DE DATOS
                string estadoSync = cmbEstadoSync.Text == "Pendiente Local" ? "Pendiente" : cmbEstadoSync.Text;

                // Llamamos al servicio usando el estado corregido
                var resultados = _cajaService.ObtenerHistorialCompleto(
                    fechaFiltro,
                    txtNoFactura.Text.Trim(),
                    txtCliente.Text.Trim(),
                    cmbEmpleado.Text,
                    cmbMetodoPago.Text,
                    cmbCondicionPago.Text,
                    estadoSync
                );

                dgvMovimientos.DataSource = null;
                dgvMovimientos.DataSource = resultados;

                if (dgvMovimientos.Columns.Contains("colMonto"))
                    dgvMovimientos.Columns["colMonto"].DefaultCellStyle.Format = "N2";

                PintarFilasAuditoria();
            }
            catch (Exception ex)
            {
                // 🔴 AHORA SÍ VEREMOS SI LA BASE DE DATOS FALLA
                MessageBox.Show("Error al cargar movimientos: " + ex.Message, "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Escribir(LogNivel.ERROR, "Fallo en Log Maestro", _nombreUsuarioActual, ex);
            }
        }
        private void PintarFilasAuditoria()
        {
            foreach (DataGridViewRow row in dgvMovimientos.Rows)
            {
                // Si el movimiento es de tipo SESION (Apertura/Cierre), le damos un color distinto
                var tipo = row.Cells["colTipo"].Value?.ToString(); // Asegúrate que el DataPropertyName sea 'Tipo'

                if (tipo == "SESION")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCyan;
                    row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                }
            }
        }
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            RefrescarData();
        }
        private void btnDeshacerFiltro_Click(object sender, EventArgs e)
        {
            txtNoFactura.Clear();
            txtCliente.Clear();
            chkUsarFecha.Checked = false;
            dtpFecha.Value = DateTime.Now;
            cmbEmpleado.SelectedIndex = 0;
            cmbEstadoSync.SelectedIndex = 0;
            cmbMetodoPago.SelectedIndex = 0;
            cmbCondicionPago.SelectedIndex = 0;
            RefrescarData();
        }
        private void chkUsarFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpFecha.Enabled = chkUsarFecha.Checked;
        }
        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvMovimientos.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Configurar el diálogo de impresión
            pdMovimientos.Document = printDocMovimientos;

            if (pdMovimientos.ShowDialog() == DialogResult.OK)
            {
                printDocMovimientos.Print();
            }
        }
        private void printDocMovimientos_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Fuentes y pinceles
            Font fontTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fontSubtitulo = new Font("Arial", 12, FontStyle.Bold);
            Font fontCuerpo = new Font("Arial", 10, FontStyle.Regular);
            Brush pincel = Brushes.Black;

            float x = 50; // Margen izquierdo
            float y = 50; // Margen superior
            float margenDerecho = e.PageBounds.Width - 50;

            // 1. Encabezado
            e.Graphics.DrawString("NAIL CENTER - REPORTE DE AUDITORÍA", fontTitulo, pincel, x, y);
            y += 30;
            e.Graphics.DrawString($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", fontCuerpo, pincel, x, y);
            y += 20;
            e.Graphics.DrawString($"Usuario: {_nombreUsuarioActual}", fontCuerpo, pincel, x, y);
            y += 30;

            // 2. Línea divisoria
            e.Graphics.DrawLine(Pens.Black, x, y, margenDerecho, y);
            y += 10;

            // 3. Cabeceras de Columnas
            e.Graphics.DrawString("REF/FACT", fontSubtitulo, pincel, x, y);
            e.Graphics.DrawString("TIPO", fontSubtitulo, pincel, x + 150, y);
            e.Graphics.DrawString("USUARIO", fontSubtitulo, pincel, x + 300, y);
            e.Graphics.DrawString("MONTO", fontSubtitulo, pincel, x + 500, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Gray, x, y, margenDerecho, y);
            y += 10;

            // 4. Recorrer el DataGridView e imprimir filas
            foreach (DataGridViewRow row in dgvMovimientos.Rows)
            {
                // Solo imprimimos lo que es visible en la página actual
                if (y > e.PageBounds.Height - 100)
                {
                    e.HasMorePages = true; // Si hay muchos datos, crea otra página
                    return;
                }

                string id = row.Cells["colId"].Value?.ToString() ?? "";
                string tipo = row.Cells["colTipo"].Value?.ToString() ?? "";
                string usuario = row.Cells["colUsuario"].Value?.ToString() ?? "";
                double monto = Convert.ToDouble(row.Cells["colMonto"].Value ?? 0);

                e.Graphics.DrawString(id, fontCuerpo, pincel, x, y);
                e.Graphics.DrawString(tipo, fontCuerpo, pincel, x + 150, y);
                e.Graphics.DrawString(usuario, fontCuerpo, pincel, x + 300, y);
                e.Graphics.DrawString(monto.ToString("N2"), fontCuerpo, pincel, x + 500, y);

                y += 20; // Espacio entre filas
            }

            e.Graphics.DrawLine(Pens.Black, x, y + 10, margenDerecho, y + 10);
            e.HasMorePages = false;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
