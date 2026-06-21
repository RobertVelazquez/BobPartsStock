using System;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class ReporteCategoriaForm : Form
    {
        private GestorInventario gestor;
        private DataGridView dgvProductos;
        private ComboBox cbCategoria;

        public ReporteCategoriaForm(GestorInventario gestor)
        {
            this.gestor = gestor;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📑 Reporte por Categoría - BobPartsStock";
            this.Size = new System.Drawing.Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "📑 Reporte por Categoría",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // Panel de filtro
            Panel panelFiltro = new Panel();
            panelFiltro.Dock = DockStyle.Top;
            panelFiltro.Height = 70;
            panelFiltro.BackColor = UIHelper.Colores.ColorFondoSecundario;
            panelFiltro.Padding = new Padding(20);

            Label lblCategoria = new Label 
            { 
                Text = "🏷️ Selecciona Categoría:", 
                Location = new System.Drawing.Point(20, 15), 
                AutoSize = true,
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto
            };

            cbCategoria = new ComboBox 
            { 
                Location = new System.Drawing.Point(210, 12), 
                Width = 300, 
                DropDownStyle = ComboBoxStyle.DropDownList,
                Height = 32
            };
            UIHelper.EstilizarComboBox(cbCategoria);

            Button btnFiltrar = new Button 
            { 
                Text = "🔍 Filtrar", 
                Location = new System.Drawing.Point(520, 12), 
                Width = 100, 
                Height = 32
            };
            UIHelper.EstilizarBotonPrimario(btnFiltrar);
            btnFiltrar.Click += (s, e) => FiltrarPorCategoria();

            // Llenar categorías
            var categorias = gestor.ObtenerCategorias();
            cbCategoria.Items.AddRange(categorias.ToArray());
            if (cbCategoria.Items.Count > 0)
            {
                cbCategoria.SelectedIndex = 0;
            }

            Button btnXls = new Button
            {
                Text     = "📊 Excel",
                Location = new System.Drawing.Point(630, 12),
                Width    = 100,
                Height   = 32
            };
            UIHelper.EstilizarBotonExito(btnXls);
            btnXls.Click += (s, e) => ReporteHelper.ExportarExcel(dgvProductos, $"Categoría - {cbCategoria.SelectedItem}");

            Button btnPdf = new Button
            {
                Text      = "📄 PDF",
                Location  = new System.Drawing.Point(740, 12),
                Width     = 90,
                Height    = 32,
                BackColor = System.Drawing.Color.FromArgb(211, 47, 47),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.Click += (s, e) => ReporteHelper.ExportarPDF(dgvProductos, $"Categoría - {cbCategoria.SelectedItem}");

            panelFiltro.Controls.Add(lblCategoria);
            panelFiltro.Controls.Add(cbCategoria);
            panelFiltro.Controls.Add(btnFiltrar);
            panelFiltro.Controls.Add(btnXls);
            panelFiltro.Controls.Add(btnPdf);

            // Crear DataGridView
            dgvProductos = new DataGridView();
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.ReadOnly = true;

            UIHelper.EstilizarDataGridView(dgvProductos);

            // Columnas
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID",              DataPropertyName = "Id",                Width = 45  });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre",          DataPropertyName = "Nombre",            Width = 230 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código",          DataPropertyName = "Codigo",            Width = 90  });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cant.",           DataPropertyName = "Cantidad",          Width = 60, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio Venta",    DataPropertyName = "Precio",            Width = 105, DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo",           DataPropertyName = "PrecioCosto",        Name = "CostoCol",     Width = 95,  DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Margen %",        DataPropertyName = "Margen",             Name = "MargenCol",    Width = 75,  DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ganancia Potenc.",DataPropertyName = "GananciaPotencial",  Name = "GananciaCol",  Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });

            dgvProductos.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (!(dgvProductos.Rows[e.RowIndex].DataBoundItem is Producto p)) return;

                var colName = dgvProductos.Columns[e.ColumnIndex].Name;

                if (colName == "MargenCol")
                {
                    if (p.PrecioCosto <= 0) { e.Value = "—"; e.FormattingApplied = true; e.CellStyle.ForeColor = UIHelper.Colores.ColorTextoClaro; return; }
                    e.Value             = $"{p.Margen:0.0} %";
                    e.FormattingApplied = true;
                    e.CellStyle.Font    = UIHelper.Fuentes.NormalBold;
                    e.CellStyle.ForeColor = p.Margen >= 20m ? UIHelper.Colores.ColorExito
                                          : p.Margen >= 10m ? UIHelper.Colores.ColorAdvertencia
                                          : UIHelper.Colores.ColorError;
                }
                else if (colName == "CostoCol" && p.PrecioCosto <= 0)
                {
                    e.Value = "—"; e.FormattingApplied = true; e.CellStyle.ForeColor = UIHelper.Colores.ColorTextoClaro;
                }
                else if (colName == "GananciaCol" && p.PrecioCosto <= 0)
                {
                    e.Value = "—"; e.FormattingApplied = true; e.CellStyle.ForeColor = UIHelper.Colores.ColorTextoClaro;
                }
            };

            this.Controls.Add(dgvProductos);
            this.Controls.Add(panelFiltro);
            this.Controls.Add(panelEncabezado);

            this.Load += (s, e) => FiltrarPorCategoria();
        }

        private void FiltrarPorCategoria()
        {
            if (cbCategoria.SelectedItem != null)
            {
                string categoria = cbCategoria.SelectedItem.ToString();
                var productos = gestor.BuscarPorCategoria(categoria);
                dgvProductos.DataSource = productos;
            }
        }
    }
}
