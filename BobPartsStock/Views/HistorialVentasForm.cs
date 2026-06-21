using System;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;
using System.Linq;
using System.Drawing;

namespace BobPartsStock.Views
{
    public partial class HistorialVentasForm : Form
    {
        private GestorVentas         gestor;
        private GestorConfigEmpresa  gestorCfg;
        private DataGridView dgvVentas;
        private DataGridView dgvDetalles;
        private Label        lblDetallesTitulo;
        private Button       btnReimprimir;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private ComboBox       cbVendedores;
        private Label          lblTotalPeriodo;

        public HistorialVentasForm(GestorVentas gestor)
        {
            this.gestor    = gestor;
            this.gestorCfg = new GestorConfigEmpresa();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📜 Historial de Ventas";
            this.Size = new System.Drawing.Size(1050, 680);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "📜 Historial de Ventas",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // SplitContainer: ventas arriba / productos abajo
            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 330;
            split.Panel1MinSize = 200;
            split.Panel2MinSize = 140;
            split.BackColor = UIHelper.Colores.ColorFondo;

            // ── Panel superior: lista de ventas ──────────────────────────────
            dgvVentas = new DataGridView();
            dgvVentas.Dock = DockStyle.Fill;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AutoGenerateColumns = false;
            dgvVentas.ReadOnly = true;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UIHelper.EstilizarDataGridView(dgvVentas);

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 55,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Fecha y Hora",
                DataPropertyName = "Fecha",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "g" }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "👤 Cliente",
                DataPropertyName = "ClienteNombre",
                Width = 195
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "🧑‍💼 Vendedor",
                DataPropertyName = "VendedorNombre",
                Width = 155
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "💠 Tipo",
                Name       = "TipoComprobante",
                Width      = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "N° Factura",
                Name       = "NumFacturaCol",
                Width      = 120
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Artículos",
                Name       = "CantArticulos",
                Width      = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "💰 Total",
                DataPropertyName = "Total",
                Width      = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvVentas.CellFormatting += DgvVentas_CellFormatting;
            dgvVentas.SelectionChanged += DgvVentas_SelectionChanged;

            split.Panel1.Controls.Add(dgvVentas);

            // ── Panel inferior: detalle de productos ─────────────────────────
            Panel panelDetalles = new Panel();
            panelDetalles.Dock = DockStyle.Fill;
            panelDetalles.BackColor = UIHelper.Colores.ColorFondo;

            lblDetallesTitulo = new Label
            {
                Text = "📦 Selecciona una venta para ver sus productos",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorPrimario,
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(8, 6, 0, 0)
            };

            dgvDetalles = new DataGridView();
            dgvDetalles.Dock = DockStyle.Fill;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.ReadOnly = true;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UIHelper.EstilizarDataGridView(dgvDetalles);

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Producto",
                DataPropertyName = "ProductoNombre",
                Width = 350
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Precio Unitario",
                DataPropertyName = "PrecioUnitario",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Subtotal",
                DataPropertyName = "Subtotal",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            panelDetalles.Controls.Add(dgvDetalles);
            panelDetalles.Controls.Add(lblDetallesTitulo);
            split.Panel2.Controls.Add(panelDetalles);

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
            btnXls.Click += (s, e) => ReporteHelper.ExportarExcel(dgvVentas, "Historial de Ventas");

            Button btnPdf = new Button { Text = "📄 Exportar PDF", Location = new System.Drawing.Point(172, 8), Width = 145, Height = 30 };
            btnPdf.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            btnPdf.ForeColor = System.Drawing.Color.White;
            btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPdf.FlatAppearance.BorderSize = 0;
            btnPdf.Cursor = Cursors.Hand;
            btnPdf.Click += (s, e) => ReporteHelper.ExportarPDF(dgvVentas, "Historial de Ventas");

            btnReimprimir = new Button { Text = "🖨️ Reimprimir", Location = new System.Drawing.Point(328, 8), Width = 130, Height = 30, Enabled = false };
            UIHelper.EstilizarBotonSecundario(btnReimprimir);
            btnReimprimir.Click += BtnReimprimir_Click;

            panelToolbar.Controls.Add(btnXls);
            panelToolbar.Controls.Add(btnPdf);
            panelToolbar.Controls.Add(btnReimprimir);

            // ── Panel de filtros ─────────────────────────────────────────────
            Panel panelFiltros = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 55,
                BackColor = UIHelper.Colores.ColorFondoSecundario,
                Padding   = new Padding(15, 10, 15, 10)
            };

            Label lblDesde = new Label { Text = "Desde:", Location = new Point(15, 18), AutoSize = true, Font = UIHelper.Fuentes.NormalBold, ForeColor = UIHelper.Colores.ColorTexto };
            dtpInicio = new DateTimePicker { Location = new Point(75, 14), Width = 120, Format = DateTimePickerFormat.Short };

            Label lblHasta = new Label { Text = "Hasta:", Location = new Point(215, 18), AutoSize = true, Font = UIHelper.Fuentes.NormalBold, ForeColor = UIHelper.Colores.ColorTexto };
            dtpFin = new DateTimePicker { Location = new Point(275, 14), Width = 120, Format = DateTimePickerFormat.Short };

