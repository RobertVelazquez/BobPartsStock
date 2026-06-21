using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class MovimientosForm : Form
    {
        private GestorInventario gestor;
        private User usuarioLogueado;

        // Controles de Pestañas
        private TabControl tabControl;
        private TabPage tabRegistrar;
        private TabPage tabHistorial;

        // Controles de Pestaña "Registrar Ajuste"
        private TextBox txtBuscarProducto;
        private ComboBox cbProductos;
        private Label lblStockActual;
        private ComboBox cbTipo;
        private NumericUpDown numCantidad;
        private ComboBox cbMotivo;
        private TextBox txtUsuario;
        private Button btnGuardar;
        private Button btnLimpiar;

        // Controles de Pestaña "Historial de Ajustes"
        private TextBox txtFiltroHistorial;
        private DataGridView dgvHistorial;
        private Button btnExportarExcel;
        private Button btnExportarPDF;

        // Cache de productos para filtrado en memoria
        private List<Producto> todosLosProductos;

        public MovimientosForm(GestorInventario gestor, User usuarioLogueado)
        {
            this.gestor = gestor;
            this.usuarioLogueado = usuarioLogueado;
            InitializeComponent();
            CargarProductos();
            CargarHistorial();
        }

        private void InitializeComponent()
        {
            this.Text = "🔄 Movimientos de Stock - BobPartsStock";
            this.Size = new System.Drawing.Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // 1. Panel de Encabezado Principal
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "🔄 Ajustes y Movimientos de Stock",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            panelEncabezado.Controls.Add(lblEncabezado);
            this.Controls.Add(panelEncabezado);

            // 2. TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = UIHelper.Fuentes.NormalBold
            };

            tabRegistrar = new TabPage("📝 Registrar Ajuste") { BackColor = UIHelper.Colores.ColorFondo };
            tabHistorial = new TabPage("📜 Historial de Ajustes") { BackColor = UIHelper.Colores.ColorFondo };

            tabControl.TabPages.Add(tabRegistrar);
            tabControl.TabPages.Add(tabHistorial);
            this.Controls.Add(tabControl);

            // Asegurar que el encabezado está arriba y el TabControl abajo
            panelEncabezado.SendToBack();
            tabControl.BringToFront();

            // ==========================================
            // PESTAÑA 1: REGISTRAR AJUSTE
            // ==========================================
            Panel panelForm = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30),
                AutoScroll = true
            };
            tabRegistrar.Controls.Add(panelForm);

            Label lblTituloForm = new Label
            {
                Text = "Registrar nuevo ajuste de inventario",
                Font = UIHelper.Fuentes.Titulo,
                ForeColor = UIHelper.Colores.ColorPrimarioOscuro,
                Location = new Point(30, 20),
                AutoSize = true
            };
            panelForm.Controls.Add(lblTituloForm);

            // Fila 1: Buscar Producto
            Label lblBuscar = new Label
            {
                Text = "🔎 Buscar Producto (Código/Nombre):",
                Location = new Point(30, 73),
                Size = new Size(240, 20),
                Font = UIHelper.Fuentes.NormalBold
            };
            txtBuscarProducto = new TextBox
            {
                Location = new Point(280, 70),
                Width = 400
            };
            UIHelper.EstilizarTextBox(txtBuscarProducto);
            txtBuscarProducto.TextChanged += (s, e) => FiltrarProductos();

            // Fila 2: Producto Seleccionado
            Label lblProd = new Label
            {
                Text = "📦 Producto Seleccionado:",
                Location = new Point(30, 118),
                Size = new Size(240, 20),
                Font = UIHelper.Fuentes.NormalBold
            };
            cbProductos = new ComboBox
            {
                Location = new Point(280, 115),
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UIHelper.EstilizarComboBox(cbProductos);
            cbProductos.SelectedIndexChanged += CbProductos_SelectedIndexChanged;

            lblStockActual = new Label
            {
                Text = "Stock Actual: —",
                Location = new Point(690, 118),
                AutoSize = true,
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTextoClaro
            };

            // Fila 3: Tipo de Movimiento
            Label lblTipo = new Label
            {
                Text = "🔄 Tipo de Movimiento:",
                Location = new Point(30, 163),
                Size = new Size(240, 20),
                Font = UIHelper.Fuentes.NormalBold
            };
            cbTipo = new ComboBox
            {
                Location = new Point(280, 160),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UIHelper.EstilizarComboBox(cbTipo);
            cbTipo.Items.AddRange(new string[] { "Entrada", "Salida" });
            cbTipo.SelectedIndex = 0;

            // Fila 4: Cantidad a Ajustar
            Label lblCant = new Label
            {
                Text = "🔢 Cantidad a Ajustar:",
                Location = new Point(30, 208),
                Size = new Size(240, 20),
                Font = UIHelper.Fuentes.NormalBold
            };
            numCantidad = new NumericUpDown
            {
                Location = new Point(280, 205),
                Width = 120,
                Minimum = 1,
                Maximum = 1000000,
                Value = 1,
                Font = UIHelper.Fuentes.Normal
            };

            // Fila 5: Motivo del Ajuste
            Label lblMotivo = new Label
            {
                Text = "📝 Motivo del Ajuste:",
                Location = new Point(30, 253),
                Size = new Size(240, 20),
                Font = UIHelper.Fuentes.NormalBold
            };
            cbMotivo = new ComboBox
            {
                Location = new Point(280, 250),
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            UIHelper.EstilizarComboBox(cbMotivo);
            cbMotivo.Items.AddRange(new string[] {
                "Ingreso de mercadería",
                "Devolución de cliente",
                "Devolución a proveedor",
                "Ajuste por inventario físico",
                "Merma / Rotura",
                "Pérdida / Robo"
            });
            cbMotivo.SelectedIndex = 0;

            // Fila 6: Usuario Auditor
            Label lblUser = new Label
            {
                Text = "👤 Usuario Auditor:",
                Location = new Point(30, 298),
                Size = new Size(240, 20),
                Font = UIHelper.Fuentes.NormalBold
            };
            txtUsuario = new TextBox
            {
                Location = new Point(280, 295),
                Width = 200,
                ReadOnly = true,
                Text = usuarioLogueado?.Username ?? "admin"
            };
            UIHelper.EstilizarTextBox(txtUsuario);

            // Fila 7: Botones de Acción
            btnGuardar = new Button
            {
                Text = "💾 Guardar Movimiento",
                Location = new Point(280, 350),
                Width = 180,
                Height = 35
            };
            UIHelper.EstilizarBotonPrimario(btnGuardar);
            btnGuardar.Click += BtnGuardar_Click;

            btnLimpiar = new Button
            {
                Text = "🧹 Limpiar Campos",
                Location = new Point(470, 350),
                Width = 160,
                Height = 35
            };
            UIHelper.EstilizarBotonSecundario(btnLimpiar);
            btnLimpiar.Click += (s, e) => LimpiarFormulario();

            panelForm.Controls.Add(lblBuscar);
            panelForm.Controls.Add(txtBuscarProducto);
            panelForm.Controls.Add(lblProd);
            panelForm.Controls.Add(cbProductos);
            panelForm.Controls.Add(lblStockActual);
            panelForm.Controls.Add(lblTipo);
            panelForm.Controls.Add(cbTipo);
            panelForm.Controls.Add(lblCant);
            panelForm.Controls.Add(numCantidad);
            panelForm.Controls.Add(lblMotivo);
            panelForm.Controls.Add(cbMotivo);
            panelForm.Controls.Add(lblUser);
            panelForm.Controls.Add(txtUsuario);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnLimpiar);

            // ==========================================
            // PESTAÑA 2: HISTORIAL DE AJUSTES
            // ==========================================
            Panel panelToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = UIHelper.Colores.ColorFondoSecundario,
                Padding = new Padding(15, 10, 15, 10)
            };
            tabHistorial.Controls.Add(panelToolbar);

            Label lblFiltroHistorial = new Label
            {
                Text = "🔎 Filtrar por producto:",
                Location = new Point(15, 20),
                AutoSize = true,
                Font = UIHelper.Fuentes.NormalBold
            };

            txtFiltroHistorial = new TextBox
            {
                Location = new Point(180, 15),
                Width = 250
            };
            UIHelper.EstilizarTextBox(txtFiltroHistorial);
            txtFiltroHistorial.TextChanged += (s, e) => CargarHistorial();

            btnExportarExcel = new Button
            {
                Text = "📊 Exportar Excel",
                Location = new Point(450, 15),
                Width = 140,
                Height = 30
            };
            UIHelper.EstilizarBotonExito(btnExportarExcel);
            btnExportarExcel.Click += (s, e) => ReporteHelper.ExportarExcel(dgvHistorial, "Historial de Ajustes de Stock");

            btnExportarPDF = new Button
            {
                Text = "📄 Exportar PDF",
                Location = new Point(600, 15),
                Width = 130,
                Height = 30
            };
            btnExportarPDF.BackColor = Color.FromArgb(211, 47, 47);
            btnExportarPDF.ForeColor = Color.White;
            btnExportarPDF.FlatStyle = FlatStyle.Flat;
            btnExportarPDF.FlatAppearance.BorderSize = 0;
            btnExportarPDF.Cursor = Cursors.Hand;
            btnExportarPDF.Click += (s, e) => ReporteHelper.ExportarPDF(dgvHistorial, "Historial de Ajustes de Stock");

            panelToolbar.Controls.Add(lblFiltroHistorial);
            panelToolbar.Controls.Add(txtFiltroHistorial);
            panelToolbar.Controls.Add(btnExportarExcel);
            panelToolbar.Controls.Add(btnExportarPDF);

            // DataGridView de Historial
            dgvHistorial = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                ReadOnly = true
            };
            UIHelper.EstilizarDataGridView(dgvHistorial);

            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Producto", DataPropertyName = "ProductoNombre", Width = 250 });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tipo", DataPropertyName = "Tipo", Name = "ColTipo", Width = 90 });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = "Cantidad", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Motivo", DataPropertyName = "Motivo", Width = 200 });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Usuario Auditor", DataPropertyName = "UsuarioNombre", Width = 130 });

            dgvHistorial.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var colName = dgvHistorial.Columns[e.ColumnIndex].Name;
                if (colName == "ColTipo")
                {
                    string val = e.Value?.ToString();
                    if (val == "Entrada")
                    {
                        e.CellStyle.ForeColor = UIHelper.Colores.ColorExito;
                        e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
                    }
                    else if (val == "Salida")
                    {
                        e.CellStyle.ForeColor = UIHelper.Colores.ColorError;
                        e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
                    }
                }
            };

            tabHistorial.Controls.Add(dgvHistorial);
            panelToolbar.SendToBack();
            dgvHistorial.BringToFront();
        }

        private void CargarProductos()
        {
            todosLosProductos = gestor.ObtenerTodos();
            FiltrarProductos();
        }

        private void FiltrarProductos()
        {
            string filtro = txtBuscarProducto?.Text?.ToLower() ?? "";
            var productosFiltrados = todosLosProductos ?? new List<Producto>();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                productosFiltrados = productosFiltrados.Where(p =>
                    p.Nombre.ToLower().Contains(filtro) ||
                    p.Codigo.ToLower().Contains(filtro) ||
                    p.Id.ToString().Contains(filtro)).ToList();
            }

            var idSeleccionado = cbProductos.SelectedValue;

            cbProductos.DataSource = productosFiltrados;
            cbProductos.DisplayMember = "Nombre";
            cbProductos.ValueMember = "Id";

            if (idSeleccionado != null && productosFiltrados.Any(p => p.Id == (int)idSeleccionado))
            {
                cbProductos.SelectedValue = idSeleccionado;
            }
            else if (productosFiltrados.Count > 0)
            {
                cbProductos.SelectedIndex = 0;
            }
            else
            {
                cbProductos.SelectedIndex = -1;
                lblStockActual.Text = "Stock Actual: —";
            }
        }

        private void CbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProductos.SelectedValue is int productoId)
            {
                var prod = todosLosProductos.FirstOrDefault(p => p.Id == productoId);
                if (prod != null)
                {
                    lblStockActual.Text = $"Stock Actual: {prod.Cantidad}";
                    return;
                }
            }
            lblStockActual.Text = "Stock Actual: —";
        }

        private void LimpiarFormulario()
        {
            txtBuscarProducto.Text = "";
            if (cbProductos.Items.Count > 0) cbProductos.SelectedIndex = 0;
            cbTipo.SelectedIndex = 0;
            numCantidad.Value = 1;
            cbMotivo.SelectedIndex = 0;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (cbProductos.SelectedIndex == -1 || !(cbProductos.SelectedValue is int productoId))
            {
                MessageBox.Show("⚠️ Por favor, seleccione un producto válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = todosLosProductos.FirstOrDefault(p => p.Id == productoId);
            if (producto == null)
            {
                MessageBox.Show("⚠️ El producto seleccionado no existe.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = cbTipo.SelectedItem?.ToString();
            int cantidad = (int)numCantidad.Value;
            string motivo = cbMotivo.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(tipo) || string.IsNullOrWhiteSpace(motivo))
            {
                MessageBox.Show("⚠️ Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar stock si es salida
            if (tipo == "Salida" && producto.Cantidad < cantidad)
            {
                MessageBox.Show($"❌ Stock insuficiente para realizar esta salida.\nStock disponible: {producto.Cantidad}\nCantidad solicitada: {cantidad}", "Error de Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show($"¿Confirmar registro de {tipo} por {cantidad} unidades para '{producto.Nombre}'?", "Confirmar Ajuste", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var mov = new MovimientoInventario
                {
                    ProductoId = producto.Id,
                    Tipo = tipo,
                    Cantidad = cantidad,
                    Motivo = motivo,
                    UsuarioNombre = usuarioLogueado?.Username ?? "admin",
                    Fecha = DateTime.Now
                };

                gestor.RegistrarMovimiento(mov);

                MessageBox.Show("✅ Movimiento registrado con éxito y stock actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar datos
                CargarProductos();
                CargarHistorial();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al guardar el movimiento:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarHistorial()
        {
            try
            {
                var movimientos = gestor.ObtenerMovimientos();
                string filtro = txtFiltroHistorial?.Text?.ToLower() ?? "";

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    movimientos = movimientos.Where(m =>
                        m.ProductoNombre.ToLower().Contains(filtro) ||
                        m.Motivo.ToLower().Contains(filtro) ||
                        m.UsuarioNombre.ToLower().Contains(filtro)).ToList();
                }

                dgvHistorial.DataSource = movimientos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al cargar historial de movimientos:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
