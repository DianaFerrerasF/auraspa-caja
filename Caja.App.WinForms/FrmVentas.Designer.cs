namespace Caja.App.WinForms
{
    partial class FrmVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVentas));
            gbSesion = new GroupBox();
            cmbCliente = new ComboBox();
            label3 = new Label();
            txtSucursal = new TextBox();
            label2 = new Label();
            txtCajero = new TextBox();
            label1 = new Label();
            label15 = new Label();
            lblFondoCaja = new Label();
            gbSeleccion = new GroupBox();
            cmbManicurista = new ComboBox();
            label16 = new Label();
            btnAnadir = new Button();
            label8 = new Label();
            numCantidad = new NumericUpDown();
            cmbServicio = new ComboBox();
            lblSer_Pro = new Label();
            cmbCategoria = new ComboBox();
            label6 = new Label();
            dgvCarrito = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            EmpleadoId = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            PrecioUnitario = new DataGridViewTextBoxColumn();
            ITBIS = new DataGridViewTextBoxColumn();
            SubTotal = new DataGridViewTextBoxColumn();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            lblTotal = new Label();
            label11 = new Label();
            btnEditarEfectivoRecibido = new Button();
            lblDevuelta = new Label();
            lblEfectivoRecibido = new Label();
            label14 = new Label();
            label7 = new Label();
            cmbMetodoPago = new ComboBox();
            label13 = new Label();
            cmbCondicionPago = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            lblITBIS = new Label();
            lblSubtotal = new Label();
            label10 = new Label();
            label9 = new Label();
            btnFacturar = new Button();
            printDoc = new System.Drawing.Printing.PrintDocument();
            printDialog = new PrintDialog();
            preview = new PrintPreviewDialog();
            gbSesion.SuspendLayout();
            gbSeleccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // gbSesion
            // 
            gbSesion.BackColor = Color.White;
            gbSesion.Controls.Add(cmbCliente);
            gbSesion.Controls.Add(label3);
            gbSesion.Controls.Add(txtSucursal);
            gbSesion.Controls.Add(label2);
            gbSesion.Controls.Add(txtCajero);
            gbSesion.Controls.Add(label1);
            gbSesion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSesion.Location = new Point(3, 3);
            gbSesion.Name = "gbSesion";
            gbSesion.Size = new Size(818, 104);
            gbSesion.TabIndex = 0;
            gbSesion.TabStop = false;
            gbSesion.Text = "Información ";
            gbSesion.Enter += gbSesion_Enter;
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(17, 67);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(214, 31);
            cmbCliente.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.Location = new Point(17, 38);
            label3.Name = "label3";
            label3.Size = new Size(63, 23);
            label3.TabIndex = 4;
            label3.Text = "Cliente";
            // 
            // txtSucursal
            // 
            txtSucursal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSucursal.Location = new Point(588, 68);
            txtSucursal.Name = "txtSucursal";
            txtSucursal.ReadOnly = true;
            txtSucursal.Size = new Size(186, 30);
            txtSucursal.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(588, 38);
            label2.Name = "label2";
            label2.Size = new Size(79, 23);
            label2.TabIndex = 2;
            label2.Text = "Surcursal";
            // 
            // txtCajero
            // 
            txtCajero.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCajero.Location = new Point(329, 68);
            txtCajero.Name = "txtCajero";
            txtCajero.ReadOnly = true;
            txtCajero.Size = new Size(176, 30);
            txtCajero.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label1.Location = new Point(329, 38);
            label1.Name = "label1";
            label1.Size = new Size(59, 23);
            label1.TabIndex = 0;
            label1.Text = "Cajero";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label15.ForeColor = Color.Gray;
            label15.Location = new Point(1124, 17);
            label15.Name = "label15";
            label15.Size = new Size(124, 23);
            label15.TabIndex = 7;
            label15.Text = "Fondo de Caja";
            label15.Click += label15_Click;
            // 
            // lblFondoCaja
            // 
            lblFondoCaja.AutoSize = true;
            lblFondoCaja.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFondoCaja.ForeColor = Color.Gray;
            lblFondoCaja.Location = new Point(1138, 41);
            lblFondoCaja.Name = "lblFondoCaja";
            lblFondoCaja.Size = new Size(90, 23);
            lblFondoCaja.TabIndex = 6;
            lblFondoCaja.Text = "00,000.00";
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
            gbSeleccion.Controls.Add(cmbCategoria);
            gbSeleccion.Controls.Add(label6);
            gbSeleccion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSeleccion.Location = new Point(12, 113);
            gbSeleccion.Name = "gbSeleccion";
            gbSeleccion.Size = new Size(809, 182);
            gbSeleccion.TabIndex = 3;
            gbSeleccion.TabStop = false;
            gbSeleccion.Text = "Añadir Servicio/Producto";
            // 
            // cmbManicurista
            // 
            cmbManicurista.Cursor = Cursors.Hand;
            cmbManicurista.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbManicurista.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbManicurista.FormattingEnabled = true;
            cmbManicurista.Location = new Point(243, 69);
            cmbManicurista.Name = "cmbManicurista";
            cmbManicurista.Size = new Size(186, 31);
            cmbManicurista.TabIndex = 10;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label16.Location = new Point(243, 43);
            label16.Name = "label16";
            label16.Size = new Size(99, 23);
            label16.TabIndex = 11;
            label16.Text = "Manicurista";
            // 
            // btnAnadir
            // 
            btnAnadir.BackColor = Color.FromArgb(109, 40, 217);
            btnAnadir.Cursor = Cursors.Hand;
            btnAnadir.FlatAppearance.BorderColor = Color.FromArgb(109, 40, 217);
            btnAnadir.FlatAppearance.BorderSize = 3;
            btnAnadir.ForeColor = Color.White;
            btnAnadir.Location = new Point(192, 119);
            btnAnadir.Name = "btnAnadir";
            btnAnadir.Size = new Size(457, 51);
            btnAnadir.TabIndex = 9;
            btnAnadir.Text = "Añadir al Carrito";
            btnAnadir.UseVisualStyleBackColor = false;
            btnAnadir.Click += btnAnadir_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label8.Location = new Point(682, 43);
            label8.Name = "label8";
            label8.Size = new Size(79, 23);
            label8.TabIndex = 8;
            label8.Text = "Cantidad";
            // 
            // numCantidad
            // 
            numCantidad.Cursor = Cursors.Hand;
            numCantidad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numCantidad.Location = new Point(682, 69);
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(83, 30);
            numCantidad.TabIndex = 7;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbServicio
            // 
            cmbServicio.Cursor = Cursors.Hand;
            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(462, 69);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(187, 31);
            cmbServicio.TabIndex = 5;
            // 
            // lblSer_Pro
            // 
            lblSer_Pro.AutoSize = true;
            lblSer_Pro.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblSer_Pro.Location = new Point(462, 43);
            lblSer_Pro.Name = "lblSer_Pro";
            lblSer_Pro.Size = new Size(77, 23);
            lblSer_Pro.TabIndex = 6;
            lblSer_Pro.Text = "Ser/Prod";
            // 
            // cmbCategoria
            // 
            cmbCategoria.Cursor = Cursors.Hand;
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(6, 69);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(186, 31);
            cmbCategoria.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label6.Location = new Point(6, 43);
            label6.Name = "label6";
            label6.Size = new Size(84, 23);
            label6.TabIndex = 4;
            label6.Text = "Categoría";
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCarrito.ColumnHeadersHeight = 29;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCarrito.Columns.AddRange(new DataGridViewColumn[] { ID, EmpleadoId, Descripcion, Cantidad, PrecioUnitario, ITBIS, SubTotal });
            dgvCarrito.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvCarrito.Location = new Point(18, 298);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.Size = new Size(803, 330);
            dgvCarrito.TabIndex = 4;
            dgvCarrito.CellContentClick += dgvCarrito_CellContentClick;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // EmpleadoId
            // 
            EmpleadoId.HeaderText = "Empleado";
            EmpleadoId.MinimumWidth = 6;
            EmpleadoId.Name = "EmpleadoId";
            EmpleadoId.ReadOnly = true;
            EmpleadoId.Visible = false;
            // 
            // Descripcion
            // 
            Descripcion.HeaderText = "Descripción";
            Descripcion.MinimumWidth = 6;
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // PrecioUnitario
            // 
            PrecioUnitario.HeaderText = "Precio Unitario";
            PrecioUnitario.MinimumWidth = 6;
            PrecioUnitario.Name = "PrecioUnitario";
            PrecioUnitario.ReadOnly = true;
            // 
            // ITBIS
            // 
            ITBIS.HeaderText = "ITBIS";
            ITBIS.MinimumWidth = 6;
            ITBIS.Name = "ITBIS";
            ITBIS.ReadOnly = true;
            // 
            // SubTotal
            // 
            SubTotal.HeaderText = "Subtotal";
            SubTotal.MinimumWidth = 6;
            SubTotal.Name = "SubTotal";
            SubTotal.ReadOnly = true;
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
            btnLimpiar.Location = new Point(20, 637);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(255, 48);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar Carrito";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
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
            btnEliminar.Location = new Point(568, 637);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(253, 48);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar Elemento";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(btnEditarEfectivoRecibido);
            groupBox1.Controls.Add(lblDevuelta);
            groupBox1.Controls.Add(lblEfectivoRecibido);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(cmbMetodoPago);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(cmbCondicionPago);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblITBIS);
            groupBox1.Controls.Add(lblSubtotal);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(834, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(418, 492);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Facturación";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(209, 250, 229);
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(label11);
            panel1.Location = new Point(19, 226);
            panel1.Name = "panel1";
            panel1.Size = new Size(388, 83);
            panel1.TabIndex = 29;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(5, 150, 105);
            lblTotal.Location = new Point(132, 38);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(129, 38);
            lblTotal.TabIndex = 15;
            lblTotal.Text = "0,000.00";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(5, 150, 105);
            label11.Location = new Point(125, 7);
            label11.Name = "label11";
            label11.Size = new Size(142, 28);
            label11.TabIndex = 12;
            label11.Text = "Total a Pagar:";
            // 
            // btnEditarEfectivoRecibido
            // 
            btnEditarEfectivoRecibido.FlatAppearance.BorderColor = Color.FromArgb(109, 40, 217);
            btnEditarEfectivoRecibido.FlatStyle = FlatStyle.Flat;
            btnEditarEfectivoRecibido.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnEditarEfectivoRecibido.ForeColor = Color.FromArgb(109, 40, 217);
            btnEditarEfectivoRecibido.Location = new Point(174, 342);
            btnEditarEfectivoRecibido.Name = "btnEditarEfectivoRecibido";
            btnEditarEfectivoRecibido.Size = new Size(67, 27);
            btnEditarEfectivoRecibido.TabIndex = 28;
            btnEditarEfectivoRecibido.Text = "Editar";
            btnEditarEfectivoRecibido.UseVisualStyleBackColor = true;
            btnEditarEfectivoRecibido.Click += btnEditarEfectivoRecibido_Click;
            // 
            // lblDevuelta
            // 
            lblDevuelta.AutoSize = true;
            lblDevuelta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDevuelta.ForeColor = Color.Gray;
            lblDevuelta.Location = new Point(19, 443);
            lblDevuelta.Name = "lblDevuelta";
            lblDevuelta.Size = new Size(94, 28);
            lblDevuelta.TabIndex = 27;
            lblDevuelta.Text = "0,000.00";
            // 
            // lblEfectivoRecibido
            // 
            lblEfectivoRecibido.AutoSize = true;
            lblEfectivoRecibido.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEfectivoRecibido.ForeColor = Color.FromArgb(109, 40, 217);
            lblEfectivoRecibido.Location = new Point(19, 373);
            lblEfectivoRecibido.Name = "lblEfectivoRecibido";
            lblEfectivoRecibido.Size = new Size(94, 28);
            lblEfectivoRecibido.TabIndex = 26;
            lblEfectivoRecibido.Text = "0,000.00";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label14.ForeColor = Color.FromArgb(64, 64, 64);
            label14.Location = new Point(19, 415);
            label14.Name = "label14";
            label14.Size = new Size(166, 23);
            label14.TabIndex = 25;
            label14.Text = "Devuelta al Cliente:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(64, 64, 64);
            label7.Location = new Point(19, 345);
            label7.Name = "label7";
            label7.Size = new Size(149, 23);
            label7.TabIndex = 24;
            label7.Text = "Efectivo Recibido";
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(230, 173);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(180, 31);
            cmbMetodoPago.TabIndex = 23;
            cmbMetodoPago.SelectedIndexChanged += cmbMetodoPago_SelectedIndexChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label13.Location = new Point(19, 312);
            label13.Name = "label13";
            label13.Size = new Size(388, 28);
            label13.TabIndex = 22;
            label13.Text = "-----------------------------------------------";
            // 
            // cmbCondicionPago
            // 
            cmbCondicionPago.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCondicionPago.FormattingEnabled = true;
            cmbCondicionPago.Location = new Point(19, 173);
            cmbCondicionPago.Name = "cmbCondicionPago";
            cmbCondicionPago.Size = new Size(180, 31);
            cmbCondicionPago.TabIndex = 21;
            cmbCondicionPago.SelectedIndexChanged += cmbCondicionPago_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(64, 64, 64);
            label5.Location = new Point(230, 142);
            label5.Name = "label5";
            label5.Size = new Size(143, 23);
            label5.TabIndex = 19;
            label5.Text = "Método de Pago";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(64, 64, 64);
            label4.Location = new Point(14, 142);
            label4.Name = "label4";
            label4.Size = new Size(160, 23);
            label4.TabIndex = 18;
            label4.Text = "Condición de Pago";
            // 
            // lblITBIS
            // 
            lblITBIS.AutoSize = true;
            lblITBIS.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblITBIS.ForeColor = Color.FromArgb(64, 64, 64);
            lblITBIS.Location = new Point(188, 89);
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
            lblSubtotal.Location = new Point(18, 89);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(94, 28);
            lblSubtotal.TabIndex = 13;
            lblSubtotal.Text = "0,000.00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(64, 64, 64);
            label10.Location = new Point(188, 61);
            label10.Name = "label10";
            label10.Size = new Size(51, 23);
            label10.TabIndex = 11;
            label10.Text = "ITBIS";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(64, 64, 64);
            label9.Location = new Point(18, 61);
            label9.Name = "label9";
            label9.Size = new Size(79, 23);
            label9.TabIndex = 10;
            label9.Text = "Subtotal";
            // 
            // btnFacturar
            // 
            btnFacturar.BackColor = Color.FromArgb(5, 150, 105);
            btnFacturar.Cursor = Cursors.Hand;
            btnFacturar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFacturar.ForeColor = Color.White;
            btnFacturar.Location = new Point(834, 569);
            btnFacturar.Name = "btnFacturar";
            btnFacturar.Size = new Size(418, 59);
            btnFacturar.TabIndex = 10;
            btnFacturar.Text = "Finalizar Compra";
            btnFacturar.UseVisualStyleBackColor = false;
            btnFacturar.Click += btnFacturar_Click;
            // 
            // printDialog
            // 
            printDialog.UseEXDialog = true;
            // 
            // preview
            // 
            preview.AutoScrollMargin = new Size(0, 0);
            preview.AutoScrollMinSize = new Size(0, 0);
            preview.ClientSize = new Size(400, 300);
            preview.Enabled = true;
            preview.Icon = (Icon)resources.GetObject("preview.Icon");
            preview.Name = "preview";
            preview.Visible = false;
            // 
            // FrmVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1271, 556);
            Controls.Add(lblFondoCaja);
            Controls.Add(btnFacturar);
            Controls.Add(label15);
            Controls.Add(groupBox1);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(dgvCarrito);
            Controls.Add(gbSeleccion);
            Controls.Add(gbSesion);
            Name = "FrmVentas";
            Text = "Ventas";
            Load += FrmVentas_Load;
            gbSesion.ResumeLayout(false);
            gbSesion.PerformLayout();
            gbSeleccion.ResumeLayout(false);
            gbSeleccion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbSesion;
        private Label label1;
        private TextBox txtSucursal;
        private Label label2;
        private TextBox txtCajero;
        private GroupBox gbSeleccion;
        private Label label6;
        private Label label8;
        private NumericUpDown numCantidad;
        private ComboBox cmbServicio;
        private Label lblSer_Pro;
        private ComboBox cmbCategoria;
        private Button btnAnadir;
        private DataGridView dgvCarrito;
        private Button btnLimpiar;
        private Button btnEliminar;
        private GroupBox groupBox1;
        private Label lblITBIS;
        private Label lblSubtotal;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label lblTotal;
        private Button btnFacturar;
        private Label label3;
        private Label label5;
        private Label label4;
        private ComboBox cmbMetodoPago;
        private Label label13;
        private ComboBox cmbCondicionPago;
        private Label label7;
        private Button btnEditarEfectivoRecibido;
        private Label lblDevuelta;
        private Label lblEfectivoRecibido;
        private Label label14;
        private Label lblFondoCaja;
        private Label label15;
        private ComboBox cmbCliente;
        private ComboBox cmbManicurista;
        private Label label16;
        private Panel panel1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn EmpleadoId;
        private DataGridViewTextBoxColumn Descripción;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn PrecioUnitario;
        private DataGridViewTextBoxColumn ITBIS;
        private DataGridViewTextBoxColumn SubTotal;
        private DataGridViewTextBoxColumn Descripcion;
        private System.Drawing.Printing.PrintDocument printDoc;
        private PrintDialog printDialog;
        private PrintPreviewDialog preview;
    }
}