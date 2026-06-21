using System;
using System.Drawing;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public class ClientesForm : Form
    {
        private GestorClientes gestorClientes;
        private DataGridView dgvClientes;
        private TextBox txtNombre;
        private TextBox txtNumeroIdentidad;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private TextBox txtBuscar;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private int clienteSeleccionadoId = 0;

        public ClientesForm()
        {
            gestorClientes = new GestorClientes();      
            InitializeComponent();
            CargarClientes();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Clientes";
            this.Size = new Size(800, 550);
            this.BackColor = UIHelper.Colores.ColorFondo;

            Panel panelIzquierdo = new Panel();
            panelIzquierdo.Dock = DockStyle.Left;
            panelIzquierdo.Width = 300;
            panelIzquierdo.Padding = new Padding(20);
            panelIzquierdo.BackColor = Color.White;

            Label lblTituloForm = new Label();
            lblTituloForm.Text = "Datos del Cliente";
            lblTituloForm.Location = new Point(20, 20);
            UIHelper.EstilizarLabel(lblTituloForm, UIHelper.TipoLabel.TituloSecundario);

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(20, 70);
            UIHelper.EstilizarLabel(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(20, 95);
            txtNombre.Width = 260;
            UIHelper.EstilizarTextBox(txtNombre);

            Label lblNumeroIdentidad = new Label();
            lblNumeroIdentidad.Text = "No. Identidad:";
            lblNumeroIdentidad.Location = new Point(20, 140);
            UIHelper.EstilizarLabel(lblNumeroIdentidad);

            txtNumeroIdentidad = new TextBox();
            txtNumeroIdentidad.Location = new Point(20, 165);
            txtNumeroIdentidad.Width = 260;
            UIHelper.EstilizarTextBox(txtNumeroIdentidad);
            txtNumeroIdentidad.KeyPress += TxtNumeroIdentidad_KeyPress;

            Label lblTelefono = new Label();
            lblTelefono.Text = "Teléfono:";
            lblTelefono.Location = new Point(20, 210);
            UIHelper.EstilizarLabel(lblTelefono);

            txtTelefono = new TextBox();
            txtTelefono.Location = new Point(20, 235);
            txtTelefono.Width = 260;
            UIHelper.EstilizarTextBox(txtTelefono);
            txtTelefono.KeyPress += TxtTelefono_KeyPress;

            Label lblDireccion = new Label();
            lblDireccion.Text = "Dirección:";
            lblDireccion.Location = new Point(20, 280);
            UIHelper.EstilizarLabel(lblDireccion);

            txtDireccion = new TextBox();
            txtDireccion.Location = new Point(20, 305);
            txtDireccion.Width = 260;
            txtDireccion.Multiline = true;
            txtDireccion.Height = 60;
            UIHelper.EstilizarTextBox(txtDireccion);

            btnGuardar = new Button();
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.Location = new Point(20, 390);
            btnGuardar.Width = 125;
            UIHelper.EstilizarBotonExito(btnGuardar);
            btnGuardar.Click += BtnGuardar_Click;

            btnLimpiar = new Button();
            btnLimpiar.Text = "🧹 Limpiar";
            btnLimpiar.Location = new Point(155, 390);
            btnLimpiar.Width = 125;
            UIHelper.EstilizarBotonSecundario(btnLimpiar);
            btnLimpiar.Click += (s, e) => LimpiarFormulario();

            btnEliminar = new Button();
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.Location = new Point(20, 440);
            btnEliminar.Width = 260;
            UIHelper.EstilizarBotonDanger(btnEliminar);
            btnEliminar.Click += BtnEliminar_Click;
            btnEliminar.Enabled = false;

            panelIzquierdo.Controls.Add(lblTituloForm);
            panelIzquierdo.Controls.Add(lblNombre);
            panelIzquierdo.Controls.Add(txtNombre);
            panelIzquierdo.Controls.Add(lblNumeroIdentidad);
            panelIzquierdo.Controls.Add(txtNumeroIdentidad);
            panelIzquierdo.Controls.Add(lblTelefono);
            panelIzquierdo.Controls.Add(txtTelefono);
            panelIzquierdo.Controls.Add(lblDireccion);
            panelIzquierdo.Controls.Add(txtDireccion);
            panelIzquierdo.Controls.Add(btnGuardar);
            panelIzquierdo.Controls.Add(btnLimpiar);
            panelIzquierdo.Controls.Add(btnEliminar);

            Panel panelDerecho = new Panel();
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Padding = new Padding(20);

            Panel panelDerechoTop = new Panel();
            panelDerechoTop.Dock = DockStyle.Top;
            panelDerechoTop.Height = 60;
            panelDerechoTop.Padding = new Padding(0, 0, 0, 10);

            Label lblBuscar = new Label();
            lblBuscar.Text = "🔍 Buscar por Nombre o No. Identidad:";
            lblBuscar.Location = new Point(0, 5);
            lblBuscar.AutoSize = true;
            UIHelper.EstilizarLabel(lblBuscar);

            txtBuscar = new TextBox();
            txtBuscar.Location = new Point(0, 30);
            txtBuscar.Width = 350;
            UIHelper.EstilizarTextBox(txtBuscar);
            txtBuscar.TextChanged += TxtBuscar_TextChanged;

            panelDerechoTop.Controls.Add(lblBuscar);
            panelDerechoTop.Controls.Add(txtBuscar);

            dgvClientes = new DataGridView();
            dgvClientes.Dock = DockStyle.Fill;
            UIHelper.EstilizarDataGridView(dgvClientes);
            dgvClientes.CellClick += DgvClientes_CellClick;

            panelDerecho.Controls.Add(dgvClientes);
            panelDerecho.Controls.Add(panelDerechoTop);
            dgvClientes.BringToFront();

            this.Controls.Add(panelDerecho);
            this.Controls.Add(panelIzquierdo);
        }

        private void CargarClientes()
        {
            var clientes = gestorClientes.ObtenerTodos();
            dgvClientes.DataSource = clientes;
            
            if (dgvClientes.Columns.Contains("Id"))
            {
                dgvClientes.Columns["Id"].Visible = false;
            }
            
            if (dgvClientes.Columns.Contains("NumeroIdentidad"))
                dgvClientes.Columns["NumeroIdentidad"].HeaderText = "No. Identidad";
                
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LimpiarFormulario();
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            var query = txtBuscar.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                dgvClientes.DataSource = gestorClientes.ObtenerTodos();
            }
            else
            {
                dgvClientes.DataSource = gestorClientes.BuscarClientes(query);
            }
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtNumeroIdentidad.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            clienteSeleccionadoId = 0;
            btnEliminar.Enabled = false;
        }

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvClientes.Rows[e.RowIndex];
                clienteSeleccionadoId = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtNumeroIdentidad.Text = row.Cells["NumeroIdentidad"].Value?.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                txtDireccion.Text = row.Cells["Direccion"].Value?.ToString();
                
                btnEliminar.Enabled = true;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || 
                string.IsNullOrWhiteSpace(txtNumeroIdentidad.Text))
            {
                MessageBox.Show("Por favor complete al menos el nombre y número de identidad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = new Cliente
            {
                Id = clienteSeleccionadoId,
                Nombre = txtNombre.Text.Trim(),
                NumeroIdentidad = txtNumeroIdentidad.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };

            try
            {
                if (clienteSeleccionadoId == 0)
                {
                    gestorClientes.AgregarCliente(cliente);
                    MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    gestorClientes.ActualizarCliente(cliente);
                    MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoId > 0)
            {
                var result = MessageBox.Show("¿Está seguro de que desea eliminar este cliente?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        gestorClientes.EliminarCliente(clienteSeleccionadoId);
                        MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarClientes();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar el cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void TxtNumeroIdentidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números y teclas de control (como retroceso)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números, teclas de control (como retroceso) y el signo '+'
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '+')
            {
                e.Handled = true;
            }
        }
    }
}
