using Caja.Core.DTOs;
using Caja.Core.Interfaces;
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
    public partial class FrmHistorialPagos : Form
    {
        private readonly int _cxcId;
        private readonly ICajaService _cajaService;
        private string _nombreCliente; // <--- Agregamos esto para el reporte
        public FrmHistorialPagos(int cxcId, string cliente, ICajaService cajaService)
        {
            InitializeComponent();
            _cxcId = cxcId;
            _cajaService = cajaService;
            _nombreCliente = cliente; // <--- Guardamos el nombre
            this.Text = $"Historial: {cliente}";
        }
        private void FrmHistorialPagos_Load(object sender, EventArgs e)
        {
            // Bloqueamos el calendario al inicio para que el usuario sepa 
            // que debe marcar el Check para usarlo
            dtpFechaPago.Enabled = false;
            chkUsarFecha.Checked = false;

            // Cargamos los clientes para el ComboBox
            var clientes = _cajaService.ObtenerClientesLocales();
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombres";
            cmbCliente.ValueMember = "Id";
            cmbCliente.SelectedIndex = -1; // Para que empiece vacío

            // Cargar historial inicial
            dgvHistorialPago.DataSource = _cajaService.ObtenerHistorialPagos(_cxcId);

            ActualizarTotalAbonos();
        }
        private void ActualizarTotalAbonos()
        {
            var lista = (List<PagoHistorialDto>)dgvHistorialPago.DataSource;
            if (lista != null)
            {
                lblTotalAbonos.Text = $"Total Abonos: {lista.Sum(x => x.MontoAbonado):C}";
            }
        }
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            int? idCliente = null;
            if (cmbCliente.SelectedValue != null && (int)cmbCliente.SelectedValue > 0)
                idCliente = (int)cmbCliente.SelectedValue;

            string factura = string.IsNullOrWhiteSpace(txtNoFactura.Text) ? null : txtNoFactura.Text.Trim();

            // Lógica del Check: Si está marcado, mandamos la fecha; si no, mandamos null
            DateTime? fechaFiltro = chkUsarFecha.Checked ? dtpFechaPago.Value.Date : (DateTime?)null;

            // Llamamos al servicio con los parámetros listos
            var resultados = _cajaService.ObtenerHistorialPagos(idCliente, factura, fechaFiltro);
            dgvHistorialPago.DataSource = resultados;
        }
        private void dgvHistorialPago_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvHistorialPago.Columns[e.ColumnIndex].Name == "TipoPago") // Cambia "Tipo" por el nombre de tu columna
            {
                if (e.Value?.ToString() == "Completo")
                {
                    e.CellStyle.ForeColor = Color.DarkGreen;
                    e.CellStyle.Font = new Font(dgvHistorialPago.Font, FontStyle.Bold);
                }
            }
        }
        private void btnDeshacerFiltro_Click(object sender, EventArgs e)
        {
            cmbCliente.SelectedIndex = -1;
            txtNoFactura.Clear();
            chkUsarFecha.Checked = false; // Esto deshabilitará el dtp si usaste el evento anterior
            dtpFechaPago.Value = DateTime.Now;

            // Recargar todo
            dgvHistorialPago.DataSource = _cajaService.ObtenerHistorialPagos();
        }
        private void chkUsarFecha_CheckedChanged(object sender, EventArgs e)
        {
            // Solo habilitamos el calendario si el check está marcado
            dtpFechaPago.Enabled = chkUsarFecha.Checked;
        }
        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvHistorialPago.Rows.Count == 0)
            {
                MessageBox.Show("No hay pagos registrados para este historial.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font fontTitulo = new Font("Arial", 14, FontStyle.Bold);
            Font fontSub = new Font("Arial", 10, FontStyle.Bold);
            Font fontCuerpo = new Font("Arial", 9, FontStyle.Regular);
            Brush pincel = Brushes.Black;

            float x = 50, y = 50;
            float margenDerecho = e.PageBounds.Width - 50;

            // 1. Cabecera del Reporte
            e.Graphics.DrawString("NAIL CENTER - REPORTE DE ABONOS RECIBIDOS", fontTitulo, pincel, x, y);
            y += 30;
            e.Graphics.DrawString($"Cliente: {_nombreCliente}", fontSub, pincel, x, y);
            y += 20;
            e.Graphics.DrawString($"Fecha del Reporte: {DateTime.Now:dd/MM/yyyy HH:mm}", fontCuerpo, pincel, x, y);
            y += 25;

            e.Graphics.DrawLine(Pens.Black, x, y, margenDerecho, y);
            y += 10;

            // 2. Cabeceras de Tabla
            e.Graphics.DrawString("FACTURA", fontSub, pincel, x, y);
            e.Graphics.DrawString("FECHA PAGO", fontSub, pincel, x + 150, y);
            e.Graphics.DrawString("TIPO", fontSub, pincel, x + 300, y);
            e.Graphics.DrawString("MONTO ABONADO", fontSub, pincel, x + 450, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Gray, x, y, margenDerecho, y);
            y += 10;

            // 3. Datos del Grid
            foreach (DataGridViewRow row in dgvHistorialPago.Rows)
            {
                var pago = (PagoHistorialDto)row.DataBoundItem;
                if (pago == null) continue;

                e.Graphics.DrawString(pago.VentaId ?? "N/A", fontCuerpo, pincel, x, y);
                e.Graphics.DrawString(pago.FechaPago, fontCuerpo, pincel, x + 150, y);
                e.Graphics.DrawString(pago.TipoPago, fontCuerpo, pincel, x + 300, y);
                e.Graphics.DrawString(pago.MontoAbonado.ToString("C"), fontCuerpo, pincel, x + 450, y);

                y += 20;

                if (y > e.PageBounds.Height - 100)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            // 4. Pie de Reporte
            y += 20;
            e.Graphics.DrawLine(Pens.Black, x, y, margenDerecho, y);
            y += 10;
            e.Graphics.DrawString(lblTotalAbonos.Text, fontTitulo, pincel, x + 350, y);

            e.HasMorePages = false;
        } 
    }
}
    

