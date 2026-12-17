namespace Caja.App.WinForms
{
    partial class FrmCxC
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            gbSesion = new GroupBox();
            chkUsarFecha = new CheckBox();
            txtNoFactura = new TextBox();
            btnDeshacerFiltro = new Button();
            btnFiltrar = new Button();
            label6 = new Label();
            comboBox1 = new ComboBox();
            dtpFechaVenta = new DateTimePicker();
            cmbCliente = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            dgvCxC = new DataGridView();
            btnHistorialPagos = new Button();
            btnRegistrarAbono = new Button();
            label4 = new Label();
            label5 = new Label();
            lblTottal = new Label();
            lblCantidadDeudores = new Label();
            button1 = new Button();
            label7 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printDialog1 = new PrintDialog();
            CventaId = new DataGridViewTextBoxColumn();
            Ccliente = new DataGridViewTextBoxColumn();
            CTotalFacturado = new DataGridViewTextBoxColumn();
            CMontoPagado = new DataGridViewTextBoxColumn();
            CSaldoActual = new DataGridViewTextBoxColumn();
            CDiasAtraso = new DataGridViewTextBoxColumn();
            gbSesion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCxC).BeginInit();
            SuspendLayout();
            // 
            // gbSesion
            // 
            gbSesion.Controls.Add(chkUsarFecha);
            gbSesion.Controls.Add(txtNoFactura);
            gbSesion.Controls.Add(btnDeshacerFiltro);
            gbSesion.Controls.Add(btnFiltrar);
            gbSesion.Controls.Add(label6);
            gbSesion.Controls.Add(comboBox1);
            gbSesion.Controls.Add(dtpFechaVenta);
            gbSesion.Controls.Add(cmbCliente);
            gbSesion.Controls.Add(label3);
            gbSesion.Controls.Add(label1);
            gbSesion.Controls.Add(label2);
            gbSesion.Dock = DockStyle.Top;
            gbSesion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSesion.Location = new Point(0, 0);
            gbSesion.Name = "gbSesion";
            gbSesion.Size = new Size(1188, 146);
            gbSesion.TabIndex = 12;
            gbSesion.TabStop = false;
            gbSesion.Text = "Filtrado";
            // 
            // chkUsarFecha
            // 
            chkUsarFecha.AutoSize = true;
            chkUsarFecha.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkUsarFecha.Location = new Point(616, 110);
            chkUsarFecha.Name = "chkUsarFecha";
            chkUsarFecha.Size = new Size(170, 24);
            chkUsarFecha.TabIndex = 20;
            chkUsarFecha.Text = "Usar fecha para filtro";
            chkUsarFecha.UseVisualStyleBackColor = true;
            chkUsarFecha.CheckedChanged += chkUsarFecha_CheckedChanged;
            // 
            // txtNoFactura
            // 
            txtNoFactura.BackColor = Color.FromArgb(211, 228, 254);
            txtNoFactura.Font = new Font("Segoe UI", 10.2F);
            txtNoFactura.Location = new Point(460, 74);
            txtNoFactura.Name = "txtNoFactura";
            txtNoFactura.Size = new Size(117, 30);
            txtNoFactura.TabIndex = 19;
            // 
            // btnDeshacerFiltro
            // 
            btnDeshacerFiltro.BackColor = Color.FromArgb(229, 238, 255);
            btnDeshacerFiltro.Cursor = Cursors.Hand;
            btnDeshacerFiltro.FlatAppearance.BorderColor = Color.FromArgb(211, 228, 254);
            btnDeshacerFiltro.FlatAppearance.BorderSize = 2;
            btnDeshacerFiltro.FlatStyle = FlatStyle.Flat;
            btnDeshacerFiltro.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDeshacerFiltro.ForeColor = Color.Gray;
            btnDeshacerFiltro.Location = new Point(1050, 94);
            btnDeshacerFiltro.Name = "btnDeshacerFiltro";
            btnDeshacerFiltro.Size = new Size(132, 40);
            btnDeshacerFiltro.TabIndex = 17;
            btnDeshacerFiltro.Text = "Deshacer";
            btnDeshacerFiltro.UseVisualStyleBackColor = false;
            btnDeshacerFiltro.Click += btnDeshacerFiltro_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(109, 40, 217);
            btnFiltrar.Cursor = Cursors.Hand;
            btnFiltrar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(890, 94);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(144, 40);
            btnFiltrar.TabIndex = 16;
            btnFiltrar.Text = "Aplicar Filtro";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label6.Location = new Point(460, 45);
            label6.Name = "label6";
            label6.Size = new Size(98, 23);
            label6.TabIndex = 18;
            label6.Text = "No. Factura";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(211, 228, 254);
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = new Font("Segoe UI", 10.2F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(252, 74);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(181, 31);
            comboBox1.TabIndex = 14;
            // 
            // dtpFechaVenta
            // 
            dtpFechaVenta.Font = new Font("Segoe UI", 10.2F);
            dtpFechaVenta.Format = DateTimePickerFormat.Short;
            dtpFechaVenta.Location = new Point(616, 74);
            dtpFechaVenta.Name = "dtpFechaVenta";
            dtpFechaVenta.Size = new Size(170, 30);
            dtpFechaVenta.TabIndex = 13;
            // 
            // cmbCliente
            // 
            cmbCliente.BackColor = Color.FromArgb(211, 228, 254);
            cmbCliente.FlatStyle = FlatStyle.Flat;
            cmbCliente.Font = new Font("Segoe UI", 10.2F);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(32, 73);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(201, 31);
            cmbCliente.TabIndex = 8;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label1.Location = new Point(616, 45);
            label1.Name = "label1";
            label1.Size = new Size(128, 23);
            label1.TabIndex = 0;
            label1.Text = "Fecha de Venta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(252, 45);
            label2.Name = "label2";
            label2.Size = new Size(79, 23);
            label2.TabIndex = 2;
            label2.Text = "Surcursal";
            // 
            // dgvCxC
            // 
            dgvCxC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCxC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCxC.Columns.AddRange(new DataGridViewColumn[] { CventaId, Ccliente, CTotalFacturado, CMontoPagado, CSaldoActual, CDiasAtraso });
            dgvCxC.Location = new Point(12, 168);
            dgvCxC.Name = "dgvCxC";
            dgvCxC.RowHeadersWidth = 51;
            dgvCxC.Size = new Size(887, 341);
            dgvCxC.TabIndex = 13;
            // 
            // btnHistorialPagos
            // 
            btnHistorialPagos.BackColor = Color.FromArgb(109, 40, 217);
            btnHistorialPagos.Cursor = Cursors.Hand;
            btnHistorialPagos.FlatAppearance.BorderColor = Color.FromArgb(109, 40, 217);
            btnHistorialPagos.FlatAppearance.BorderSize = 3;
            btnHistorialPagos.FlatStyle = FlatStyle.Flat;
            btnHistorialPagos.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHistorialPagos.ForeColor = Color.White;
            btnHistorialPagos.Location = new Point(908, 168);
            btnHistorialPagos.Name = "btnHistorialPagos";
            btnHistorialPagos.Size = new Size(268, 58);
            btnHistorialPagos.TabIndex = 14;
            btnHistorialPagos.Text = "Ver Historial de Pagos";
            btnHistorialPagos.UseVisualStyleBackColor = false;
            btnHistorialPagos.Click += btnHistorialPagos_Click;
            // 
            // btnRegistrarAbono
            // 
            btnRegistrarAbono.BackColor = Color.FromArgb(109, 40, 217);
            btnRegistrarAbono.Cursor = Cursors.Hand;
            btnRegistrarAbono.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarAbono.ForeColor = Color.White;
            btnRegistrarAbono.Location = new Point(12, 528);
            btnRegistrarAbono.Name = "btnRegistrarAbono";
            btnRegistrarAbono.Size = new Size(221, 49);
            btnRegistrarAbono.TabIndex = 15;
            btnRegistrarAbono.Text = "Registrar Abono";
            btnRegistrarAbono.UseVisualStyleBackColor = false;
            btnRegistrarAbono.Click += btnRegistrarAbono_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label4.Location = new Point(1044, 512);
            label4.Name = "label4";
            label4.Size = new Size(132, 23);
            label4.TabIndex = 18;
            label4.Text = "Total de Deudas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label5.Location = new Point(718, 512);
            label5.Name = "label5";
            label5.Size = new Size(181, 23);
            label5.TabIndex = 19;
            label5.Text = "Cantidad de Deudores";
            // 
            // lblTottal
            // 
            lblTottal.AutoSize = true;
            lblTottal.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTottal.ForeColor = Color.FromArgb(186, 26, 26);
            lblTottal.Location = new Point(1044, 535);
            lblTottal.Name = "lblTottal";
            lblTottal.Size = new Size(93, 41);
            lblTottal.TabIndex = 20;
            lblTottal.Text = "$0.00";
            // 
            // lblCantidadDeudores
            // 
            lblCantidadDeudores.AutoSize = true;
            lblCantidadDeudores.Font = new Font("Segoe UI Semibold", 14.2F, FontStyle.Bold);
            lblCantidadDeudores.Location = new Point(859, 535);
            lblCantidadDeudores.Name = "lblCantidadDeudores";
            lblCantidadDeudores.Size = new Size(40, 32);
            lblCantidadDeudores.TabIndex = 21;
            lblCantidadDeudores.Text = "00";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(229, 238, 255);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(211, 228, 254);
            button1.FlatAppearance.BorderSize = 3;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button1.ForeColor = Color.Gray;
            button1.Location = new Point(1068, 429);
            button1.Name = "button1";
            button1.Size = new Size(104, 34);
            button1.TabIndex = 22;
            button1.Text = "Exportar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label7.Location = new Point(944, 403);
            label7.Name = "label7";
            label7.Size = new Size(228, 23);
            label7.TabIndex = 23;
            label7.Text = "Imprimir o Exportar Historial";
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
            // CventaId
            // 
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(109, 40, 217);
            CventaId.DefaultCellStyle = dataGridViewCellStyle1;
            CventaId.HeaderText = "ID Venta";
            CventaId.MinimumWidth = 6;
            CventaId.Name = "CventaId";
            CventaId.ReadOnly = true;
            // 
            // Ccliente
            // 
            Ccliente.HeaderText = "Cliente";
            Ccliente.MinimumWidth = 6;
            Ccliente.Name = "Ccliente";
            Ccliente.ReadOnly = true;
            // 
            // CTotalFacturado
            // 
            dataGridViewCellStyle2.Format = "C2";
            CTotalFacturado.DefaultCellStyle = dataGridViewCellStyle2;
            CTotalFacturado.HeaderText = "Total Facturado";
            CTotalFacturado.MinimumWidth = 6;
            CTotalFacturado.Name = "CTotalFacturado";
            // 
            // CMontoPagado
            // 
            dataGridViewCellStyle3.Format = "C2";
            CMontoPagado.DefaultCellStyle = dataGridViewCellStyle3;
            CMontoPagado.HeaderText = "Abono";
            CMontoPagado.MinimumWidth = 6;
            CMontoPagado.Name = "CMontoPagado";
            CMontoPagado.ReadOnly = true;
            // 
            // CSaldoActual
            // 
            dataGridViewCellStyle4.Format = "C2";
            CSaldoActual.DefaultCellStyle = dataGridViewCellStyle4;
            CSaldoActual.HeaderText = "Saldo Actual";
            CSaldoActual.MinimumWidth = 6;
            CSaldoActual.Name = "CSaldoActual";
            CSaldoActual.ReadOnly = true;
            // 
            // CDiasAtraso
            // 
            CDiasAtraso.HeaderText = "Atraso (Días)";
            CDiasAtraso.MinimumWidth = 6;
            CDiasAtraso.Name = "CDiasAtraso";
            CDiasAtraso.ReadOnly = true;
            // 
            // FrmCxC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 585);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(lblCantidadDeudores);
            Controls.Add(lblTottal);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnRegistrarAbono);
            Controls.Add(btnHistorialPagos);
            Controls.Add(dgvCxC);
            Controls.Add(gbSesion);
            Name = "FrmCxC";
            Text = "Cuentas por Cobrar -- Historial";
            Load += FrmCxC_Load;
            gbSesion.ResumeLayout(false);
            gbSesion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCxC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbSesion;
        private ComboBox cmbCliente;
        private Label label3;
        private Label label1;
        private DateTimePicker dtpFechaVenta;
        private ComboBox comboBox1;
        private Label label2;
        private DataGridView dgvCxC;
        private Button btnHistorialPagos;
        private Button btnRegistrarAbono;
        private Button btnDeshacerFiltro;
        private Button btnFiltrar;
        private Label label4;
        private Label label5;
        private Label lblTottal;
        private Label lblCantidadDeudores;
        private TextBox txtNoFactura;
        private Label label6;
        private CheckBox chkUsarFecha;
        private Button button1;
        private Label label7;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintDialog printDialog1;
        private DataGridViewTextBoxColumn CventaId;
        private DataGridViewTextBoxColumn Ccliente;
        private DataGridViewTextBoxColumn CTotalFacturado;
        private DataGridViewTextBoxColumn CMontoPagado;
        private DataGridViewTextBoxColumn CSaldoActual;
        private DataGridViewTextBoxColumn CDiasAtraso;
    }
}