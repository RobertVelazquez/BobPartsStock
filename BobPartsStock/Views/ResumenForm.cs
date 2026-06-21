using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;
using LiveCharts;
using LiveCharts.Wpf;
using LiveCharts.WinForms;

namespace BobPartsStock.Views
{
    public partial class ResumenForm : Form
    {
        private GestorInventario gestor;
        private GestorVentas gestorVentas;
        private LiveCharts.WinForms.CartesianChart cartesianChart;
        private ComboBox cbFiltroVentas;
        private Label lblTotalVentasVal;
        private Label lblCantTransaccionesVal;
        private Label lblTicketPromedioVal;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Button btnFiltrarVentas;

        public ResumenForm(GestorInventario gestor)
        {
            this.gestor = gestor;
            this.gestorVentas = new GestorVentas();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "📄 Resumen y Reportes - BobPartsStock";
            this.Size = new System.Drawing.Size(1150, 750);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "📊 Resumen General de Inventario y Ventas",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // TabControl Principal
            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = UIHelper.Fuentes.NormalBold,
                Padding = new Point(15, 8)
            };
            
            // Pestaña 1: Inventario
            TabPage tabInventario = new TabPage("📦 Resumen de Inventario")
            {
                BackColor = UIHelper.Colores.ColorFondo,
                Padding = new Padding(15)
            };

            // Pestaña 2: Ventas
            TabPage tabVentas = new TabPage("📈 Reporte de Ventas")
            {
                BackColor = UIHelper.Colores.ColorFondo,
                Padding = new Padding(15)
            };

            tabControl.TabPages.Add(tabInventario);
            tabControl.TabPages.Add(tabVentas);

            // ---------------------------------------------------------
            // DISEÑO PESTAÑA 1: INVENTARIO
            // ---------------------------------------------------------
            Panel panelInvIzq = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                AutoScroll = true,
                Padding = new Padding(10)
            };

            Panel panelInvDer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            tabInventario.Controls.Add(panelInvDer);
            tabInventario.Controls.Add(panelInvIzq);

            // Cargar datos de inventario
            var productos     = gestor.ObtenerTodos();
            int totalProductos = productos.Count;
            int totalCantidad  = gestor.ObtenerCantidadTotalProductos();
            decimal valorTotal = gestor.ObtenerValorTotalInventario();
            var categorias     = gestor.ObtenerCategorias();

            // Rentabilidad global
            decimal gananciaPotencial = 0m;
            int     prodConCosto      = 0;
            decimal sumaPonderada     = 0m;
            decimal sumaVentaConCosto = 0m;
            foreach (var p in productos)
            {
                gananciaPotencial += p.GananciaPotencial;
                if (p.PrecioCosto > 0 && p.Precio > 0)
                {
                    prodConCosto++;
                    sumaPonderada     += (p.Precio - p.PrecioCosto) * p.Cantidad;
                    sumaVentaConCosto += p.Precio * p.Cantidad;
                }
            }
            decimal margenPromedio = sumaVentaConCosto > 0
                ? Math.Round(sumaPonderada / sumaVentaConCosto * 100m, 1)
                : 0m;

            int y = 10;

            // Alerta de bajo stock
            int limiteBajoStock = Properties.Settings.Default.LimiteBajoStock;
            if (limiteBajoStock <= 0) limiteBajoStock = 50;

