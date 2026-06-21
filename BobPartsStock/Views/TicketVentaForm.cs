using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    /// <summary>
    /// Muestra un preview del ticket de venta y permite imprimirlo.
    /// El ticket sigue el formato de ticket térmico de 80mm.
    /// </summary>
    public class TicketVentaForm : Form
    {
        private readonly Venta      _venta;
        private readonly decimal    _montoRecibido;
        private readonly decimal    _vuelto;

        // Dimensiones del ticket en el preview (px a 96 dpi)
        private const int TICKET_W = 340;

        public TicketVentaForm(Venta venta, decimal montoRecibido, decimal vuelto)
        {
            _venta         = venta;
            _montoRecibido = montoRecibido;
            _vuelto        = vuelto;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text            = "🧾 Comprobante de Venta";
            this.Size            = new Size(500, 680);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.ShowInTaskbar   = false;
            this.BackColor       = UIHelper.Colores.ColorFondo;

            // ── Encabezado ──────────────────────────────────────────────────
            Panel panelHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 60,
                BackColor = UIHelper.Colores.ColorPrimario
            };
            Label lblTitulo = new Label
            {
                Text      = "🧾 Comprobante de Venta",
                Font      = UIHelper.Fuentes.Titulo,
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(20, 16)
            };
            panelHeader.Controls.Add(lblTitulo);

            // ── Panel de preview ────────────────────────────────────────────
            Panel panelFondo = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(220, 220, 220),
                AutoScroll = true,
                Padding   = new Padding(20)
            };

            // Panel blanco que simula el ticket de papel
            Panel panelTicket = new Panel
            {
                Size      = new Size(TICKET_W, CalcularAlturaTicket()),
                Location  = new Point(60, 20),
                BackColor = Color.White
            };
            panelTicket.Paint += PanelTicket_Paint;
            panelFondo.Controls.Add(panelTicket);

            // ── Panel de botones ────────────────────────────────────────────
            Panel panelBotones = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 60,
                BackColor = Color.White,
                Padding   = new Padding(15, 12, 15, 12)
            };

            Button btnImprimir = new Button
            {
                Text     = "🖨️ Imprimir",
                Location = new Point(180, 13),
                Width    = 140,
                Height   = 36
            };
            UIHelper.EstilizarBotonPrimario(btnImprimir);
            btnImprimir.Click += BtnImprimir_Click;

            Button btnCerrar = new Button
            {
                Text     = "✖ Cerrar",
                Location = new Point(330, 13),
                Width    = 110,
                Height   = 36
            };
            UIHelper.EstilizarBotonSecundario(btnCerrar);
            btnCerrar.Click += (s, e) => this.Close();

            panelBotones.Controls.Add(btnImprimir);
            panelBotones.Controls.Add(btnCerrar);

            this.Controls.Add(panelFondo);
            this.Controls.Add(panelBotones);
            this.Controls.Add(panelHeader);
        }

        // ────────────────────────────────────────────────────────────────────
        // Dibujado del ticket (GDI+)
        // ────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Dibuja el ticket en el Graphics recibido.
        /// Se reutiliza tanto para el preview en pantalla como para la impresión.
        /// </summary>
        private void DibujarTicket(Graphics g, float escala = 1f)
        {
            float W = TICKET_W * escala;

            // Fuentes escalables
            Font fNegrita      = new Font("Courier New", 9f * escala, FontStyle.Bold);
            Font fNormal       = new Font("Courier New", 8f * escala, FontStyle.Regular);
            Font fPequeno      = new Font("Courier New", 7.5f * escala, FontStyle.Regular);
            Font fTituloNegocio= new Font("Courier New", 11f * escala, FontStyle.Bold);
            Font fTotal        = new Font("Courier New", 11f * escala, FontStyle.Bold);

            SolidBrush brNegro  = new SolidBrush(Color.Black);
            SolidBrush brGris   = new SolidBrush(Color.FromArgb(100, 100, 100));
            SolidBrush brAzul   = new SolidBrush(UIHelper.Colores.ColorPrimario);
            SolidBrush brVerde  = new SolidBrush(UIHelper.Colores.ColorExito);

            Pen pLinea = new Pen(Color.FromArgb(180, 180, 180), 0.8f * escala);

            StringFormat sfCentro = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat sfDer    = new StringFormat { Alignment = StringAlignment.Far   };
            StringFormat sfIzq    = new StringFormat { Alignment = StringAlignment.Near  };

            float y     = 12f * escala;
            float margen= 14f * escala;
            float ancho = W - margen * 2;

            // ── Encabezado del negocio ───────────────────────────────────
            var configEmp = new GestorConfigEmpresa().ObtenerConfig();
            string nombreEmp = string.IsNullOrWhiteSpace(configEmp?.NombreEmpresa) ? "BOBPARTSSTOCK" : configEmp.NombreEmpresa.ToUpper();
            
            g.DrawString(nombreEmp, fTituloNegocio, brAzul,
                new RectangleF(0, y, W, 20 * escala), sfCentro);
            y += 18f * escala;

            if (configEmp != null && configEmp.EstaConfigurada)
            {
                if (!string.IsNullOrWhiteSpace(configEmp.RUC))
                {
                    g.DrawString($"RUC: {configEmp.RUC}", fPequeno, brGris,
                        new RectangleF(0, y, W, 13 * escala), sfCentro);
                    y += 13f * escala;
                }
                if (!string.IsNullOrWhiteSpace(configEmp.Direccion))
                {
                    g.DrawString(configEmp.Direccion, fPequeno, brGris,
                        new RectangleF(margen, y, ancho, 13 * escala), sfCentro);
                    y += 13f * escala;
                }
                if (!string.IsNullOrWhiteSpace(configEmp.Telefono))
                {
                    g.DrawString($"Tel: {configEmp.Telefono}", fPequeno, brGris,
                        new RectangleF(0, y, W, 13 * escala), sfCentro);
                    y += 13f * escala;
                }
            }
            else
            {
                g.DrawString("Sistema de Gestión de Inventario", fPequeno, brGris,
                    new RectangleF(0, y, W, 16 * escala), sfCentro);
                y += 16f * escala;
            }

            DibujarLinea(g, pLinea, margen, y, W - margen); y += 8f * escala;

            // ── Datos de la venta ────────────────────────────────────────
            g.DrawString($"Ticket #: {_venta.Id}", fNormal, brNegro,
                new RectangleF(margen, y, ancho / 2, 14 * escala), sfIzq);
            g.DrawString(_venta.Fecha.ToString("dd/MM/yyyy  HH:mm"), fNormal, brNegro,
                new RectangleF(margen, y, ancho, 14 * escala), sfDer);
            y += 16f * escala;

            string cliente  = string.IsNullOrWhiteSpace(_venta.ClienteNombre) ? "Público general" : _venta.ClienteNombre;
            string vendedor = string.IsNullOrWhiteSpace(_venta.VendedorNombre) ? "-" : _venta.VendedorNombre;

            g.DrawString($"Cliente:  {cliente}",  fNormal, brNegro, new RectangleF(margen, y, ancho, 14 * escala)); y += 14f * escala;
            g.DrawString($"Vendedor: {vendedor}", fNormal, brNegro, new RectangleF(margen, y, ancho, 14 * escala)); y += 16f * escala;

            DibujarLinea(g, pLinea, margen, y, W - margen); y += 6f * escala;

            // ── Encabezado de productos ──────────────────────────────────
            g.DrawString("PRODUCTO", fNegrita, brNegro,
                new RectangleF(margen, y, ancho * 0.50f, 14 * escala));
            g.DrawString("CANT", fNegrita, brNegro,
                new RectangleF(margen + ancho * 0.50f, y, ancho * 0.12f, 14 * escala), sfCentro);
            g.DrawString("P.UNIT", fNegrita, brNegro,
                new RectangleF(margen + ancho * 0.62f, y, ancho * 0.18f, 14 * escala), sfDer);
            g.DrawString("SUBTOTAL", fNegrita, brNegro,
                new RectangleF(margen + ancho * 0.80f, y, ancho * 0.20f, 14 * escala), sfDer);
            y += 16f * escala;

            DibujarLinea(g, pLinea, margen, y, W - margen); y += 5f * escala;

            // ── Líneas de productos ──────────────────────────────────────
            foreach (var det in _venta.Detalles)
            {
                // Nombre (truncar si es largo)
                string nombre = det.ProductoNombre.Length > 22
                    ? det.ProductoNombre.Substring(0, 19) + "..."
                    : det.ProductoNombre;

                g.DrawString(nombre, fNormal, brNegro,
                    new RectangleF(margen, y, ancho * 0.50f, 14 * escala));
                g.DrawString(det.Cantidad.ToString(), fNormal, brNegro,
                    new RectangleF(margen + ancho * 0.50f, y, ancho * 0.12f, 14 * escala), sfCentro);
                g.DrawString(Gs(det.PrecioUnitario), fNormal, brNegro,
                    new RectangleF(margen + ancho * 0.62f, y, ancho * 0.18f, 14 * escala), sfDer);
                g.DrawString(Gs(det.Subtotal), fNormal, brNegro,
                    new RectangleF(margen + ancho * 0.80f, y, ancho * 0.20f, 14 * escala), sfDer);
                y += 15f * escala;
            }

            y += 5f * escala;
            DibujarLinea(g, pLinea, margen, y, W - margen); y += 8f * escala;

            // ── Totales ──────────────────────────────────────────────────
            float labelW = ancho * 0.60f;
            float valW   = ancho * 0.40f;
            float xLabel = margen;
            float xVal   = margen + labelW;

            // Total
            g.DrawString("TOTAL:", fTotal, brAzul, new RectangleF(xLabel, y, labelW, 18 * escala));
            g.DrawString(Gs(_venta.Total), fTotal, brAzul,
                new RectangleF(xVal, y, valW, 18 * escala), sfDer);
            y += 20f * escala;

            // Equivalencias del Total en USD y BRL
            try
            {
                if (configEmp != null)
                {
                    decimal totalUSD = Math.Round(_venta.Total / configEmp.CotizacionUSD, 2);
                    decimal totalBRL = Math.Round(_venta.Total / configEmp.CotizacionBRL, 2);
                    string equivTexto = $"Equiv.: US$ {totalUSD:N2}  |  R$ {totalBRL:N2}";
                    g.DrawString(equivTexto, fNormal, brGris,
                        new RectangleF(xLabel, y, labelW + valW, 14 * escala), sfDer);
                    y += 16f * escala;
                }
            }
            catch { }

            // Pagó
            g.DrawString("Pagó:", fNegrita, brNegro, new RectangleF(xLabel, y, labelW, 14 * escala));
            g.DrawString(Gs(_montoRecibido), fNegrita, brNegro,
                new RectangleF(xVal, y, valW, 14 * escala), sfDer);
            y += 16f * escala;

            // Vuelto
            g.DrawString("CAMBIO:", fNegrita, brVerde, new RectangleF(xLabel, y, labelW, 14 * escala));
            g.DrawString(Gs(_vuelto), fNegrita, brVerde,
                new RectangleF(xVal, y, valW, 14 * escala), sfDer);
            y += 18f * escala;

            try
            {
                if (configEmp != null)
                {
                    string cotizacionTexto = $"Cotización: 1 USD = {Gs(configEmp.CotizacionUSD)} | 1 BRL = {Gs(configEmp.CotizacionBRL)}";
                    g.DrawString(cotizacionTexto, fPequeno, brGris,
                        new RectangleF(margen, y, ancho, 14 * escala), sfCentro);
                    y += 16f * escala;
                }
            }
            catch { }

            DibujarLinea(g, pLinea, margen, y, W - margen); y += 10f * escala;

            // ── Pie ──────────────────────────────────────────────────────
            g.DrawString("¡Gracias por su compra!", fNegrita, brAzul,
                new RectangleF(0, y, W, 16 * escala), sfCentro);
            y += 14f * escala;

            g.DrawString("BobPartspy - www.bobparts.com", fPequeno, brGris,
                new RectangleF(0, y, W, 13 * escala), sfCentro);

            // Liberar recursos
            fNegrita.Dispose(); fNormal.Dispose(); fPequeno.Dispose();
            fTituloNegocio.Dispose(); fTotal.Dispose();
            brNegro.Dispose(); brGris.Dispose(); brAzul.Dispose(); brVerde.Dispose();
            pLinea.Dispose();
        }

        private void DibujarLinea(Graphics g, Pen pen, float x1, float y, float x2)
        {
            g.DrawLine(pen, x1, y, x2, y);
        }

        private int CalcularAlturaTicket()
        {
            int baseHeight = 310;
            try
            {
                var configEmp = new GestorConfigEmpresa().ObtenerConfig();
                if (configEmp != null && configEmp.EstaConfigurada)
                {
                    if (!string.IsNullOrWhiteSpace(configEmp.RUC)) baseHeight += 13;
                    if (!string.IsNullOrWhiteSpace(configEmp.Direccion)) baseHeight += 13;
                    if (!string.IsNullOrWhiteSpace(configEmp.Telefono)) baseHeight += 13;
                }
            }
            catch { }

            // Base + (filas de productos × 15px) + márgenes
            return baseHeight + (_venta?.Detalles?.Count ?? 0) * 15 + 30;
        }

        private string Gs(decimal valor) => UIHelper.FormatearGuarani(valor);

        // ────────────────────────────────────────────────────────────────────
        // Eventos
        // ────────────────────────────────────────────────────────────────────

        private void PanelTicket_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            DibujarTicket(e.Graphics, 1f);
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            using (var pd = new PrintDocument())
            {
                pd.DocumentName = $"Ticket_Venta_{_venta.Id}";
                pd.DefaultPageSettings.PaperSize = new PaperSize("Custom", 315, CalcularAlturaTicketImpresion());
                pd.DefaultPageSettings.Margins   = new Margins(10, 10, 10, 10);
                pd.PrintPage += PrintDocument_PrintPage;

                using (var ppd = new PrintPreviewDialog())
                {
                    ppd.Document    = pd;
                    ppd.Text        = "Vista previa — Ticket de venta";
                    ppd.Width       = 680;
                    ppd.Height      = 700;
                    ppd.StartPosition = FormStartPosition.CenterParent;

                    var result = ppd.ShowDialog(this);
                }
            }
        }

        private int CalcularAlturaTicketImpresion()
        {
            // En unidades 1/100 de pulgada (centésimas): altura para 80mm ≈ 315 unidades
            return 500 + (_venta?.Detalles?.Count ?? 0) * 20;
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Calcular escala para que el ticket quepa en el papel seleccionado
            float anchoDisp  = e.MarginBounds.Width;
            float escala     = anchoDisp / (float)TICKET_W;
            escala = Math.Min(escala, 1.2f); // No ampliar demasiado

            // Mover el origen al margen
            e.Graphics.TranslateTransform(e.MarginBounds.Left, e.MarginBounds.Top);
            e.Graphics.ScaleTransform(escala, escala);

            DibujarTicket(e.Graphics, 1f);
            e.HasMorePages = false;
        }
    }
}
