using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class ProductosForm : Form
    {
        private GestorInventario gestor;
        private DataGridView dgvProductos;
        private TextBox txtBuscar;
        private List<Producto> todosLosProductos;
        private User usuarioLogueado;

        public ProductosForm(GestorInventario gestor, User usuarioLogueado)
        {
            this.gestor = gestor;
            this.usuarioLogueado = usuarioLogueado;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📦 Gestión de Productos - BobPartsStock";
            this.Size = new System.Drawing.Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            panelEncabezado.Width = this.Width; // Fix para anclaje correcto de controles a la derecha

            Label lblEncabezado = new Label
            {
                Text = "📦 Gestión de Productos",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            Label lblBuscar = new Label
            {
                Text = "🔍 Buscar:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(740, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            
            txtBuscar = new TextBox
            {
                Width = 250,
                Location = new System.Drawing.Point(820, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            UIHelper.EstilizarTextBox(txtBuscar);
            txtBuscar.TextChanged += (s, e) => FiltrarProductos();

            panelEncabezado.Controls.Add(lblBuscar);
            panelEncabezado.Controls.Add(txtBuscar);

            // Crear DataGridView
            dgvProductos = new DataGridView();
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.ReadOnly = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            UIHelper.EstilizarDataGridView(dgvProductos);
            dgvProductos.CellContentClick += DgvProductos_CellContentClick;

            // IMPORTANTE: UIHelper.EstilizarDataGridView pone ReadOnly=true en el grid completo.
            // Restablecemos a false para que el checkbox sea interactivo.
            dgvProductos.ReadOnly = false;

            // Columnas
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "Id",
                HeaderText = "ID", 
                DataPropertyName = "Id", 
                Width = 50,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Código", 
                DataPropertyName = "Codigo", 
                Width = 100,
                ReadOnly = true
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Nombre", 
                DataPropertyName = "Nombre", 
                Width = 250,
                ReadOnly = true
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Categoría", 
                DataPropertyName = "Categoria", 
                Width = 150,
                ReadOnly = true
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Cantidad", 
                DataPropertyName = "Cantidad", 
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Precio", 
                DataPropertyName = "Precio", 
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText       = "Costo",
                DataPropertyName = "PrecioCosto",
                Name             = "PrecioCostoCol",
                Width            = 95,
                ReadOnly         = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText       = "Margen %",
                DataPropertyName = "Margen",
                Name             = "MargenCol",
                Width            = 80,
                ReadOnly         = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvProductos.CellFormatting += DgvProductos_CellFormatting;

            DataGridViewCheckBoxColumn colSeleccionar = new DataGridViewCheckBoxColumn();
            colSeleccionar.Name      = "Seleccionar";
            colSeleccionar.HeaderText = "☑ Sel.";
            colSeleccionar.Width      = 60;
            colSeleccionar.ReadOnly   = false;
            colSeleccionar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProductos.Columns.Add(colSeleccionar);

            bool esAdmin = usuarioLogueado.Role == "Administrador";
            dgvProductos.Columns["PrecioCostoCol"].Visible = esAdmin;
            dgvProductos.Columns["MargenCol"].Visible = esAdmin;

            Panel panelBotones = UIHelper.CrearPanelBotones();

            Button btnAgregar = new Button();
            btnAgregar.Text = "➕ Agregar";
            btnAgregar.Location = new System.Drawing.Point(15, 12);
            btnAgregar.Width = 110;
            UIHelper.EstilizarBotonPrimario(btnAgregar);
            btnAgregar.Click += (s, e) => AgregarProducto();

            Button btnEditar = new Button();
            btnEditar.Text = "✏️ Editar";
            btnEditar.Location = new System.Drawing.Point(135, 12);
            btnEditar.Width = 110;
            UIHelper.EstilizarBotonSecundario(btnEditar);
            btnEditar.Click += (s, e) => EditarProductoSeleccionado();

            Button btnEliminar = new Button();
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.Location = new System.Drawing.Point(255, 12);
            btnEliminar.Width = 110;
            UIHelper.EstilizarBotonDanger(btnEliminar);
            btnEliminar.Click += (s, e) => EliminarProductoSeleccionado();

            Button btnCarrito = new Button();
            btnCarrito.Text = "🛒 Agregar al Carrito";
            btnCarrito.Location = new System.Drawing.Point(375, 12);
            btnCarrito.Width = 170;
            UIHelper.EstilizarBotonPrimario(btnCarrito);
            btnCarrito.BackColor = System.Drawing.Color.FromArgb(22, 160, 133); // verde teal
            btnCarrito.Click += (s, e) => AgregarSeleccionadosAlCarrito();

            Button btnExportXls = new Button();
            btnExportXls.Text = "📊 Excel";
            btnExportXls.Location = new System.Drawing.Point(555, 12);
            btnExportXls.Width = 100;
            UIHelper.EstilizarBotonExito(btnExportXls);
            btnExportXls.Click += (s, e) => ReporteHelper.ExportarExcel(dgvProductos, "Listado de Productos");

            Button btnExportPdf = new Button();
            btnExportPdf.Text = "📄 PDF";
            btnExportPdf.Location = new System.Drawing.Point(665, 12);
            btnExportPdf.Width = 90;
            btnExportPdf.Height = 32;
            btnExportPdf.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            btnExportPdf.ForeColor = System.Drawing.Color.White;
            btnExportPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportPdf.FlatAppearance.BorderSize = 0;
            btnExportPdf.Cursor = Cursors.Hand;
            btnExportPdf.Click += (s, e) => ReporteHelper.ExportarPDF(dgvProductos, "Listado de Productos");

            this.Controls.Add(dgvProductos);

            if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Repositor")
            {
                panelBotones.Controls.Clear();
                var botones = new List<Button> { btnAgregar, btnEditar };
                if (usuarioLogueado.Role == "Administrador")
                {
                    botones.Add(btnEliminar);
                }
                botones.Add(btnCarrito);
                botones.Add(btnExportXls);
                botones.Add(btnExportPdf);

                int currentX = 15;
                foreach (var btn in botones)
                {
                    btn.Location = new System.Drawing.Point(currentX, 12);
                    panelBotones.Controls.Add(btn);
                    currentX += btn.Width + 10;
                }
                this.Controls.Add(panelBotones);
            }
            else
            {
                // No-admin: solo botón carrito
                Panel panelSoloCarrito = UIHelper.CrearPanelBotones();
                Button btnCarritoVendedor = new Button();
                btnCarritoVendedor.Text = "🛒 Agregar al Carrito";
                btnCarritoVendedor.Location = new System.Drawing.Point(15, 12);
                btnCarritoVendedor.Width = 170;
                UIHelper.EstilizarBotonPrimario(btnCarritoVendedor);
                btnCarritoVendedor.BackColor = System.Drawing.Color.FromArgb(22, 160, 133);
                btnCarritoVendedor.Click += (s, e) => AgregarSeleccionadosAlCarrito();
                panelSoloCarrito.Controls.Add(btnCarritoVendedor);
                this.Controls.Add(panelSoloCarrito);
            }

            this.Controls.Add(panelEncabezado);

            this.Load += (s, e) => CargarProductos();
        }

        private void CargarProductos()
        {
            todosLosProductos = gestor.ObtenerTodos();
            FiltrarProductos();
        }

        private void DgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Commit checkbox changes immediately on click
            if (e.RowIndex >= 0 && dgvProductos.Columns[e.ColumnIndex].Name == "Seleccionar")
            {
                dgvProductos.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var col = dgvProductos.Columns[e.ColumnIndex];

            if (col.Name == "MargenCol" && dgvProductos.Rows[e.RowIndex].DataBoundItem is Producto p)
            {
                if (p.PrecioCosto <= 0)
                {
                    e.Value             = "—";
                    e.FormattingApplied = true;
                    e.CellStyle.ForeColor = UIHelper.Colores.ColorTextoClaro;
                    return;
                }
                e.Value             = $"{p.Margen:0.0} %";
                e.FormattingApplied = true;
                // Coloreado: verde >=20%, naranja 10-19%, rojo <10%
                if (p.Margen >= 20m)
                    e.CellStyle.ForeColor = UIHelper.Colores.ColorExito;
                else if (p.Margen >= 10m)
                    e.CellStyle.ForeColor = UIHelper.Colores.ColorAdvertencia;
                else
                    e.CellStyle.ForeColor = UIHelper.Colores.ColorError;
                e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
            }
            else if (col.Name == "PrecioCostoCol" && dgvProductos.Rows[e.RowIndex].DataBoundItem is Producto p2)
            {
                if (p2.PrecioCosto <= 0)
                {
                    e.Value             = "—";
                    e.FormattingApplied = true;
                    e.CellStyle.ForeColor = UIHelper.Colores.ColorTextoClaro;
                }
            }
        }

        private void AgregarSeleccionadosAlCarrito()
        {
            var productosSeleccionados = new List<Producto>();

            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                var celda = fila.Cells["Seleccionar"];
                bool marcado = celda.Value != null && (bool)celda.Value;
                if (marcado)
                {
                    int id = (int)fila.Cells["Id"].Value;
                    Producto producto = gestor.ObtenerPorId(id);
                    if (producto != null && producto.Cantidad > 0)
                    {
                        productosSeleccionados.Add(producto);
                    }
                }
            }

            if (productosSeleccionados.Count == 0)
            {
                MessageBox.Show("Marca al menos un producto con el checkbox para agregar al carrito.",
                    "⚠️ Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
            if (mainForm != null)
            {
                mainForm.AbrirFormulario(new NuevaVentaForm(gestor, productosSeleccionados, usuarioLogueado));
            }
            else
            {
                new NuevaVentaForm(gestor, productosSeleccionados, usuarioLogueado).ShowDialog();
            }
        }

        private void FiltrarProductos()
        {
            if (todosLosProductos == null) return;

            string filtro = txtBuscar.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                dgvProductos.DataSource = todosLosProductos;
            }
            else
            {
                var filtrados = todosLosProductos.Where(p => 
                    (p.Nombre != null && p.Nombre.ToLower().Contains(filtro)) ||
                    (p.Categoria != null && p.Categoria.ToLower().Contains(filtro)) ||
                    (p.Codigo != null && p.Codigo.ToLower().Contains(filtro))
                ).ToList();
                dgvProductos.DataSource = filtrados;
            }
        }

        private void EditarProductoSeleccionado()
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                int id = (int)dgvProductos.SelectedRows[0].Cells["Id"].Value;
                Producto producto = gestor.ObtenerPorId(id);
                if (producto != null)
                {
                    EditarProductoForm form = new EditarProductoForm(gestor, producto);
                    form.ShowDialog();
                    CargarProductos();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para editar", "⚠️ Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EliminarProductoSeleccionado()
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                int id = (int)dgvProductos.SelectedRows[0].Cells["Id"].Value;
                if (MessageBox.Show("¿Estás seguro de que deseas eliminar este producto?", "🗑️ Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    gestor.EliminarProducto(id);
                    CargarProductos();
                    MessageBox.Show("Producto eliminado correctamente ✅", "✅ Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto para eliminar", "⚠️ Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AgregarProducto()
        {
            EditarProductoForm form = new EditarProductoForm(gestor);
            form.ShowDialog();
            CargarProductos();
        }
    }
}
