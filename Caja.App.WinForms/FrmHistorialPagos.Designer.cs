namespace Caja.App.WinForms
{
    partial class FrmHistorialPagos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            gbSesion = new GroupBox();
            chkUsarFecha = new CheckBox();
            txtNoFactura = new TextBox();
            label6 = new Label();
            btnDeshacerFiltro = new Button();
            btnFiltrar = new Button();
            dtpFechaPago = new DateTimePicker();
            cmbCliente = new ComboBox();
            label1 = new Label();
            label3 = new Label();
            dgvHistorialPago = new DataGridView();
            label4 = new Label();
            lblTotalAbonos = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printDialog1 = new PrintDialog();
            btnExportar = new Button();
            FechaPago = new DataGridViewTextBoxColumn();
            ClienteNombre = new DataGridViewTextBoxColumn();
            VentaId = new DataGridViewTextBoxColumn();
            MontoAbonado = new DataGridViewTextBoxColumn();
            TipoPago = new DataGridViewTextBoxColumn();
            gbSesion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialPago).BeginInit();
            SuspendLayout();
            // 
            // gbSesion
            // 
            gbSesion.BackColor = Color.FromArgb(239, 244, 255);
            gbSesion.Controls.Add(chkUsarFecha);
            gbSesion.Controls.Add(txtNoFactura);
            gbSesion.Controls.Add(label6);
            gbSesion.Controls.Add(btnDeshacerFiltro);
            gbSesion.Controls.Add(btnFiltrar);
            gbSesion.Controls.Add(dtpFechaPago);
            gbSesion.Controls.Add(cmbCliente);
            gbSesion.Controls.Add(label1);
            gbSesion.Controls.Add(label3);
            gbSesion.Dock = DockStyle.Top;
            gbSesion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSesion.Location = new Point(0, 0);
            gbSesion.Name = "gbSesion";
            gbSesion.Size = new Size(1095, 146);
            gbSesion.TabIndex = 13;
            gbSesion.TabStop = false;
            gbSesion.Text = "Filtrado";
            // 
            // chkUsarFecha
            // 
            chkUsarFecha.AutoSize = true;
            chkUsarFecha.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkUsarFecha.Location = new Point(438, 96);
            chkUsarFecha.Name = "chkUsarFecha";
            chkUsarFecha.Size = new Size(176, 27);
            chkUsarFecha.TabIndex = 20;
            chkUsarFecha.Text = "Usar filtro de fecha";
            chkUsarFecha.UseVisualStyleBackColor = true;
            chkUsarFecha.CheckedChanged += chkUsarFecha_CheckedChanged;
            // 
            // txtNoFactura
            // 
            txtNoFactura.CharacterCasing = CharacterCasing.Upper;
            txtNoFactura.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            txtNoFactura.Location = new Point(259, 71);
            txtNoFactura.Name = "txtNoFactura";
            txtNoFactura.Size = new Size(134, 30);
            txtNoFactura.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label6.Location = new Point(259, 45);
            label6.Name = "label6";
            label6.Size = new Size(98, 23);
            label6.TabIndex = 18;
            label6.Text = "No. Factura";
            // 
            // btnDeshacerFiltro
            // 
            btnDeshacerFiltro.BackColor = Color.FromArgb(229, 238, 255);
            btnDeshacerFiltro.Cursor = Cursors.Hand;
            btnDeshacerFiltro.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDeshacerFiltro.ForeColor = Color.Gray;
            btnDeshacerFiltro.Location = new Point(937, 96);
            btnDeshacerFiltro.Name = "btnDeshacerFiltro";
            btnDeshacerFiltro.Size = new Size(144, 42);
            btnDeshacerFiltro.TabIndex = 17;
            btnDeshacerFiltro.Text = "Deshacer";
            btnDeshacerFiltro.UseVisualStyleBackColor = false;
            btnDeshacerFiltro.Click += btnDeshacerFiltro_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(83, 0, 183);
            btnFiltrar.Cursor = Cursors.Hand;
            btnFiltrar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(750, 96);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(159, 42);
            btnFiltrar.TabIndex = 16;
            btnFiltrar.Text = "Aplicar Filtro";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // dtpFechaPago
            // 
            dtpFechaPago.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaPago.Format = DateTimePickerFormat.Short;
            dtpFechaPago.Location = new Point(438, 60);
            dtpFechaPago.Name = "dtpFechaPago";
            dtpFechaPago.Size = new Size(141, 30);
            dtpFechaPago.TabIndex = 13;
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(32, 71);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(191, 31);
            cmbCliente.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label1.Location = new Point(438, 37);
            label1.Name = "label1";
            label1.Size = new Size(123, 23);
            label1.TabIndex = 0;
            label1.Text = "Fecha de Pago";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.Location = new Point(32, 45);
            label3.Name = "label3";
            label3.Size = new Size(63, 23);
            label3.TabIndex = 4;
            label3.Text = "Cliente";
            // 
            // dgvHistorialPago
            // 
            dgvHistorialPago.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorialPago.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorialPago.Columns.AddRange(new DataGridViewColumn[] { FechaPago, ClienteNombre, VentaId, MontoAbonado, TipoPago });
            dgvHistorialPago.Location = new Point(12, 152);
            dgvHistorialPago.Name = "dgvHistorialPago";
            dgvHistorialPago.RowHeadersWidth = 51;
            dgvHistorialPago.Size = new Size(1071, 327);
            dgvHistorialPago.TabIndex = 14;
            dgvHistorialPago.CellFormatting += dgvHistorialPago_CellFormatting;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 108, 73);
            label4.Location = new Point(631, 499);
            label4.Name = "label4";
            label4.Size = new Size(133, 23);
            label4.TabIndex = 19;
            label4.Text = "Total de Abonos";
            // 
            // lblTotalAbonos
            // 
            lblTotalAbonos.AutoSize = true;
            lblTotalAbonos.Font = new Font("Segoe UI Semibold", 18.2F, FontStyle.Bold);
            lblTotalAbonos.ForeColor = Color.FromArgb(0, 108, 73);
            lblTotalAbonos.Location = new Point(631, 522);
            lblTotalAbonos.Name = "lblTotalAbonos";
            lblTotalAbonos.Size = new Size(76, 42);
            lblTotalAbonos.TabIndex = 20;
            lblTotalAbonos.Text = "0.00";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printDialog1
            // 
            printDialog1.Document = printDocument1;
            printDialog1.UseEXDialog = true;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.FromArgb(0, 108, 73);
            btnExportar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(806, 499);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(277, 59);
            btnExportar.TabIndex = 21;
            btnExportar.Text = "Imprimir Reporte";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // FechaPago
            // 
            FechaPago.HeaderText = "Fecha de Pago";
            FechaPago.MinimumWidth = 6;
            FechaPago.Name = "FechaPago";
            FechaPago.ReadOnly = true;
            // 
            // ClienteNombre
            // 
            ClienteNombre.HeaderText = "Cliente";
            ClienteNombre.MinimumWidth = 6;
            ClienteNombre.Name = "ClienteNombre";
            ClienteNombre.ReadOnly = true;
            // 
            // VentaId
            // 
            VentaId.HeaderText = "No. Factura";
            VentaId.MinimumWidth = 6;
            VentaId.Name = "VentaId";
            VentaId.ReadOnly = true;
            // 
            // MontoAbonado
            // 
            dataGridViewCellStyle1.Format = "C2";
            MontoAbonado.DefaultCellStyle = dataGridViewCellStyle1;
            MontoAbonado.HeaderText = "Monto Abonado";
            MontoAbonado.MinimumWidth = 6;
            MontoAbonado.Name = "MontoAbonado";
            MontoAbonado.ReadOnly = true;
            // 
            // TipoPago
            // 
            TipoPago.HeaderText = "Estado del Pago";
            TipoPago.MinimumWidth = 6;
            TipoPago.Name = "TipoPago";
            TipoPago.ReadOnly = true;
            // 
            // FrmHistorialPagos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 570);
            Controls.Add(btnExportar);
            Controls.Add(lblTotalAbonos);
            Controls.Add(label4);
            Controls.Add(dgvHistorialPago);
            Controls.Add(gbSesion);
            Name = "FrmHistorialPagos";
            Text = "FrmHistorialPagos";
            Load += FrmHistorialPagos_Load;
            gbSesion.ResumeLayout(false);
            gbSesion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialPago).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox gbSesion;
        private TextBox txtNoFactura;
        private Label label6;
        private Button btnDeshacerFiltro;
        private Button btnFiltrar;
        private ComboBox comboBox1;
        private DateTimePicker dtpFechaPago;
        private ComboBox cmbCliente;
        private Label label1;
        private Label label3;
        private Label lblTotalAbonos;
        private DataGridView dgvHistorialPago;
        private CheckBox chkUsarFecha;
        private Label label4;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintDialog printDialog1;
        private Button btnExportar;
        private DataGridViewTextBoxColumn FechaPago;
        private DataGridViewTextBoxColumn ClienteNombre;
        private DataGridViewTextBoxColumn VentaId;
        private DataGridViewTextBoxColumn MontoAbonado;
        private DataGridViewTextBoxColumn TipoPago;
    }
}