            Label lblVendedor = new Label { Text = "Vendedor:", Location = new Point(415, 18), AutoSize = true, Font = UIHelper.Fuentes.NormalBold, ForeColor = UIHelper.Colores.ColorTexto };
            cbVendedores = new ComboBox { Location = new Point(505, 14), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            UIHelper.EstilizarComboBox(cbVendedores);

            lblTotalPeriodo = new Label
            {
                Text      = "Total Período: ₲ 0",
                Font      = UIHelper.Fuentes.TituloSecundario,
                ForeColor = UIHelper.Colores.ColorPrimario,
                AutoSize  = true,
                Location  = new Point(700, 16)
            };

            dtpInicio.ValueChanged += (s, e) => AplicarFiltros();
            dtpFin.ValueChanged += (s, e) => AplicarFiltros();
            cbVendedores.SelectedIndexChanged += (s, e) => AplicarFiltros();

            panelFiltros.Controls.Add(lblDesde);
            panelFiltros.Controls.Add(dtpInicio);
            panelFiltros.Controls.Add(lblHasta);
            panelFiltros.Controls.Add(dtpFin);
            panelFiltros.Controls.Add(lblVendedor);
            panelFiltros.Controls.Add(cbVendedores);
            panelFiltros.Controls.Add(lblTotalPeriodo);

            this.Controls.Add(split);
            this.Controls.Add(panelToolbar);
            this.Controls.Add(panelFiltros);
            this.Controls.Add(panelEncabezado);

            this.Load += (s, e) =>
            {
                DateTime hoy = DateTime.Today;
                dtpInicio.Value = new DateTime(hoy.Year, hoy.Month, 1);
                dtpFin.Value = hoy;

                CargarVendedores();
                AplicarFiltros();
            };
        }

        private void CargarVendedores()
        {
            var ventas = gestor.ObtenerHistorialVentas();
            var vendedores = ventas
                .Where(v => !string.IsNullOrWhiteSpace(v.VendedorNombre))
                .Select(v => v.VendedorNombre)
                .Distinct()
                .OrderBy(name => name)
                .ToList();

            cbVendedores.Items.Clear();
            cbVendedores.Items.Add("👥 Todos");
            foreach (var v in vendedores)
            {
                cbVendedores.Items.Add(v);
            }
            cbVendedores.SelectedIndex = 0;
        }

        private void AplicarFiltros()
        {
            var ventas = gestor.ObtenerHistorialVentas();

            DateTime inicio = dtpInicio.Value.Date;
            DateTime fin = dtpFin.Value.Date.AddDays(1).AddTicks(-1);

            var filtradas = ventas.Where(v => v.Fecha >= inicio && v.Fecha <= fin).ToList();

            if (cbVendedores.SelectedItem != null)
            {
                string vendedorSel = cbVendedores.SelectedItem.ToString();
                if (vendedorSel != "👥 Todos")
                {
                    filtradas = filtradas.Where(v => v.VendedorNombre == vendedorSel).ToList();
                }
            }

            dgvVentas.DataSource = filtradas;

            decimal total = filtradas.Sum(v => v.Total);
            lblTotalPeriodo.Text = $"Total Período: {UIHelper.FormatearGuarani(total)}";
        }

        private void DgvVentas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvVentas.Rows[e.RowIndex].DataBoundItem is Venta venta)
            {
                if (dgvVentas.Columns[e.ColumnIndex].Name == "CantArticulos")
                {
                    e.Value = venta.Detalles.Sum(d => d.Cantidad).ToString();
                    e.FormattingApplied = true;
                }
                else if (dgvVentas.Columns[e.ColumnIndex].Name == "TipoComprobante")
                {
                    e.Value             = venta.EsFactura ? "📄 Factura" : "🧻 Ticket";
                    e.FormattingApplied = true;
                }
                else if (dgvVentas.Columns[e.ColumnIndex].Name == "NumFacturaCol")
                {
                    e.Value             = venta.EsFactura ? (venta.NumFactura ?? "—") : "—";
                    e.FormattingApplied = true;
                }
            }
        }

        private void DgvVentas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count > 0 &&
                dgvVentas.SelectedRows[0].DataBoundItem is Venta ventaSeleccionada)
            {
                lblDetallesTitulo.Text =
                    $"📦 Productos de Venta #{ventaSeleccionada.Id}  —  " +
                    $"Cliente: {ventaSeleccionada.ClienteNombre}  |  " +
                    $"Vendedor: {ventaSeleccionada.VendedorNombre}";

                dgvDetalles.DataSource = ventaSeleccionada.Detalles;
                btnReimprimir.Enabled  = true;
            }
            else
            {
                lblDetallesTitulo.Text = "📦 Selecciona una venta para ver sus productos";
                dgvDetalles.DataSource = null;
                btnReimprimir.Enabled  = false;
            }
        }

        private void BtnReimprimir_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0) return;
            if (!(dgvVentas.SelectedRows[0].DataBoundItem is Venta venta)) return;

            if (venta.EsFactura)
            {
                // Reimprimir factura
                var empresa = gestorCfg.ObtenerConfig();
                using (var form = new FacturaVentaForm(venta, empresa, 0, 0))
                    form.ShowDialog(this);
            }
            else
            {
                // Reimprimir ticket (montoRecibido y vuelto no guardados, se ponen en 0)
                using (var form = new TicketVentaForm(venta, 0, 0))
                    form.ShowDialog(this);
            }
        }
    }
}
