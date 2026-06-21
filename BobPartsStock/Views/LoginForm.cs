using System;
using System.Drawing;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private GestorUsuarios gestorUsuarios;

        public User UsuarioAutenticado { get; private set; }

        public LoginForm()
        {
            gestorUsuarios = new GestorUsuarios();
            InitializeComponent();
            UIHelper.EstilizarFormulario(this);
        }

        private void InitializeComponent()
        {
            this.Text = "Iniciar Sesión - BobPartspy";
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = UIHelper.Colores.ColorFondo;

            // Panel Izquierdo (Diseño e Identidad de Marca)
            Panel panelLeft = new Panel();
            panelLeft.Width = 300;
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Paint += (sender, e) => {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panelLeft.ClientRectangle,
                    Color.FromArgb(21, 101, 192), // Azul profundo
                    UIHelper.Colores.ColorPrimario, // Azul brillante
                    90F))
                {
                    e.Graphics.FillRectangle(brush, panelLeft.ClientRectangle);
                }
            };

            Label lblLogo = new Label();
            lblLogo.Text = "⚙️";
            lblLogo.Font = new Font("Segoe UI", 60);
            lblLogo.ForeColor = Color.White;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.AutoSize = false;
            lblLogo.Size = new Size(300, 100);
            lblLogo.Location = new Point(0, 80);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            Label lblTitleLeft = new Label();
            lblTitleLeft.Text = "BobPartspy";
            lblTitleLeft.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitleLeft.ForeColor = Color.White;
            lblTitleLeft.BackColor = Color.Transparent;
            lblTitleLeft.AutoSize = false;
            lblTitleLeft.Size = new Size(300, 40);
            lblTitleLeft.Location = new Point(0, 190);
            lblTitleLeft.TextAlign = ContentAlignment.MiddleCenter;

            Label lblSubTitleLeft = new Label();
            lblSubTitleLeft.Text = "Gestión de Inventario";
            lblSubTitleLeft.Font = new Font("Segoe UI", 11);
            lblSubTitleLeft.ForeColor = Color.FromArgb(227, 242, 253);
            lblSubTitleLeft.BackColor = Color.Transparent;
            lblSubTitleLeft.AutoSize = false;
            lblSubTitleLeft.Size = new Size(300, 60);
            lblSubTitleLeft.Location = new Point(0, 240);
            lblSubTitleLeft.TextAlign = ContentAlignment.MiddleCenter;

            Label lblVersion = new Label();
            lblVersion.Text = "v1.0.0";
            lblVersion.Font = new Font("Segoe UI", 8);
            lblVersion.ForeColor = Color.FromArgb(179, 229, 252);
            lblVersion.BackColor = Color.Transparent;
            lblVersion.AutoSize = false;
            lblVersion.Size = new Size(300, 20);
            lblVersion.Location = new Point(0, 370);
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;

            panelLeft.Controls.Add(lblLogo);
            panelLeft.Controls.Add(lblTitleLeft);
            panelLeft.Controls.Add(lblSubTitleLeft);
            panelLeft.Controls.Add(lblVersion);

            // Panel Derecho (Formulario de Inicio de Sesión)
            Panel panelRight = new Panel();
            panelRight.Dock = DockStyle.Fill;
            panelRight.BackColor = Color.White;
            panelRight.Padding = new Padding(40, 50, 40, 50);

            Label lblWelcome = new Label();
            lblWelcome.Text = "¡Bienvenido!";
            lblWelcome.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblWelcome.ForeColor = UIHelper.Colores.ColorTexto;
            lblWelcome.Location = new Point(40, 45);
            lblWelcome.AutoSize = true;

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Ingresa tus credenciales para acceder.";
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = UIHelper.Colores.ColorTextoClaro;
            lblSubtitle.Location = new Point(42, 90);
            lblSubtitle.AutoSize = true;

            Label lblUsername = new Label();
            lblUsername.Text = "👤 Usuario:";
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = UIHelper.Colores.ColorTexto;
            lblUsername.Location = new Point(40, 135);
            lblUsername.AutoSize = true;

            txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 12);
            txtUsername.Location = new Point(40, 160);
            txtUsername.Width = 300;
            UIHelper.EstilizarTextBox(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "🔑 Contraseña:";
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = UIHelper.Colores.ColorTexto;
            lblPassword.Location = new Point(40, 215);
            lblPassword.AutoSize = true;

            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.Location = new Point(40, 240);
            txtPassword.Width = 300;
            txtPassword.UseSystemPasswordChar = true;
            UIHelper.EstilizarTextBox(txtPassword);

            btnLogin = new Button();
            btnLogin.Text = "INGRESAR 🚀";
            btnLogin.Location = new Point(40, 310);
            btnLogin.Width = 300;
            btnLogin.Height = 45;
            UIHelper.EstilizarBotonPrimario(btnLogin);
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.Height = 45;
            btnLogin.Click += BtnLogin_Click;

            panelRight.Controls.Add(lblWelcome);
            panelRight.Controls.Add(lblSubtitle);
            panelRight.Controls.Add(lblUsername);
            panelRight.Controls.Add(txtUsername);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(btnLogin);

            this.Controls.Add(panelLeft);
            this.Controls.Add(panelRight);
            panelRight.BringToFront();
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var validUser = gestorUsuarios.ValidarLogin(user, pass);
            if (validUser != null)
            {
                UsuarioAutenticado = validUser;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
