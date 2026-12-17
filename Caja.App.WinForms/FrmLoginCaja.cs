using Caja.Core.Interfaces;
using Caja.Integracion;
using Caja.Services;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Caja.App.WinForms
{
    public partial class FrmLoginCaja : Form
    {
        private readonly IAuthService _authService;
        private readonly ICajaService _cajaService;
        private readonly ILogService _logService;
        private readonly ISyncService _syncService;
        private readonly ICoreApiCliente _apiCliente;
        public FrmLoginCaja(IAuthService authService, ICajaService cajaService, ILogService logService, ICoreApiCliente apiCliente, ISyncService syncService)
        {
            InitializeComponent();
            EstablecerPadding(txtUsername, 8);
            EstablecerPadding(txtPassword, 8);
            _authService = authService; // Inyección del servicio
            _cajaService = cajaService;
            _logService = logService;
            _apiCliente = apiCliente;
            _syncService = syncService;
        }

        private void FrmLoginCaja_Load(object sender, EventArgs e)
        {
            // 1. Configuramos el estado inicial del TextBox
            txtPassword.UseSystemPasswordChar = true;

            // 2. Vinculamos el botón al ImageList y ponemos el icono inicial (índice 0)
            btnMostrarPassword.ImageList = imageList1;
            btnMostrarPassword.ImageIndex = 0;
            btnMostrarPassword.Text = ""; // Quitamos cualquier texto para que luzca el icono
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Validaciones obligatorias de campos vacíos
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter all credentials.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Consumo del servicio de seguridad
            bool isAuthenticated = _authService.Login(txtUsername.Text, txtPassword.Text);

            if (isAuthenticated)
            {
                var menu = new FrmMenuCaja(_authService, _cajaService, _logService, _syncService, _apiCliente);
                menu.Show();
                this.Hide();
            }
            else
            {
                _logService.Escribir(LogNivel.WARNING, $"Intento de acceso fallido para el usuario: {txtUsername.Text}", "Sistema");
                MessageBox.Show("Invalid credentials or connection error.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmLoginCaja_Load_1(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, btnLogin.Width, btnLogin.Height);
            int radius = 15; // Ajusta qué tan redondeado lo quieres (más alto = más curvo)

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Width - radius, rect.X, radius, radius, 270, 90);
                path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();

                // Esto suaviza el borde para que no se vea "pixelado"
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // 1. Color de Fondo del Botón (Púrpura Vibrante de tu paleta)
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(151, 138, 221)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // 2. Dibujar el Texto del Botón (Blanco para contraste)
                TextRenderer.DrawText(e.Graphics, btnLogin.Text, btnLogin.Font, rect, Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            GraphicsPath cardPath = new GraphicsPath();
            Rectangle rect = panel1.ClientRectangle;
            int radius = 25; // Más redondeado para la tarjeta

            cardPath.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            cardPath.AddArc(rect.Width - radius, rect.X, radius, radius, 270, 90);
            cardPath.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
            cardPath.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
            cardPath.CloseAllFigures();

            panel1.Region = new Region(cardPath);
        }

        private void txtPassword_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnMostrarPassword_Click(object sender, EventArgs e)
        {
            // Invertimos el estado de ocultamiento
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

            // Cambiamos el índice de la imagen según el estado
            if (txtPassword.UseSystemPasswordChar)
            {
                // Estado: Oculto -> Mostrar icono de "Ojo Cerrado"
                btnMostrarPassword.ImageIndex = 0;

                // Opcional: Log de auditoría si alguien intenta ver la clave (INFO)
                _logService.Escribir(LogNivel.INFO, "Usuario ocultó visualización de contraseña", "Sistema");
            }
            else
            {
                // Estado: Visible -> Mostrar icono de "Ojo Abierto"
                btnMostrarPassword.ImageIndex = 1;

                _logService.Escribir(LogNivel.INFO, "Usuario activó visualización de contraseña", "Sistema");
            }
        }

// 1. Importamos la función de Windows para manejar márgenes
[DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);
    private const int EM_SETMARGINS = 0xd3;
    private const int EC_LEFTMARGIN = 0x1;

    // 2. Creamos un método reutilizable
    private void EstablecerPadding(TextBox textBox, int pixeles)
    {
        SendMessage(textBox.Handle, EM_SETMARGINS, (IntPtr)EC_LEFTMARGIN, (IntPtr)(pixeles));
    }
}
}