            int bajoStockCount = productos.FindAll(p => p.Cantidad < limiteBajoStock).Count;
            if (bajoStockCount > 0)
            {
                Panel panelAlerta = new Panel
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 244, 229),
                    Location = new System.Drawing.Point(10, y),
                    Size = new System.Drawing.Size(340, 75),
                    Cursor = Cursors.Hand
                };

                panelAlerta.Paint += (s, ev) =>
                {
                    using (System.Drawing.Pen pen = new System.Drawing.Pen(UIHelper.Colores.ColorAdvertencia, 1))
                    {
                        ev.Graphics.DrawRectangle(pen, 0, 0, panelAlerta.Width - 1, panelAlerta.Height - 1);
                    }
                };

                Label lblAlerta = new Label
                {
                    Text = $"⚠️ Stock Crítico: {bajoStockCount} productos con menos de {limiteBajoStock} u.\nHaz clic aquí para verlos.",
                    Font = UIHelper.Fuentes.NormalBold,
                    ForeColor = UIHelper.Colores.ColorTexto,
                    AutoSize = false,
                    Size = new Size(320, 55),
                    Location = new System.Drawing.Point(10, 10),
                    Cursor = Cursors.Hand
                };
                panelAlerta.Controls.Add(lblAlerta);

                EventHandler abrirBajoStock = (s, e) =>
                {
                    MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
                    if (mainForm != null)
                    {
                        mainForm.AbrirFormulario(new BajoStockForm(gestor));
                    }
                };

                panelAlerta.Click += abrirBajoStock;
                lblAlerta.Click += abrirBajoStock;

                panelInvIzq.Controls.Add(panelAlerta);
                y += 90;
            }

            // Tarjetas KPI
            Panel tarjetaProductos = CrearTarjeta("📦 Total de Productos", totalProductos.ToString(), UIHelper.Colores.ColorPrimario, 10, y);
            panelInvIzq.Controls.Add(tarjetaProductos);
            y += 115;

            Panel tarjetaCantidad = CrearTarjeta("📊 Cantidad en Stock", $"{totalCantidad} u.", UIHelper.Colores.ColorAdvertencia, 10, y);
            panelInvIzq.Controls.Add(tarjetaCantidad);
            y += 115;

            Panel tarjetaValor = CrearTarjeta("💰 Valor Total", UIHelper.FormatearGuarani(valorTotal), UIHelper.Colores.ColorExito, 10, y);
            panelInvIzq.Controls.Add(tarjetaValor);
            y += 115;

            string subtituloGanancia = prodConCosto > 0
                ? $"Margen promedio: {margenPromedio:0.0} %"
                : "Sin costos registrados";

            Panel tarjetaGanancia = CrearTarjetaConSubtitulo("📈 Ganancia Potencial", prodConCosto > 0 ? UIHelper.FormatearGuarani(gananciaPotencial) : "—", subtituloGanancia, System.Drawing.Color.FromArgb(103, 58, 183), 10, y);
            panelInvIzq.Controls.Add(tarjetaGanancia);

            // Gráfico de Torta en panelInvDer
            Label lblPieTitle = new Label
            {
                Text = "🏷️ Valor de Stock por Categoría",
                Font = UIHelper.Fuentes.TituloSecundario,
                Dock = DockStyle.Top,
                Height = 35,
                ForeColor = UIHelper.Colores.ColorPrimario
            };
            panelInvDer.Controls.Add(lblPieTitle);

            var pieChart = new LiveCharts.WinForms.PieChart
            {
                Dock = DockStyle.Fill,
                LegendLocation = LegendLocation.Bottom
            };

            var pieSeries = new SeriesCollection();
            var valorPorCategoria = productos
                .Where(p => !string.IsNullOrEmpty(p.Categoria))
                .GroupBy(p => p.Categoria)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Precio * p.Cantidad));

            foreach (var kvp in valorPorCategoria)
            {
                decimal valorCat = kvp.Value;
                if (valorCat > 0)
                {
                    pieSeries.Add(new PieSeries
                    {
                        Title = kvp.Key,
                        Values = new ChartValues<double> { (double)valorCat },
                        DataLabels = true,
                        LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title}: {chartPoint.Y:N0} Gs. ({chartPoint.Participation:P1})"
                    });
                }
            }

            pieChart.Series = pieSeries;
            panelInvDer.Controls.Add(pieChart);

            // ---------------------------------------------------------
            // DISEÑO PESTAÑA 2: VENTAS
            // ---------------------------------------------------------
            Panel panelVentasFiltro = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = UIHelper.Colores.ColorFondoSecundario,
                Padding = new Padding(15)
            };

            Label lblFiltro = new Label
            {
                Text = "📅 Agrupación de Ventas:",
                Font = UIHelper.Fuentes.NormalBold,
                Location = new Point(15, 20),
                AutoSize = true,
                ForeColor = UIHelper.Colores.ColorTexto
            };

            cbFiltroVentas = new ComboBox
            {
                Location = new Point(185, 16),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Height = 32
            };
            UIHelper.EstilizarComboBox(cbFiltroVentas);
            cbFiltroVentas.Items.AddRange(new string[] {
                "Últimos 30 días",
                "Últimos 12 meses",
                "Semana actual",
                "Mes anterior",
                "Rango Personalizado"
            });
            cbFiltroVentas.SelectedIndex = 0;

            Label lblDesde = new Label
            {
                Text = "Desde:",
                Font = UIHelper.Fuentes.NormalBold,
                Location = new Point(380, 20),
                AutoSize = true,
                ForeColor = UIHelper.Colores.ColorTexto
            };

            dtpDesde = new DateTimePicker
            {
                Location = new Point(435, 16),
                Width = 120,
                Format = DateTimePickerFormat.Short,
                Font = UIHelper.Fuentes.Normal,
                Height = 32,
                Enabled = false
            };

            Label lblHasta = new Label
            {
                Text = "Hasta:",
                Font = UIHelper.Fuentes.NormalBold,
                Location = new Point(570, 20),
                AutoSize = true,
                ForeColor = UIHelper.Colores.ColorTexto
            };

            dtpHasta = new DateTimePicker
            {
                Location = new Point(625, 16),
                Width = 120,
                Format = DateTimePickerFormat.Short,
                Font = UIHelper.Fuentes.Normal,
                Height = 32,
                Enabled = false
            };

            btnFiltrarVentas = new Button
            {
                Text = "🔍 Filtrar",
                Location = new Point(765, 15),
                Width = 90,
                Height = 32
            };
            UIHelper.EstilizarBotonPrimario(btnFiltrarVentas);
            btnFiltrarVentas.Enabled = false;
            btnFiltrarVentas.Click += (s, e) => ActualizarResumenVentas();

            panelVentasFiltro.Controls.Add(lblFiltro);
            panelVentasFiltro.Controls.Add(cbFiltroVentas);
            panelVentasFiltro.Controls.Add(lblDesde);
            panelVentasFiltro.Controls.Add(dtpDesde);
            panelVentasFiltro.Controls.Add(lblHasta);
            panelVentasFiltro.Controls.Add(dtpHasta);
            panelVentasFiltro.Controls.Add(btnFiltrarVentas);

            Panel panelVentasResumen = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280,
                Padding = new Padding(10),
                BackColor = UIHelper.Colores.ColorFondo
            };

            // Tarjetas de Resumen Ventas en panelVentasResumen
            int vy = 10;
            Panel tarjetaTotalVentas = CrearTarjetaMini("💰 Total Facturado", out lblTotalVentasVal, UIHelper.Colores.ColorExito, vy);
            panelVentasResumen.Controls.Add(tarjetaTotalVentas);
            vy += 105;

            Panel tarjetaCantTrans = CrearTarjetaMini("🧾 Transacciones", out lblCantTransaccionesVal, UIHelper.Colores.ColorPrimario, vy);
            panelVentasResumen.Controls.Add(tarjetaCantTrans);
            vy += 105;

            Panel tarjetaTicketProm = CrearTarjetaMini("🎟️ Ticket Promedio", out lblTicketPromedioVal, System.Drawing.Color.FromArgb(103, 58, 183), vy);
            panelVentasResumen.Controls.Add(tarjetaTicketProm);

            cartesianChart = new LiveCharts.WinForms.CartesianChart
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            tabVentas.Controls.Add(cartesianChart);
            tabVentas.Controls.Add(panelVentasResumen);
            tabVentas.Controls.Add(panelVentasFiltro);

            // Agregar al formulario
            this.Controls.Add(tabControl);
            this.Controls.Add(panelEncabezado);

            // Eventos de carga y filtro
            cbFiltroVentas.SelectedIndexChanged += (s, e) => ActualizarResumenVentas();

            this.Shown += (s, e) => ActualizarResumenVentas();
        }

        private void ActualizarResumenVentas()
        {
            if (cbFiltroVentas == null) return;

            DateTime desde = DateTime.Today;
            DateTime hasta = DateTime.Today;
            string tipoAgrupacion = "Diario";

            int index = cbFiltroVentas.SelectedIndex;
            if (index == 0) // Últimos 30 días
            {
                desde = DateTime.Today.AddDays(-29);
                hasta = DateTime.Today;
                tipoAgrupacion = "Diario";

                dtpDesde.Enabled = false;
                dtpHasta.Enabled = false;
                btnFiltrarVentas.Enabled = false;

                dtpDesde.Value = desde;
                dtpHasta.Value = hasta;
            }
            else if (index == 1) // Últimos 12 meses
            {
                desde = new DateTime(DateTime.Today.AddMonths(-11).Year, DateTime.Today.AddMonths(-11).Month, 1);
                hasta = DateTime.Today;
                tipoAgrupacion = "Mensual";

                dtpDesde.Enabled = false;
                dtpHasta.Enabled = false;
                btnFiltrarVentas.Enabled = false;

                dtpDesde.Value = desde;
                dtpHasta.Value = hasta;
            }
            else if (index == 2) // Semana actual
            {
                int diff = (7 + (DateTime.Today.DayOfWeek - DayOfWeek.Monday)) % 7;
                desde = DateTime.Today.AddDays(-1 * diff);
                hasta = DateTime.Today;
                tipoAgrupacion = "Diario";

                dtpDesde.Enabled = false;
                dtpHasta.Enabled = false;
                btnFiltrarVentas.Enabled = false;

                dtpDesde.Value = desde;
                dtpHasta.Value = hasta;
            }
            else if (index == 3) // Mes anterior
            {
                DateTime lastMonth = DateTime.Today.AddMonths(-1);
                desde = new DateTime(lastMonth.Year, lastMonth.Month, 1);
                hasta = desde.AddMonths(1).AddDays(-1);
                tipoAgrupacion = "Diario";

                dtpDesde.Enabled = false;
                dtpHasta.Enabled = false;
                btnFiltrarVentas.Enabled = false;

                dtpDesde.Value = desde;
                dtpHasta.Value = hasta;
            }
            else if (index == 4) // Rango Personalizado
            {
                desde = dtpDesde.Value.Date;
                hasta = dtpHasta.Value.Date;

                dtpDesde.Enabled = true;
                dtpHasta.Enabled = true;
                btnFiltrarVentas.Enabled = true;

                int totalDias = (hasta - desde).Days;
                tipoAgrupacion = totalDias > 60 ? "Mensual" : "Diario";
            }

            if (desde > hasta)
            {
                MessageBox.Show("⚠️ La fecha inicial no puede ser posterior a la fecha final.", "Rango Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarGraficoVentas(desde, hasta, tipoAgrupacion);
        }

        private void CargarGraficoVentas(DateTime desde, DateTime hasta, string tipoAgrupacion)
        {
            var ventas = gestorVentas.ObtenerHistorialVentas();
            string[] labels;
            double[] values;

            var ventasFiltradas = ventas.Where(v => v.Fecha.Date >= desde.Date && v.Fecha.Date <= hasta.Date).ToList();
            decimal totalPeriodo = ventasFiltradas.Sum(v => v.Total);
            int cantTransacciones = ventasFiltradas.Count;

            if (tipoAgrupacion == "Diario")
            {
                int totalDias = (hasta.Date - desde.Date).Days + 1;
                var listaDias = Enumerable.Range(0, totalDias)
                    .Select(i => desde.Date.AddDays(i))
                    .ToList();

                var agrupacion = listaDias.Select(d => new
                {
                    Label = d.ToString("dd/MM"),
                    Total = (double)ventasFiltradas.Where(v => v.Fecha.Date == d.Date).Sum(v => v.Total)
                }).ToList();

                labels = agrupacion.Select(a => a.Label).ToArray();
                values = agrupacion.Select(a => a.Total).ToArray();
            }
            else
            {
                var listaMeses = new List<DateTime>();
                DateTime temp = new DateTime(desde.Year, desde.Month, 1);
                DateTime limiteMes = new DateTime(hasta.Year, hasta.Month, 1);
                while (temp <= limiteMes)
                {
                    listaMeses.Add(temp);
                    temp = temp.AddMonths(1);
                }

                var agrupacion = listaMeses.Select(m => new
                {
                    Label = m.ToString("MM/yyyy"),
                    Total = (double)ventasFiltradas.Where(v => v.Fecha.Year == m.Year && v.Fecha.Month == m.Month).Sum(v => v.Total)
                }).ToList();

                labels = agrupacion.Select(a => a.Label).ToArray();
                values = agrupacion.Select(a => a.Total).ToArray();
            }

            decimal ticketPromedio = cantTransacciones > 0 ? totalPeriodo / cantTransacciones : 0m;

            // Actualizar tarjetas
            lblTotalVentasVal.Text = UIHelper.FormatearGuarani(totalPeriodo);
            lblCantTransaccionesVal.Text = $"{cantTransacciones} vtas.";
            lblTicketPromedioVal.Text = UIHelper.FormatearGuarani(ticketPromedio);

            // Cargar datos en gráfico de barras
            cartesianChart.Series.Clear();
            cartesianChart.AxisX.Clear();
            cartesianChart.AxisY.Clear();

            cartesianChart.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Ventas (Gs.)",
                    Values = new ChartValues<double>(values),
                    DataLabels = values.Length <= 15,
                    LabelPoint = chartPoint => chartPoint.Y.ToString("N0") + " Gs."
                }
            };

            cartesianChart.AxisX.Add(new Axis
            {
                Title = tipoAgrupacion == "Diario" ? "Ventas por Día" : "Ventas por Mes",
                Labels = labels,
                Separator = new LiveCharts.Wpf.Separator { Step = 1 }
            });

            cartesianChart.AxisY.Add(new Axis
            {
                Title = "Monto en Guaraníes",
                LabelFormatter = val => val.ToString("N0") + " Gs."
            });
        }

        private Panel CrearTarjeta(string titulo, string valor, System.Drawing.Color color, int x, int y)
        {
            Panel tarjeta = new Panel
            {
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(340, 100),
                Padding = new Padding(15)
            };

            tarjeta.Paint += (s, ev) =>
            {
                using (var brush = new System.Drawing.SolidBrush(color))
                    ev.Graphics.FillRectangle(brush, 0, 0, 5, tarjeta.Height);
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = color,
                AutoSize = true,
                Location = new System.Drawing.Point(15, 10)
            };

            Label lblValor = new Label
            {
                Text = valor,
                Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new System.Drawing.Point(15, 45)
            };

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblValor);
            return tarjeta;
        }

        private Panel CrearTarjetaMini(string titulo, out Label valLabel, System.Drawing.Color color, int y)
        {
            Panel tarjeta = new Panel
            {
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new System.Drawing.Point(10, y),
                Size = new System.Drawing.Size(250, 90),
                Padding = new Padding(12)
            };

            tarjeta.Paint += (s, ev) =>
            {
                using (var brush = new System.Drawing.SolidBrush(color))
                    ev.Graphics.FillRectangle(brush, 0, 0, 4, tarjeta.Height);
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new System.Drawing.Point(12, 10)
            };

            valLabel = new Label
            {
                Text = "—",
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new System.Drawing.Point(12, 38)
            };

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(valLabel);
            return tarjeta;
        }

        private Panel CrearTarjetaConSubtitulo(string titulo, string valor, string subtitulo, System.Drawing.Color color, int x, int y)
        {
            Panel tarjeta = new Panel
            {
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(340, 120),
                Padding = new Padding(15)
            };

            tarjeta.Paint += (s, ev) =>
            {
                using (var brush = new System.Drawing.SolidBrush(color))
                    ev.Graphics.FillRectangle(brush, 0, 0, 5, tarjeta.Height);
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = color,
                AutoSize = true,
                Location = new System.Drawing.Point(18, 10)
            };

            Label lblValor = new Label
            {
                Text = valor,
                Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new System.Drawing.Point(18, 42)
            };

            Label lblSub = new Label
            {
                Text = subtitulo,
                Font = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                AutoSize = true,
                Location = new System.Drawing.Point(18, 88)
            };

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblValor);
            tarjeta.Controls.Add(lblSub);
            return tarjeta;
        }
    }
}
