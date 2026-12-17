namespace Caja.App.WinForms
{
    partial class FrmLoginCaja
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLoginCaja));
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblEstado = new Label();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            btnMostrarPassword = new Button();
            imageList1 = new ImageList(components);
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(211, 228, 254);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Cursor = Cursors.IBeam;
            txtUsername.Font = new Font("Segoe UI", 10.8F);
            txtUsername.Location = new Point(29, 256);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(206, 24);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(211, 228, 254);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Cursor = Cursors.IBeam;
            txtPassword.Font = new Font("Segoe UI", 10.8F);
            txtPassword.Location = new Point(29, 334);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(206, 24);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged_1;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(84, 70, 160);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Dock = DockStyle.Bottom;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(20, 413);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(320, 56);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Iniciar Sesión";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            btnLogin.Paint += btnLogin_Paint;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold);
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(205, 11);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(227, 50);
            lblEstado.TabIndex = 3;
            lblEstado.Text = "Bienvenido";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblEstado.Click += lblEstado_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(25, 17, 75);
            label1.Location = new Point(29, 225);
            label1.Name = "label1";
            label1.Size = new Size(81, 28);
            label1.TabIndex = 5;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(25, 17, 75);
            label2.Location = new Point(29, 303);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 6;
            label2.Text = "Contraseña";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 245, 250);
            panel1.Controls.Add(btnMostrarPassword);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtPassword);
            panel1.Location = new Point(72, 12);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(20);
            panel1.Size = new Size(360, 489);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // btnMostrarPassword
            // 
            btnMostrarPassword.BackgroundImageLayout = ImageLayout.Zoom;
            btnMostrarPassword.Cursor = Cursors.Hand;
            btnMostrarPassword.FlatAppearance.BorderSize = 0;
            btnMostrarPassword.FlatStyle = FlatStyle.Flat;
            btnMostrarPassword.ImageIndex = 0;
            btnMostrarPassword.ImageList = imageList1;
            btnMostrarPassword.Location = new Point(255, 334);
            btnMostrarPassword.Name = "btnMostrarPassword";
            btnMostrarPassword.Size = new Size(44, 31);
            btnMostrarPassword.TabIndex = 8;
            btnMostrarPassword.UseVisualStyleBackColor = true;
            btnMostrarPassword.Click += btnMostrarPassword_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "ojo cerrado Password.jpg");
            imageList1.Images.SetKeyName(1, "ojoPassword.png");
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Dock = DockStyle.Top;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(20, 20);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(320, 161);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-1, 323);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(623, 321);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // FrmLoginCaja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(496, 537);
            Controls.Add(panel1);
            Controls.Add(lblEstado);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FrmLoginCaja";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nail Center Login";
            Load += FrmLoginCaja_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblEstado;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button btnMostrarPassword;
        private ImageList imageList1;
    }
}
