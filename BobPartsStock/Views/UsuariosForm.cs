using System;
using System.Drawing;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public class UsuariosForm : Form
    {
        private GestorUsuarios gestorUsuarios;
        private DataGridView dgvUsuarios;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private int usuarioSeleccionadoId = 0;

        public UsuariosForm()
        {
            gestorUsuarios = new GestorUsuarios();
            InitializeComponent();
            CargarUsuarios();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Usuarios";
            this.Size = new Size(800, 500);
            this.BackColor = UIHelper.Colores.ColorFondo;

            Panel panelIzquierdo = new Panel();
            panelIzquierdo.Dock = DockStyle.Left;
            panelIzquierdo.Width = 300;
            panelIzquierdo.Padding = new Padding(20);
            panelIzquierdo.BackColor = Color.White;

            Label lblTituloForm = new Label();
            lblTituloForm.Text = "Datos del Usuario";
            lblTituloForm.Location = new Point(20, 20);
            UIHelper.EstilizarLabel(lblTituloForm, UIHelper.TipoLabel.TituloSecundario);

            Label lblUsername = new Label();
            lblUsername.Text = "Usuario:";
            lblUsername.Location = new Point(20, 70);
            UIHelper.EstilizarLabel(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(20, 95);
            txtUsername.Width = 260;
            UIHelper.EstilizarTextBox(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "Contraseña: (vacío = sin cambios)";
            lblPassword.Location = new Point(20, 140);
            UIHelper.EstilizarLabel(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(20, 165);
            txtPassword.Width = 260;
            txtPassword.UseSystemPasswordChar = true; // Ocultar caracteres
            UIHelper.EstilizarTextBox(txtPassword);

            Label lblRole = new Label();
            lblRole.Text = "Rol:";
            lblRole.Location = new Point(20, 210);
            UIHelper.EstilizarLabel(lblRole);

            cmbRole = new ComboBox();
            cmbRole.Location = new Point(20, 235);
            cmbRole.Width = 260;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new string[] { "Administrador", "Vendedor", "Repositor" });
            UIHelper.EstilizarComboBox(cmbRole);

            btnGuardar = new Button();
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.Location = new Point(20, 290);
            btnGuardar.Width = 125;
            UIHelper.EstilizarBotonExito(btnGuardar);
            btnGuardar.Click += BtnGuardar_Click;

            btnLimpiar = new Button();
            btnLimpiar.Text = "🧹 Limpiar";
            btnLimpiar.Location = new Point(155, 290);
            btnLimpiar.Width = 125;
            UIHelper.EstilizarBotonSecundario(btnLimpiar);
            btnLimpiar.Click += (s, e) => LimpiarFormulario();

            btnEliminar = new Button();
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.Location = new Point(20, 340);
            btnEliminar.Width = 260;
            UIHelper.EstilizarBotonDanger(btnEliminar);
            btnEliminar.Click += BtnEliminar_Click;
            btnEliminar.Enabled = false;

            panelIzquierdo.Controls.Add(lblTituloForm);
            panelIzquierdo.Controls.Add(lblUsername);
            panelIzquierdo.Controls.Add(txtUsername);
            panelIzquierdo.Controls.Add(lblPassword);
            panelIzquierdo.Controls.Add(txtPassword);
            panelIzquierdo.Controls.Add(lblRole);
            panelIzquierdo.Controls.Add(cmbRole);
            panelIzquierdo.Controls.Add(btnGuardar);
            panelIzquierdo.Controls.Add(btnLimpiar);
            panelIzquierdo.Controls.Add(btnEliminar);

            Panel panelDerecho = new Panel();
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Padding = new Padding(20);

            dgvUsuarios = new DataGridView();
            dgvUsuarios.Dock = DockStyle.Fill;
            UIHelper.EstilizarDataGridView(dgvUsuarios);
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            panelDerecho.Controls.Add(dgvUsuarios);

            this.Controls.Add(panelDerecho);
            this.Controls.Add(panelIzquierdo);
        }

        private void CargarUsuarios()
        {
            var usuarios = gestorUsuarios.ObtenerTodos();
            dgvUsuarios.DataSource = usuarios;
            
            if (dgvUsuarios.Columns.Contains("Password"))
            {
                dgvUsuarios.Columns["Password"].Visible = false; // No mostrar contraseñas
            }
            if (dgvUsuarios.Columns.Contains("Id"))
            {
                dgvUsuarios.Columns["Id"].Visible = false;
            }
            
            if (dgvUsuarios.Columns.Contains("Username"))
                dgvUsuarios.Columns["Username"].HeaderText = "Usuario";
            if (dgvUsuarios.Columns.Contains("Role"))
                dgvUsuarios.Columns["Role"].HeaderText = "Rol";
                
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = -1;
            usuarioSeleccionadoId = 0;
            btnEliminar.Enabled = false;
        }

        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsuarios.Rows[e.RowIndex];
                usuarioSeleccionadoId = Convert.ToInt32(row.Cells["Id"].Value);
                txtUsername.Text = row.Cells["Username"].Value.ToString();

                // Dejamos el campo vacío al editar.
                // Si el admin no lo modifica, ActualizarUsuario conserva el hash actual.
                txtPassword.Text = "";

                cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
                btnEliminar.Enabled = true;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || 
                string.IsNullOrWhiteSpace(txtPassword.Text) || 
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Por favor complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = new User
            {
                Id = usuarioSeleccionadoId,
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Role = cmbRole.SelectedItem.ToString()
            };

            try
            {
                if (usuarioSeleccionadoId == 0)
                {
                    gestorUsuarios.AgregarUsuario(usuario);
                    MessageBox.Show("Usuario agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    gestorUsuarios.ActualizarUsuario(usuario);
                    MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el usuario (¿nombre duplicado?): {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionadoId > 0)
            {
                var result = MessageBox.Show("¿Está seguro de que desea eliminar este usuario?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        gestorUsuarios.EliminarUsuario(usuarioSeleccionadoId);
                        MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarUsuarios();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar el usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
