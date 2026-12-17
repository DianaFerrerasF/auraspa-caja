namespace Caja.App.WinForms
{
    partial class FrmMovimientos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMovimientos));
            groupBox1 = new GroupBox();
            btnExportar = new Button();
            chkUsarFecha = new CheckBox();
            cmbEstadoSync = new ComboBox();
            btnDeshacerFiltro = new Button();
            label7 = new Label();
            cmbCondicionPago = new ComboBox();
            cmbMetodoPago = new ComboBox();
            cmbEmpleado = new ComboBox();
            dtpFecha = new DateTimePicker();
            txtCliente = new TextBox();
            txtNoFactura = new TextBox();
            btnFiltrar = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvMovimientos = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colConcepto = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colMonto = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            printDocMovimientos = new System.Drawing.Printing.PrintDocument();
            ppdMovimientos = new PrintPreviewDialog();
            pdMovimientos = new PrintDialog();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(239, 244, 255);
            groupBox1.Controls.Add(btnExportar);
            groupBox1.Controls.Add(chkUsarFecha);
            groupBox1.Controls.Add(cmbEstadoSync);
            groupBox1.Controls.Add(btnDeshacerFiltro);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(cmbCondicionPago);
            groupBox1.Controls.Add(cmbMetodoPago);
            groupBox1.Controls.Add(cmbEmpleado);
            groupBox1.Controls.Add(dtpFecha);
            groupBox1.Controls.Add(txtCliente);
            groupBox1.Controls.Add(txtNoFactura);
            groupBox1.Controls.Add(btnFiltrar);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1198, 193);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Búsqueda por Filtro";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.FromArgb(0, 108, 73);
            btnExportar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(969, 22);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(217, 54);
            btnExportar.TabIndex = 17;
            btnExportar.Text = "Exportar Datos";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // chkUsarFecha
            // 
            chkUsarFecha.AutoSize = true;
            chkUsarFecha.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkUsarFecha.Location = new Point(647, 101);
            chkUsarFecha.Name = "chkUsarFecha";
            chkUsarFecha.Size = new Size(210, 27);
            chkUsarFecha.TabIndex = 16;
            chkUsarFecha.Text = "Usar fecha para filtrado";
            chkUsarFecha.UseVisualStyleBackColor = true;
            chkUsarFecha.CheckedChanged += chkUsarFecha_CheckedChanged;
            // 
            // cmbEstadoSync
            // 
            cmbEstadoSync.BackColor = Color.FromArgb(211, 228, 254);
            cmbEstadoSync.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstadoSync.FormattingEnabled = true;
            cmbEstadoSync.Location = new Point(409, 132);
            cmbEstadoSync.Name = "cmbEstadoSync";
            cmbEstadoSync.Size = new Size(196, 31);
            cmbEstadoSync.TabIndex = 15;
            // 
            // btnDeshacerFiltro
            // 
            btnDeshacerFiltro.BackColor = Color.FromArgb(211, 228, 254);
            btnDeshacerFiltro.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeshacerFiltro.ForeColor = Color.Gray;
            btnDeshacerFiltro.Location = new Point(1038, 135);
            btnDeshacerFiltro.Name = "btnDeshacerFiltro";
            btnDeshacerFiltro.Size = new Size(148, 42);
            btnDeshacerFiltro.TabIndex = 7;
            btnDeshacerFiltro.Text = "Deshacer filtro";
            btnDeshacerFiltro.UseVisualStyleBackColor = false;
            btnDeshacerFiltro.Click += btnDeshacerFiltro_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(409, 109);
            label7.Name = "label7";
            label7.Size = new Size(163, 23);
            label7.TabIndex = 14;
            label7.Text = "Estado de Conexión";
            // 
            // cmbCondicionPago
            // 
            cmbCondicionPago.BackColor = Color.FromArgb(211, 228, 254);
            cmbCondicionPago.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCondicionPago.FormattingEnabled = true;
            cmbCondicionPago.Location = new Point(212, 135);
            cmbCondicionPago.Name = "cmbCondicionPago";
            cmbCondicionPago.Size = new Size(159, 31);
            cmbCondicionPago.TabIndex = 13;
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.BackColor = Color.FromArgb(211, 228, 254);
            cmbMetodoPago.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(12, 135);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(165, 31);
            cmbMetodoPago.TabIndex = 12;
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.BackColor = Color.FromArgb(211, 228, 254);
            cmbEmpleado.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(212, 65);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(159, 31);
            cmbEmpleado.TabIndex = 11;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(647, 65);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 30);
            dtpFecha.TabIndex = 10;
            // 
            // txtCliente
            // 
            txtCliente.BackColor = Color.FromArgb(211, 228, 254);
            txtCliente.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCliente.Location = new Point(409, 65);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(196, 30);
            txtCliente.TabIndex = 9;
            // 
            // txtNoFactura
            // 
            txtNoFactura.BackColor = Color.FromArgb(211, 228, 254);
            txtNoFactura.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoFactura.Location = new Point(12, 65);
            txtNoFactura.Name = "txtNoFactura";
            txtNoFactura.Size = new Size(165, 30);
            txtNoFactura.TabIndex = 8;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(83, 0, 183);
            btnFiltrar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(886, 135);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(135, 42);
            btnFiltrar.TabIndex = 6;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(212, 109);
            label6.Name = "label6";
            label6.Size = new Size(155, 23);
            label6.TabIndex = 5;
            label6.Text = "Condición de Pago";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 109);
            label5.Name = "label5";
            label5.Size = new Size(139, 23);
            label5.TabIndex = 4;
            label5.Text = "Método de Pago";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(647, 40);
            label4.Name = "label4";
            label4.Size = new Size(55, 23);
            label4.TabIndex = 3;
            label4.Text = "Fecha";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(409, 39);
            label3.Name = "label3";
            label3.Size = new Size(63, 23);
            label3.TabIndex = 2;
            label3.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(212, 40);
            label2.Name = "label2";
            label2.Size = new Size(86, 23);
            label2.TabIndex = 1;
            label2.Text = "Empleado";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(98, 23);
            label1.TabIndex = 0;
            label1.Text = "No. Factura";
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Columns.AddRange(new DataGridViewColumn[] { colId, colConcepto, colFecha, colTipo, colUsuario, colMonto, colEstado });
            dgvMovimientos.Dock = DockStyle.Fill;
            dgvMovimientos.Location = new Point(0, 193);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.RowHeadersWidth = 51;
            dgvMovimientos.Size = new Size(1198, 341);
            dgvMovimientos.TabIndex = 1;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colConcepto
            // 
            colConcepto.HeaderText = "Concepto";
            colConcepto.MinimumWidth = 6;
            colConcepto.Name = "colConcepto";
            colConcepto.ReadOnly = true;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha y Hora";
            colFecha.MinimumWidth = 6;
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            // 
            // colTipo
            // 
            colTipo.HeaderText = "Tipo de Acción";
            colTipo.MinimumWidth = 6;
            colTipo.Name = "colTipo";
            colTipo.ReadOnly = true;
            // 
            // colUsuario
            // 
            colUsuario.HeaderText = "Usuario";
            colUsuario.MinimumWidth = 6;
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            // 
            // colMonto
            // 
            colMonto.HeaderText = "Monto";
            colMonto.MinimumWidth = 6;
            colMonto.Name = "colMonto";
            colMonto.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado Sinc.";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // printDocMovimientos
            // 
            printDocMovimientos.PrintPage += printDocMovimientos_PrintPage;
            // 
            // ppdMovimientos
            // 
            ppdMovimientos.AutoScrollMargin = new Size(0, 0);
            ppdMovimientos.AutoScrollMinSize = new Size(0, 0);
            ppdMovimientos.ClientSize = new Size(400, 300);
            ppdMovimientos.Enabled = true;
            ppdMovimientos.Icon = (Icon)resources.GetObject("ppdMovimientos.Icon");
            ppdMovimientos.Name = "ppdMovimientos";
            ppdMovimientos.Visible = false;
            // 
            // pdMovimientos
            // 
            pdMovimientos.UseEXDialog = true;
            // 
            // FrmMovimientos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1198, 534);
            Controls.Add(dgvMovimientos);
            Controls.Add(groupBox1);
            Name = "FrmMovimientos";
            Text = "FrmMovimientos";
            Load += FrmMovimientos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private DateTimePicker dtpFecha;
        private TextBox txtCliente;
        private TextBox txtNoFactura;
        private Button btnDeshacerFiltro;
        private Button btnFiltrar;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cmbCondicionPago;
        private ComboBox cmbMetodoPago;
        private ComboBox cmbEmpleado;
        private ComboBox cmbEstadoSync;
        private Label label7;
        private CheckBox chkUsarFecha;
        private DataGridView dgvMovimientos;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colConcepto;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colMonto;
        private DataGridViewTextBoxColumn colEstado;
        private Button btnExportar;
        private System.Drawing.Printing.PrintDocument printDocMovimientos;
        private PrintPreviewDialog ppdMovimientos;
        private PrintDialog pdMovimientos;
    }
}