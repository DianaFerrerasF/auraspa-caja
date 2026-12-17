namespace Caja.App.WinForms
{
    partial class FrmMenuCaja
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuCaja));
            btnMovimiento = new Button();
            btnVentas = new Button();
            btnApertura = new Button();
            btnCierre = new Button();
            lblUsuario = new Label();
            pnlMenu = new Panel();
            panel3 = new Panel();
            btnCerrarSesión = new Button();
            btnCxC = new Button();
            btnCotizacion = new Button();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            lblEstadoCaja = new Label();
            label2 = new Label();
            lblSucursal = new Label();
            lbl01 = new Label();
            lblEstadoConexion = new Label();
            lblHoraActual = new Label();
            label6 = new Label();
            lblModulo = new Label();
            lblFechaActual = new Label();
            pnlPrincipal = new Panel();
            tmrReloj = new System.Windows.Forms.Timer(components);
            pnlMenu.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnMovimiento
            // 
            btnMovimiento.Dock = DockStyle.Top;
            btnMovimiento.FlatAppearance.BorderSize = 0;
            btnMovimiento.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnMovimiento.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnMovimiento.FlatStyle = FlatStyle.Flat;
            btnMovimiento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMovimiento.ForeColor = Color.White;
            btnMovimiento.Location = new Point(0, 161);
            btnMovimiento.Name = "btnMovimiento";
            btnMovimiento.Size = new Size(244, 83);
            btnMovimiento.TabIndex = 0;
            btnMovimiento.Text = "MOVIMIENTOS";
            btnMovimiento.UseVisualStyleBackColor = true;
            btnMovimiento.Click += btnMovimiento_Click;
            // 
            // btnVentas
            // 
            btnVentas.Dock = DockStyle.Top;
            btnVentas.FlatAppearance.BorderSize = 0;
            btnVentas.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnVentas.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnVentas.ForeColor = Color.White;
            btnVentas.Location = new Point(0, 80);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(244, 81);
            btnVentas.TabIndex = 1;
            btnVentas.Text = "VENTAS";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnApertura
            // 
            btnApertura.Dock = DockStyle.Top;
            btnApertura.FlatAppearance.BorderSize = 0;
            btnApertura.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnApertura.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnApertura.FlatStyle = FlatStyle.Flat;
            btnApertura.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnApertura.ForeColor = Color.White;
            btnApertura.Location = new Point(0, 0);
            btnApertura.Name = "btnApertura";
            btnApertura.Size = new Size(244, 80);
            btnApertura.TabIndex = 2;
            btnApertura.Text = "APERTURA";
            btnApertura.UseVisualStyleBackColor = true;
            btnApertura.Click += btnApertura_Click;
            // 
            // btnCierre
            // 
            btnCierre.Dock = DockStyle.Bottom;
            btnCierre.FlatAppearance.BorderSize = 0;
            btnCierre.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnCierre.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnCierre.FlatStyle = FlatStyle.Flat;
            btnCierre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCierre.ForeColor = Color.White;
            btnCierre.Location = new Point(0, 558);
            btnCierre.Name = "btnCierre";
            btnCierre.Size = new Size(244, 77);
            btnCierre.TabIndex = 3;
            btnCierre.Text = "CERRAR CAJA";
            btnCierre.UseVisualStyleBackColor = true;
            btnCierre.Click += btnCierre_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(93, 9);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(141, 28);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Diana Ferreras";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(25, 17, 75);
            pnlMenu.Controls.Add(panel3);
            pnlMenu.Controls.Add(panel2);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(250, 725);
            pnlMenu.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnCerrarSesión);
            panel3.Controls.Add(btnCxC);
            panel3.Controls.Add(btnCotizacion);
            panel3.Controls.Add(btnMovimiento);
            panel3.Controls.Add(btnVentas);
            panel3.Controls.Add(btnCierre);
            panel3.Controls.Add(btnApertura);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 90);
            panel3.Name = "panel3";
            panel3.Size = new Size(244, 635);
            panel3.TabIndex = 6;
            // 
            // btnCerrarSesión
            // 
            btnCerrarSesión.Dock = DockStyle.Bottom;
            btnCerrarSesión.FlatAppearance.BorderSize = 0;
            btnCerrarSesión.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnCerrarSesión.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnCerrarSesión.FlatStyle = FlatStyle.Flat;
            btnCerrarSesión.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCerrarSesión.ForeColor = Color.White;
            btnCerrarSesión.Location = new Point(0, 475);
            btnCerrarSesión.Name = "btnCerrarSesión";
            btnCerrarSesión.Size = new Size(244, 83);
            btnCerrarSesión.TabIndex = 6;
            btnCerrarSesión.Text = "CERRAR SESIÓN";
            btnCerrarSesión.UseVisualStyleBackColor = true;
            btnCerrarSesión.Click += btnCerrarSesión_Click;
            // 
            // btnCxC
            // 
            btnCxC.Dock = DockStyle.Top;
            btnCxC.FlatAppearance.BorderSize = 0;
            btnCxC.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnCxC.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnCxC.FlatStyle = FlatStyle.Flat;
            btnCxC.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCxC.ForeColor = Color.White;
            btnCxC.Location = new Point(0, 327);
            btnCxC.Name = "btnCxC";
            btnCxC.Size = new Size(244, 83);
            btnCxC.TabIndex = 5;
            btnCxC.Text = "CUENTAS POR COBRAR";
            btnCxC.UseVisualStyleBackColor = true;
            btnCxC.Click += btnCxC_Click;
            // 
            // btnCotizacion
            // 
            btnCotizacion.Dock = DockStyle.Top;
            btnCotizacion.FlatAppearance.BorderSize = 0;
            btnCotizacion.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 10, 45);
            btnCotizacion.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 37, 95);
            btnCotizacion.FlatStyle = FlatStyle.Flat;
            btnCotizacion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCotizacion.ForeColor = Color.White;
            btnCotizacion.Location = new Point(0, 244);
            btnCotizacion.Name = "btnCotizacion";
            btnCotizacion.Size = new Size(244, 83);
            btnCotizacion.TabIndex = 4;
            btnCotizacion.Text = "COTIZACIONES";
            btnCotizacion.UseVisualStyleBackColor = true;
            btnCotizacion.Click += btnCotizacion_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(25, 17, 75);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblUsuario);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 90);
            panel2.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(94, 90);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(93, 41);
            label1.Name = "label1";
            label1.Size = new Size(69, 28);
            label1.TabIndex = 2;
            label1.Text = "Cajero";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblEstadoCaja);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblSucursal);
            panel1.Controls.Add(lbl01);
            panel1.Controls.Add(lblEstadoConexion);
            panel1.Controls.Add(lblHoraActual);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(lblModulo);
            panel1.Controls.Add(lblFechaActual);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(250, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1289, 122);
            panel1.TabIndex = 7;
            // 
            // lblEstadoCaja
            // 
            lblEstadoCaja.AutoSize = true;
            lblEstadoCaja.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblEstadoCaja.Location = new Point(139, 96);
            lblEstadoCaja.Name = "lblEstadoCaja";
            lblEstadoCaja.Size = new Size(158, 23);
            lblEstadoCaja.TabIndex = 14;
            lblEstadoCaja.Text = "ABIERTA/CERRADA";
            lblEstadoCaja.Click += lblEstadoCaja_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(6, 96);
            label2.Name = "label2";
            label2.Size = new Size(127, 23);
            label2.TabIndex = 13;
            label2.Text = "Estado de Caja:";
            // 
            // lblSucursal
            // 
            lblSucursal.AutoSize = true;
            lblSucursal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblSucursal.Location = new Point(607, 90);
            lblSucursal.Name = "lblSucursal";
            lblSucursal.Size = new Size(249, 23);
            lblSucursal.TabIndex = 10;
            lblSucursal.Text = "CONECTADO/DESCONECTADO";
            // 
            // lbl01
            // 
            lbl01.AutoSize = true;
            lbl01.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lbl01.Location = new Point(524, 90);
            lbl01.Name = "lbl01";
            lbl01.Size = new Size(77, 23);
            lbl01.TabIndex = 5;
            lbl01.Text = "Sucursal:";
            // 
            // lblEstadoConexion
            // 
            lblEstadoConexion.AutoSize = true;
            lblEstadoConexion.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblEstadoConexion.Location = new Point(1028, 90);
            lblEstadoConexion.Name = "lblEstadoConexion";
            lblEstadoConexion.Size = new Size(249, 23);
            lblEstadoConexion.TabIndex = 12;
            lblEstadoConexion.Text = "CONECTADO/DESCONECTADO";
            // 
            // lblHoraActual
            // 
            lblHoraActual.AutoSize = true;
            lblHoraActual.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblHoraActual.Location = new Point(1177, 9);
            lblHoraActual.Name = "lblHoraActual";
            lblHoraActual.Size = new Size(100, 23);
            lblHoraActual.TabIndex = 9;
            lblHoraActual.Text = "HH/MM/SS";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label6.Location = new Point(862, 90);
            label6.Name = "label6";
            label6.Size = new Size(167, 23);
            label6.TabIndex = 11;
            label6.Text = "Estado de Conexión:";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.BackColor = Color.Transparent;
            lblModulo.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModulo.ForeColor = Color.Black;
            lblModulo.Location = new Point(6, 19);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(270, 50);
            lblModulo.TabIndex = 3;
            lblModulo.Text = "Modulo Actual";
            // 
            // lblFechaActual
            // 
            lblFechaActual.AutoSize = true;
            lblFechaActual.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblFechaActual.Location = new Point(1011, 9);
            lblFechaActual.Name = "lblFechaActual";
            lblFechaActual.Size = new Size(124, 23);
            lblFechaActual.TabIndex = 8;
            lblFechaActual.Text = "DD/MM/AAAA";
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.Location = new Point(250, 122);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.Size = new Size(1289, 603);
            pnlPrincipal.TabIndex = 8;
            // 
            // tmrReloj
            // 
            tmrReloj.Enabled = true;
            tmrReloj.Interval = 1000;
            tmrReloj.Tick += tmrReloj_Tick;
            // 
            // FrmMenuCaja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1539, 725);
            Controls.Add(pnlPrincipal);
            Controls.Add(panel1);
            Controls.Add(pnlMenu);
            Name = "FrmMenuCaja";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú de Caja";
            WindowState = FormWindowState.Maximized;
            Load += FrmMenuCaja_Load;
            pnlMenu.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnMovimiento;
        private Button btnVentas;
        private Button btnApertura;
        private Button btnCierre;
        private Label lblUsuario;
        private Panel pnlMenu;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
        private Label lblModulo;
        private Panel pnlPrincipal;
        private Panel panel2;
        private Panel panel3;
        private Label lblSucursal;
        private Label lbl01;
        private Label lblEstadoConexion;
        private Label lblHoraActual;
        private Label label6;
        private Label lblFechaActual;
        private System.Windows.Forms.Timer tmrReloj;
        private Label label2;
        private Label lblEstadoCaja;
        private Button btnCotizacion;
        private Button btnCxC;
        private Button btnCerrarSesión;
    }
}