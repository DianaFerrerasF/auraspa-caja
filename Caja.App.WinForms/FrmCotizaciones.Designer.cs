namespace Caja.App.WinForms
{
    partial class FrmCotizaciones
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
            btnGuardarCotizacion = new Button();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            label11 = new Label();
            lblTotal = new Label();
            label13 = new Label();
            label12 = new Label();
            lblITBIS = new Label();
            lblSubtotal = new Label();
            label10 = new Label();
            label9 = new Label();
            dgvCarrito = new DataGridView();
            gbSeleccion = new GroupBox();
            cmbManicurista = new ComboBox();
            label16 = new Label();
            btnAnadir = new Button();
            label8 = new Label();
            numCantidad = new NumericUpDown();
            cmbServicio = new ComboBox();
            lblSer_Pro = new Label();
            gbSesion = new GroupBox();
            cmbCliente = new ComboBox();
            label3 = new Label();
            txtSucursal = new TextBox();
            label2 = new Label();
            txtCajero = new TextBox();
            label1 = new Label();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            ID = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            PrecioUnitario = new DataGridViewTextBoxColumn();
            ITBIS = new DataGridViewTextBoxColumn();
            SubTotal = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            gbSeleccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            gbSesion.SuspendLayout();
            SuspendLayout();
            // 
            // btnGuardarCotizacion
            // 
            btnGuardarCotizacion.BackColor = Color.FromArgb(5, 150, 105);
            btnGuardarCotizacion.Cursor = Cursors.Hand;
            btnGuardarCotizacion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardarCotizacion.ForeColor = Color.White;
            btnGuardarCotizacion.Location = new Point(842, 562);
            btnGuardarCotizacion.Name = "btnGuardarCotizacion";
            btnGuardarCotizacion.Size = new Size(337, 59);
            btnGuardarCotizacion.TabIndex = 17;
            btnGuardarCotizacion.Text = "Generar Cotización";
            btnGuardarCotizacion.UseVisualStyleBackColor = false;
            btnGuardarCotizacion.Click += btnGuardarCotizacion_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(lblITBIS);
            groupBox1.Controls.Add(lblSubtotal);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(837, 243);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(346, 324);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Facturación";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(209, 250, 229);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(lblTotal);
            panel1.Location = new Point(7, 203);
            panel1.Name = "panel1";
            panel1.Size = new Size(333, 102);
            panel1.TabIndex = 30;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(5, 150, 105);
            label11.Location = new Point(86, 15);
            label11.Name = "label11";
            label11.Size = new Size(148, 28);
            label11.TabIndex = 12;
            label11.Text = "Total Cotizado";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(5, 150, 105);
            lblTotal.Location = new Point(84, 43);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(158, 46);
            lblTotal.TabIndex = 15;
            lblTotal.Text = "0,000.00";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label13.Location = new Point(7, 161);
            label13.Name = "label13";
            label13.Size = new Size(332, 28);
            label13.TabIndex = 22;
            label13.Text = "----------------------------------------";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label12.Location = new Point(7, 133);
            label12.Name = "label12";
            label12.Size = new Size(332, 28);
            label12.TabIndex = 16;
            label12.Text = "----------------------------------------";
            // 
            // lblITBIS
            // 
            lblITBIS.AutoSize = true;
            lblITBIS.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblITBIS.ForeColor = Color.FromArgb(64, 64, 64);
            lblITBIS.Location = new Point(211, 91);
            lblITBIS.Name = "lblITBIS";
            lblITBIS.Size = new Size(53, 28);
            lblITBIS.TabIndex = 14;
            lblITBIS.Text = "18%";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.FromArgb(64, 64, 64);
            lblSubtotal.Location = new Point(22, 91);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(94, 28);
            lblSubtotal.TabIndex = 13;
            lblSubtotal.Text = "0,000.00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(64, 64, 64);
            label10.Location = new Point(211, 54);
            label10.Name = "label10";
            label10.Size = new Size(60, 28);
            label10.TabIndex = 11;
            label10.Text = "ITBIS";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(64, 64, 64);
            label9.Location = new Point(19, 54);
            label9.Name = "label9";
            label9.Size = new Size(92, 28);
            label9.TabIndex = 10;
            label9.Text = "Subtotal";
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCarrito.ColumnHeadersHeight = 29;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCarrito.Columns.AddRange(new DataGridViewColumn[] { ID, Descripcion, Cantidad, PrecioUnitario, ITBIS, SubTotal });
            dgvCarrito.Location = new Point(14, 243);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.Size = new Size(803, 324);
            dgvCarrito.TabIndex = 13;
            // 
            // gbSeleccion
            // 
            gbSeleccion.Controls.Add(cmbManicurista);
            gbSeleccion.Controls.Add(label16);
            gbSeleccion.Controls.Add(btnAnadir);
            gbSeleccion.Controls.Add(label8);
            gbSeleccion.Controls.Add(numCantidad);
            gbSeleccion.Controls.Add(cmbServicio);
            gbSeleccion.Controls.Add(lblSer_Pro);
            gbSeleccion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSeleccion.Location = new Point(8, 125);
            gbSeleccion.Name = "gbSeleccion";
            gbSeleccion.Size = new Size(1169, 112);
            gbSeleccion.TabIndex = 12;
            gbSeleccion.TabStop = false;
            gbSeleccion.Text = "Añadir Servicio";
            // 
            // cmbManicurista
            // 
            cmbManicurista.Cursor = Cursors.Hand;
            cmbManicurista.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbManicurista.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbManicurista.FormattingEnabled = true;
            cmbManicurista.Location = new Point(267, 68);
            cmbManicurista.Name = "cmbManicurista";
            cmbManicurista.Size = new Size(186, 31);
            cmbManicurista.TabIndex = 10;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label16.Location = new Point(267, 42);
            label16.Name = "label16";
            label16.Size = new Size(99, 23);
            label16.TabIndex = 11;
            label16.Text = "Manicurista";
            // 
            // btnAnadir
            // 
            btnAnadir.BackColor = Color.FromArgb(109, 40, 217);
            btnAnadir.Cursor = Cursors.Hand;
            btnAnadir.ForeColor = Color.White;
            btnAnadir.Location = new Point(823, 43);
            btnAnadir.Name = "btnAnadir";
            btnAnadir.Size = new Size(346, 56);
            btnAnadir.TabIndex = 9;
            btnAnadir.Text = "Añadir Servicio";
            btnAnadir.UseVisualStyleBackColor = false;
            btnAnadir.Click += btnAnadir_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label8.Location = new Point(493, 42);
            label8.Name = "label8";
            label8.Size = new Size(79, 23);
            label8.TabIndex = 8;
            label8.Text = "Cantidad";
            // 
            // numCantidad
            // 
            numCantidad.Cursor = Cursors.Hand;
            numCantidad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numCantidad.Location = new Point(493, 68);
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(79, 30);
            numCantidad.TabIndex = 7;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbServicio
            // 
            cmbServicio.Cursor = Cursors.Hand;
            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(19, 68);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(215, 31);
            cmbServicio.TabIndex = 5;
            // 
            // lblSer_Pro
            // 
            lblSer_Pro.AutoSize = true;
            lblSer_Pro.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblSer_Pro.Location = new Point(19, 42);
            lblSer_Pro.Name = "lblSer_Pro";
            lblSer_Pro.Size = new Size(70, 23);
            lblSer_Pro.TabIndex = 6;
            lblSer_Pro.Text = "Servicio";
            // 
            // gbSesion
            // 
            gbSesion.Controls.Add(cmbCliente);
            gbSesion.Controls.Add(label3);
            gbSesion.Controls.Add(txtSucursal);
            gbSesion.Controls.Add(label2);
            gbSesion.Controls.Add(txtCajero);
            gbSesion.Controls.Add(label1);
            gbSesion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSesion.Location = new Point(8, 10);
            gbSesion.Name = "gbSesion";
            gbSesion.Size = new Size(1160, 109);
            gbSesion.TabIndex = 11;
            gbSesion.TabStop = false;
            gbSesion.Text = "Información ";
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(32, 62);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(214, 31);
            cmbCliente.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.Location = new Point(32, 36);
            label3.Name = "label3";
            label3.Size = new Size(63, 23);
            label3.TabIndex = 4;
            label3.Text = "Cliente";
            // 
            // txtSucursal
            // 
            txtSucursal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSucursal.Location = new Point(549, 62);
            txtSucursal.Name = "txtSucursal";
            txtSucursal.ReadOnly = true;
            txtSucursal.Size = new Size(213, 30);
            txtSucursal.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(549, 36);
            label2.Name = "label2";
            label2.Size = new Size(79, 23);
            label2.TabIndex = 2;
            label2.Text = "Surcursal";
            // 
            // txtCajero
            // 
            txtCajero.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCajero.Location = new Point(303, 62);
            txtCajero.Name = "txtCajero";
            txtCajero.ReadOnly = true;
            txtCajero.Size = new Size(190, 30);
            txtCajero.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label1.Location = new Point(303, 36);
            label1.Name = "label1";
            label1.Size = new Size(59, 23);
            label1.TabIndex = 0;
            label1.Text = "Cajero";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Gray;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderColor = Color.Gray;
            btnEliminar.FlatAppearance.BorderSize = 3;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(275, 573);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(195, 48);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar Elemento";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(220, 38, 38);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnLimpiar.FlatAppearance.BorderSize = 3;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(14, 574);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(185, 48);
            btnLimpiar.TabIndex = 19;
            btnLimpiar.Text = "Limpiar Carrito";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // Descripcion
            // 
            Descripcion.DataPropertyName = "Descripcion";
            Descripcion.HeaderText = "Descripción";
            Descripcion.MinimumWidth = 6;
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.DataPropertyName = "Cantidad";
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // PrecioUnitario
            // 
            PrecioUnitario.DataPropertyName = "PrecioUnitario";
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = null;
            PrecioUnitario.DefaultCellStyle = dataGridViewCellStyle1;
            PrecioUnitario.HeaderText = "Precio Unitario";
            PrecioUnitario.MinimumWidth = 6;
            PrecioUnitario.Name = "PrecioUnitario";
            PrecioUnitario.ReadOnly = true;
            // 
            // ITBIS
            // 
            ITBIS.DataPropertyName = "ITBIS";
            dataGridViewCellStyle2.Format = "C2";
            ITBIS.DefaultCellStyle = dataGridViewCellStyle2;
            ITBIS.HeaderText = "ITBIS";
            ITBIS.MinimumWidth = 6;
            ITBIS.Name = "ITBIS";
            ITBIS.ReadOnly = true;
            // 
            // SubTotal
            // 
            SubTotal.DataPropertyName = "Subtotal";
            dataGridViewCellStyle3.Format = "C2";
            SubTotal.DefaultCellStyle = dataGridViewCellStyle3;
            SubTotal.HeaderText = "Subtotal";
            SubTotal.MinimumWidth = 6;
            SubTotal.Name = "SubTotal";
            SubTotal.ReadOnly = true;
            // 
            // FrmCotizaciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 634);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardarCotizacion);
            Controls.Add(groupBox1);
            Controls.Add(dgvCarrito);
            Controls.Add(gbSeleccion);
            Controls.Add(gbSesion);
            Name = "FrmCotizaciones";
            Text = "FrmCotizaciones";
            Load += FrmCotizaciones_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            gbSeleccion.ResumeLayout(false);
            gbSeleccion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            gbSesion.ResumeLayout(false);
            gbSesion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnGuardarCotizacion;
        private GroupBox groupBox1;
        private Label label13;
        private Label label12;
        private Label lblTotal;
        private Label lblITBIS;
        private Label lblSubtotal;
        private Label label11;
        private Label label10;
        private Label label9;
        private DataGridView dgvCarrito;
        private GroupBox gbSeleccion;
        private ComboBox cmbManicurista;
        private Label label16;
        private Button btnAnadir;
        private Label label8;
        private NumericUpDown numCantidad;
        private ComboBox cmbServicio;
        private Label lblSer_Pro;
        private GroupBox gbSesion;
        private ComboBox cmbCliente;
        private Label label3;
        private TextBox txtSucursal;
        private Label label2;
        private TextBox txtCajero;
        private Label label1;
        private Panel panel1;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn PrecioUnitario;
        private DataGridViewTextBoxColumn ITBIS;
        private DataGridViewTextBoxColumn SubTotal;
    }
}