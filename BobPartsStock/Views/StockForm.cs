using System;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class StockForm : Form
    {
        private GestorInventario gestor;
        private DataGridView dgvStock;

        public StockForm(GestorInventario gestor)
        {
            this.gestor = gestor;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📊 Stock Total - BobPartsStock";
            this.Size = new System.Drawing.Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "📊 Stock Total del Inventario",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // Panel de información principal
            Panel panelInfo = UIHelper.CrearPanelInfo();
            panelInfo.Height = 90;

            int totalProductos = gestor.ObtenerCantidadTotalProductos();
            decimal valorTotal = gestor.ObtenerValorTotalInventario();
            int cantidadTipos = gestor.ObtenerTodos().Count;

            // Info 1: Cantidad Total
            Label lblTotalLabel = new Label
            {
                Text = "📦 Cantidad Total en Stock:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 15)
            };

            Label lblTotal = new Label
            {
                Text = $"{totalProductos} unidades",
                Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorPrimario,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 38)
            };

            // Info 2: Valor Total
            Label lblValorLabel = new Label
            {
                Text = "💰 Valor Total del Inventario:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                AutoSize = true,
                Location = new System.Drawing.Point(400, 15)
            };

            Label lblValor = new Label
            {
                Text = UIHelper.FormatearGuarani(valorTotal),
                Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorExito,
                AutoSize = true,
                Location = new System.Drawing.Point(400, 38)
            };

            // Info 3: Tipos
            Label lblTiposLabel = new Label
            {
                Text = "📋 Tipos de Productos:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                AutoSize = true,
                Location = new System.Drawing.Point(750, 15)
            };

            Label lblTipos = new Label
            {
                Text = $"{cantidadTipos} productos",
                Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorAdvertencia,
                AutoSize = true,
                Location = new System.Drawing.Point(750, 38)
            };

            panelInfo.Controls.Add(lblTotalLabel);
            panelInfo.Controls.Add(lblTotal);
            panelInfo.Controls.Add(lblValorLabel);
            panelInfo.Controls.Add(lblValor);
            panelInfo.Controls.Add(lblTiposLabel);
            panelInfo.Controls.Add(lblTipos);

            // Crear DataGridView
            dgvStock = new DataGridView();
            dgvStock.Dock = DockStyle.Fill;
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AutoGenerateColumns = false;
            dgvStock.ReadOnly = true;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            UIHelper.EstilizarDataGridView(dgvStock);

            // Columnas
            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "ID", 
                DataPropertyName = "Id", 
                Width = 50,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Código", 
                DataPropertyName = "Codigo", 
                Width = 100 
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Nombre del Producto", 
                DataPropertyName = "Nombre", 
                Width = 250 
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Categoría", 
                DataPropertyName = "Categoria", 
                Width = 150 
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Cantidad", 
                DataPropertyName = "Cantidad", 
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Precio Unitario", 
                DataPropertyName = "Precio", 
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Format = "C0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Valor Total", 
                DataPropertyName = "ValorTotal",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Format = "C0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            // Panel contenedor para organizar los controles
            Panel panelContenedor = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            // Agregar controles en orden (encabezado, info, tabla)
            panelEncabezado.Dock = DockStyle.Top;
            panelInfo.Dock = DockStyle.Top;
            dgvStock.Dock = DockStyle.Fill;

            // ── Toolbar de exportación ────────────────────────────────────────
            Panel panelToolbar = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 46,
                BackColor = UIHelper.Colores.ColorFondoSecundario,
                Padding   = new Padding(12, 7, 12, 7)
            };

            Button btnXls = new Button { Text = "📊 Exportar Excel", Location = new System.Drawing.Point(12, 8), Width = 150, Height = 30 };
            UIHelper.EstilizarBotonExito(btnXls);
            btnXls.Click += (s, e) => ReporteHelper.ExportarExcel(dgvStock, "Stock Total de Inventario");

            Button btnPdf = new Button { Text = "📄 Exportar PDF", Location = new System.Drawing.Point(172, 8), Width = 145, Height = 30 };
            btnPdf.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            btnPdf.ForeColor = System.Drawing.Color.White;
            btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.Cursor = Cursors.Hand;
            btnPdf.Click += (s, e) => ReporteHelper.ExportarPDF(dgvStock, "Stock Total de Inventario");

            panelToolbar.Controls.Add(btnXls);
            panelToolbar.Controls.Add(btnPdf);

            panelContenedor.Controls.Add(dgvStock);
            panelContenedor.Controls.Add(panelToolbar);
            panelContenedor.Controls.Add(panelInfo);
            panelContenedor.Controls.Add(panelEncabezado);

            this.Controls.Add(panelContenedor);

            this.Load += (s, e) => CargarStock();
        }

        private void CargarStock()
        {
            var productos = gestor.ObtenerTodos();

            // Crear una lista con el valor total de cada producto
            var productosConValor = new System.Collections.Generic.List<object>();
            foreach (var prod in productos)
            {
                productosConValor.Add(new
                {
                    prod.Id,
                    prod.Codigo,
                    prod.Nombre,
                    prod.Categoria,
                    prod.Cantidad,
                    prod.Precio,
                    ValorTotal = prod.Precio * prod.Cantidad
                });
            }

            dgvStock.DataSource = productosConValor;
        }
    }
}
