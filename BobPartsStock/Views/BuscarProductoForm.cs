using System;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class BuscarProductoForm : Form
    {
        private GestorInventario gestor;
        private DataGridView dgvProductos;

        public BuscarProductoForm(GestorInventario gestor)
        {
            this.gestor = gestor;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "🔍 Buscar Productos - BobPartsStock";
            this.Size = new System.Drawing.Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "🔍 Buscar Productos",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // Panel de búsqueda
            Panel panelBusqueda = new Panel();
            panelBusqueda.Dock = DockStyle.Top;
            panelBusqueda.Height = 70;
            panelBusqueda.BackColor = UIHelper.Colores.ColorFondoSecundario;
            panelBusqueda.Padding = new Padding(20);

            Label lblBuscar = new Label 
            { 
                Text = "🔎 Buscar por nombre:", 
                Location = new System.Drawing.Point(20, 15), 
                AutoSize = true,
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto
            };

            TextBox txtBuscar = new TextBox 
            { 
                Location = new System.Drawing.Point(200, 12), 
                Width = 400, 
                Height = 32
            };
            UIHelper.EstilizarTextBox(txtBuscar);

            Button btnBuscar = new Button 
            { 
                Text = "🔍 Buscar", 
                Location = new System.Drawing.Point(610, 12), 
                Width = 100, 
                Height = 32
            };
            UIHelper.EstilizarBotonPrimario(btnBuscar);
            btnBuscar.Click += (s, e) =>
            {
                string termino = txtBuscar.Text;
                if (string.IsNullOrWhiteSpace(termino))
                {
                    MessageBox.Show("⚠️ Ingresa un término de búsqueda", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resultados = gestor.BuscarPorNombre(termino);
                dgvProductos.DataSource = resultados;

                if (resultados.Count == 0)
                {
                    MessageBox.Show($"❌ No se encontraron productos con '{termino}'", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            panelBusqueda.Controls.Add(lblBuscar);
            panelBusqueda.Controls.Add(txtBuscar);
            panelBusqueda.Controls.Add(btnBuscar);

            // Crear DataGridView
            dgvProductos = new DataGridView();
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.ReadOnly = true;

            UIHelper.EstilizarDataGridView(dgvProductos);

            // Columnas
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código", DataPropertyName = "Codigo", Width = 100 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 300 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Categoría", DataPropertyName = "Categoria", Width = 150 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = "Cantidad", Width = 100 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = "Precio", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C0" } });

            this.Controls.Add(dgvProductos);
            this.Controls.Add(panelBusqueda);
            this.Controls.Add(panelEncabezado);
        }
    }
}
