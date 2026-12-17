using Caja.Core.DTOs;
using Caja.Core.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caja.App.WinForms
{
    public partial class FrmCxC : Form
    {

        private readonly ICajaService _cajaService; // Esto quita el error de la línea 81
        private List<CuentaPorCobrarDto> _todasLasDeudas = new List<CuentaPorCobrarDto>();
        // Objetos para la exportación/impresión
        public FrmCxC(ICajaService cajaService)
        {
            InitializeComponent();
            _cajaService = cajaService;
            // Suscribimos el evento de impresión

        }
        private void CargarDeudas()
        {
            // Guardamos la lista completa en nuestra variable privada
            _todasLasDeudas = _cajaService.ObtenerListadoCxC();
            MostrarEnGrid(_todasLasDeudas);
        }
        private void btnRegistrarAbono_Click(object sender, EventArgs e)
        {
            if (dgvCxC.SelectedRows.Count == 0) return;

            var deuda = (CuentaPorCobrarDto)dgvCxC.SelectedRows[0].DataBoundItem;

            string input = Interaction.InputBox(
                $"Ingrese el monto del abono para {deuda.ClienteNombre}:\nSaldo Actual: {deuda.SaldoPendiente:C}",
                "Registrar Pago", "0.00");

            if (decimal.TryParse(input, out decimal monto) && monto > 0)
            {
                if (monto > deuda.SaldoPendiente)
                {
                    MessageBox.Show("El abono no puede ser mayor al saldo pendiente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool exito = _cajaService.RegistrarAbono(deuda.Id, monto);
                if (exito)
                {
                    MessageBox.Show("Abono registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDeudas();
                }
            }
        }
        private void FrmCxC_Load(object sender, EventArgs e)
        {
            // Inicializar el estado del calendario y checkbox
            dtpFechaVenta.Enabled = false;
            chkUsarFecha.Checked = false;

            CargarDeudas();
        }
        private void MostrarEnGrid(List<CuentaPorCobrarDto> lista)
        {
            dgvCxC.DataSource = null;
            dgvCxC.DataSource = lista;

            // Actualizamos los labels de resumen con la lista que estamos viendo
            decimal total = lista.Sum(x => x.SaldoPendiente);
            lblTottal.Text = total.ToString("C");
            lblCantidadDeudores.Text = lista.Count.ToString("00");
        }
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            var filtrados = _todasLasDeudas.AsEnumerable();

            // 1. Filtro por Cliente
            if (cmbCliente.SelectedValue != null && (int)cmbCliente.SelectedValue > 0)
            {
                int idCliente = (int)cmbCliente.SelectedValue;
                filtrados = filtrados.Where(x => x.ClienteId == idCliente);
            }

            // 2. Filtro por No. Factura (búsqueda parcial)
            if (!string.IsNullOrWhiteSpace(txtNoFactura.Text))
            {
                filtrados = filtrados.Where(x => x.VentaId.Contains(txtNoFactura.Text.ToUpper()));
            }

            // 3. Filtro por Fecha (Aplicado SOLO si el CheckBox está marcado)
            if (chkUsarFecha.Checked)
            {
                DateTime fechaBusqueda = dtpFechaVenta.Value.Date;
                // Filtramos usando la Fecha de Vencimiento como referencia
                filtrados = filtrados.Where(x => x.FechaVencimiento.Date == fechaBusqueda);
            }

            MostrarEnGrid(filtrados.ToList());
        }
        private void btnDeshacerFiltro_Click(object sender, EventArgs e)
        {
            cmbCliente.SelectedIndex = -1;
            txtNoFactura.Clear();

            // Reset de fecha
            chkUsarFecha.Checked = false;
            dtpFechaVenta.Value = DateTime.Now;

            MostrarEnGrid(_todasLasDeudas);
        }
        private void btnHistorialPagos_Click(object sender, EventArgs e)
        {
            if (dgvCxC.SelectedRows.Count == 0) return;

            var deuda = (CuentaPorCobrarDto)dgvCxC.SelectedRows[0].DataBoundItem;

            using (var frm = new FrmHistorialPagos(deuda.Id, deuda.ClienteNombre, _cajaService))
            {
                frm.ShowDialog();
            }
        }
        private void chkUsarFecha_CheckedChanged(object sender, EventArgs e)
        {
            // Habilita o deshabilita el calendario según el CheckBox
            dtpFechaVenta.Enabled = chkUsarFecha.Checked;
        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fontTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fontSubtitulo = new Font("Arial", 12, FontStyle.Bold);
            Font fontCuerpo = new Font("Arial", 10, FontStyle.Regular);
            Brush pincel = Brushes.Black;

            float x = 50;
            float y = 50;
            float margenDerecho = e.PageBounds.Width - 50;

            // 1. Encabezado
            e.Graphics.DrawString("NAIL CENTER - REPORTE DE CUENTAS POR COBRAR", fontTitulo, pincel, x, y);
            y += 30;
            e.Graphics.DrawString($"Fecha de Generación: {DateTime.Now:dd/MM/yyyy HH:mm}", fontCuerpo, pincel, x, y);
            y += 30;

            // 2. Línea divisoria
            e.Graphics.DrawLine(Pens.Black, x, y, margenDerecho, y);
            y += 10;

            // 3. Cabeceras de Columnas
            e.Graphics.DrawString("ID VENTA", fontSubtitulo, pincel, x, y);
            e.Graphics.DrawString("CLIENTE", fontSubtitulo, pincel, x + 150, y);
            e.Graphics.DrawString("FACTURADO", fontSubtitulo, pincel, x + 400, y);
            e.Graphics.DrawString("SALDO", fontSubtitulo, pincel, x + 550, y);
            e.Graphics.DrawString("ESTADO", fontSubtitulo, pincel, x + 650, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Gray, x, y, margenDerecho, y);
            y += 10;

            // 4. Filas de datos
            foreach (DataGridViewRow row in dgvCxC.Rows)
            {
                if (y > e.PageBounds.Height - 100)
                {
                    e.HasMorePages = true;
                    return;
                }

                var deuda = (CuentaPorCobrarDto)row.DataBoundItem;
                if (deuda == null) continue;

                string idVenta = deuda.VentaId ?? "";
                string cliente = deuda.ClienteNombre.Length > 22 ? deuda.ClienteNombre.Substring(0, 22) + "..." : deuda.ClienteNombre;
                string total = deuda.MontoTotal.ToString("N2");
                string saldo = deuda.SaldoPendiente.ToString("N2");
                string estado = deuda.Estado ?? "";

                e.Graphics.DrawString(idVenta, fontCuerpo, pincel, x, y);
                e.Graphics.DrawString(cliente, fontCuerpo, pincel, x + 150, y);
                e.Graphics.DrawString(total, fontCuerpo, pincel, x + 400, y);
                e.Graphics.DrawString(saldo, fontCuerpo, pincel, x + 550, y);
                e.Graphics.DrawString(estado, fontCuerpo, pincel, x + 650, y);

                y += 20;
            }

            e.Graphics.DrawLine(Pens.Black, x, y + 10, margenDerecho, y + 10);

            // 5. Totales Finales
            y += 30;
            e.Graphics.DrawString($"Cantidad de Deudores: {lblCantidadDeudores.Text}", fontCuerpo, pincel, x, y);
            e.Graphics.DrawString($"Total Pendiente: {lblTottal.Text}", fontSubtitulo, pincel, x + 400, y);

            e.HasMorePages = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvCxC.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }
    }
}
