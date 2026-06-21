using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    /// <summary>
    /// Vista previa e impresión de Factura formal en formato A4.
    /// Muestra los datos del emisor, receptor, tabla de ítems con IVA 10 %
    /// incluido en el precio, y totales desglosados.
    /// </summary>
    public class FacturaVentaForm : Form
    {
        private readonly Venta         _venta;
        private readonly ConfigEmpresa _empresa;
        private readonly decimal       _montoRecibido;
        private readonly decimal       _vuelto;

        // A4 a 96 dpi: 794 × 1123 px  (margen interior 40px)
        private const int PAGE_W = 794;
        private const int PAGE_H = 1123;

        public FacturaVentaForm(Venta venta, ConfigEmpresa empresa, decimal montoRecibido, decimal vuelto)
        {
            _venta         = venta;
            _empresa       = empresa;
            _montoRecibido = montoRecibido;
            _vuelto        = vuelto;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text            = "🧾 Factura de Venta";
            this.Size            = new Size(900, 780);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.ShowInTaskbar   = false;
            this.BackColor       = UIHelper.Colores.ColorFondo;

            // Encabezado
            Panel panelHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 60,
                BackColor = UIHelper.Colores.ColorPrimarioOscuro
            };
            Label lblTitulo = new Label
            {
                Text      = "🧾 Factura de Venta",
                Font      = UIHelper.Fuentes.Titulo,
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(20, 16)
            };
            if (!string.IsNullOrWhiteSpace(_venta.NumFactura))
            {
                lblTitulo.Text += $"   N° {_venta.NumFactura}";
            }
            panelHeader.Controls.Add(lblTitulo);

            // Panel scroll que contiene el preview
            Panel panelScroll = new Panel
            {
                Dock       = DockStyle.Fill,
                BackColor  = Color.FromArgb(210, 210, 215),
                AutoScroll = true,
                Padding    = new Padding(20)
            };

            // "Hoja" A4 simulada
            Panel panelPagina = new Panel
            {
                Size      = new Size(PAGE_W, PAGE_H),
                Location  = new Point(28, 20),
                BackColor = Color.White
            };
            panelPagina.Paint += PanelPagina_Paint;
            panelScroll.Controls.Add(panelPagina);

            // Panel de botones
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
                Location = new Point(580, 12),
                Width    = 140,
                Height   = 36
            };
            UIHelper.EstilizarBotonPrimario(btnImprimir);
            btnImprimir.Click += BtnImprimir_Click;

            Button btnCerrar = new Button
            {
                Text     = "✖ Cerrar",
                Location = new Point(730, 12),
                Width    = 110,
                Height   = 36
            };
            UIHelper.EstilizarBotonSecundario(btnCerrar);
            btnCerrar.Click += (s, e) => this.Close();

            panelBotones.Controls.Add(btnImprimir);
            panelBotones.Controls.Add(btnCerrar);

            this.Controls.Add(panelScroll);
            this.Controls.Add(panelBotones);
            this.Controls.Add(panelHeader);
        }

        // ────────────────────────────────────────────────────────────────────
        // Dibujado de la factura
        // ────────────────────────────────────────────────────────────────────

        private void DibujarFactura(Graphics g, float escala)
        {
            float W      = PAGE_W * escala;
            float H      = PAGE_H * escala;
            float margen = 40f * escala;
            float col    = W - margen * 2; // ancho de contenido

            // Fuentes
            Font fEmpresa  = new Font("Segoe UI", 14f * escala, FontStyle.Bold);
            Font fTitDoc   = new Font("Segoe UI", 11f * escala, FontStyle.Bold);
            Font fNormal   = new Font("Segoe UI",  8f * escala, FontStyle.Regular);
            Font fBold     = new Font("Segoe UI",  8f * escala, FontStyle.Bold);
            Font fSmall    = new Font("Segoe UI",  7f * escala, FontStyle.Regular);
            Font fTotalBig = new Font("Segoe UI", 10f * escala, FontStyle.Bold);

            // Brochas
            SolidBrush brNegro  = new SolidBrush(Color.Black);
            SolidBrush brGris   = new SolidBrush(Color.FromArgb(90, 90, 90));
            SolidBrush brPrim   = new SolidBrush(UIHelper.Colores.ColorPrimario);
            SolidBrush brPrimDk = new SolidBrush(UIHelper.Colores.ColorPrimarioOscuro);
            SolidBrush brBlancoSolido = new SolidBrush(Color.White);
            SolidBrush brFondoHeader  = new SolidBrush(UIHelper.Colores.ColorPrimarioOscuro);
            SolidBrush brFondoCol     = new SolidBrush(Color.FromArgb(240, 244, 250));

            Pen pLinea  = new Pen(Color.FromArgb(200, 200, 200), 0.6f * escala);
            Pen pBorde  = new Pen(UIHelper.Colores.ColorPrimario,  1f * escala);
            Pen pBordeN = new Pen(Color.FromArgb(150, 150, 150),   0.5f * escala);

            StringFormat sfCentro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            StringFormat sfDer    = new StringFormat { Alignment = StringAlignment.Far,    LineAlignment = StringAlignment.Center };
            StringFormat sfIzq    = new StringFormat { Alignment = StringAlignment.Near,   LineAlignment = StringAlignment.Center };

            float y = margen;

            // ── 1. Encabezado bipartito ──────────────────────────────────────
            // Lado izquierdo: datos empresa
            float colIzq = col * 0.60f;
            float colDer = col * 0.38f;
            float xDer   = margen + col - colDer;

            g.DrawString(_empresa.NombreEmpresa, fEmpresa, brPrimDk,
                new RectangleF(margen, y, colIzq, 22 * escala), sfIzq);
            y += 22f * escala;

            string rucEmpresa = string.IsNullOrWhiteSpace(_empresa.RUC) ? "RUC: —" : $"RUC: {_empresa.RUC}";
            g.DrawString(rucEmpresa, fNormal, brGris,
                new RectangleF(margen, y, colIzq, 14 * escala), sfIzq);
            y += 14f * escala;

            if (!string.IsNullOrWhiteSpace(_empresa.Direccion))
            {
                g.DrawString($"Dir: {_empresa.Direccion}", fNormal, brGris,
                    new RectangleF(margen, y, colIzq, 14 * escala), sfIzq);
                y += 14f * escala;
            }

            if (!string.IsNullOrWhiteSpace(_empresa.Telefono))
            {
                g.DrawString($"Tel: {_empresa.Telefono}", fNormal, brGris,
                    new RectangleF(margen, y, colIzq, 14 * escala), sfIzq);
                y += 14f * escala;
            }

            // Lado derecho: caja roja con el tipo y número de documento
            float yHeader = margen;
            float hCajaDoc = 70f * escala;
            using (SolidBrush brRojo = new SolidBrush(Color.FromArgb(198, 40, 40)))
                g.FillRectangle(brRojo, xDer, yHeader, colDer, hCajaDoc);

            g.DrawString("FACTURA", fTitDoc, brBlancoSolido,
                new RectangleF(xDer, yHeader + 6 * escala, colDer, 20 * escala), sfCentro);

            string numFact = string.IsNullOrWhiteSpace(_venta.NumFactura) ? "---" : _venta.NumFactura;
            g.DrawString(numFact, fTitDoc, brBlancoSolido,
                new RectangleF(xDer, yHeader + 28 * escala, colDer, 20 * escala), sfCentro);

            if (!string.IsNullOrWhiteSpace(_empresa.NumTimbrado))
            {
                string timbTxt = $"Timbrado: {_empresa.NumTimbrado}";
                g.DrawString(timbTxt, fSmall, brBlancoSolido,
                    new RectangleF(xDer, yHeader + 50 * escala, colDer, 14 * escala), sfCentro);
            }

            y = Math.Max(y, margen + hCajaDoc) + 10f * escala;

            // Vigencia timbrado
            if (!string.IsNullOrWhiteSpace(_empresa.InicioTimbrado) || !string.IsNullOrWhiteSpace(_empresa.FinTimbrado))
            {
                string vig = $"Vigencia timbrado: {_empresa.InicioTimbrado}  al  {_empresa.FinTimbrado}";
                g.DrawString(vig, fSmall, brGris,
                    new RectangleF(margen, y, col, 12 * escala), sfDer);
                y += 14f * escala;
            }

            DibujarLineaH(g, pBorde, margen, y, W - margen);
            y += 8f * escala;

            // ── 2. Datos de la venta (fecha/número) + datos receptor ─────────
            float yDatos = y;
            // Columna izq: receptor
            g.DrawString("Señor(es):", fBold, brNegro,
                new RectangleF(margen, y, colIzq, 14 * escala));
            y += 14f * escala;

            string clienteNombre = string.IsNullOrWhiteSpace(_venta.ClienteNombre)
                ? "PÚBLICO GENERAL"
                : _venta.ClienteNombre.ToUpper();
            g.DrawString(clienteNombre, fNormal, brNegro,
                new RectangleF(margen + 70 * escala, yDatos, colIzq - 70 * escala, 14 * escala));
            y += 4f * escala;

            g.DrawString("RUC/CI:", fBold, brNegro,
                new RectangleF(margen, y, 80 * escala, 14 * escala));
            string clienteRuc = string.IsNullOrWhiteSpace(_venta.ClienteRUC) ? "—" : _venta.ClienteRUC;
            g.DrawString(clienteRuc, fNormal, brNegro,
                new RectangleF(margen + 70 * escala, y, colIzq - 70 * escala, 14 * escala));
            y += 16f * escala;

            // Columna der: fecha
            float yDer2  = yDatos;
            float xDerDatos = margen + col * 0.62f;
            g.DrawString("Fecha:", fBold, brNegro,
                new RectangleF(xDerDatos, yDer2, 50 * escala, 14 * escala));
            g.DrawString(_venta.Fecha.ToString("dd/MM/yyyy"), fNormal, brNegro,
                new RectangleF(xDerDatos + 50 * escala, yDer2, 120 * escala, 14 * escala));
            yDer2 += 16f * escala;

            g.DrawString("Vendedor:", fBold, brNegro,
                new RectangleF(xDerDatos, yDer2, 65 * escala, 14 * escala));
            g.DrawString(_venta.VendedorNombre ?? "—", fNormal, brNegro,
                new RectangleF(xDerDatos + 65 * escala, yDer2, 120 * escala, 14 * escala));

            y = Math.Max(y, yDer2 + 16f * escala) + 4f * escala;

            DibujarLineaH(g, pLinea, margen, y, W - margen);
            y += 6f * escala;

            // ── 3. Tabla de ítems ────────────────────────────────────────────
            float[] colWidths = { col * 0.06f, col * 0.40f, col * 0.14f, col * 0.14f, col * 0.12f, col * 0.14f };
            string[] colHeaders = { "Cant.", "Descripción", "Precio Unit.", "Exentas", "IVA 10%", "Total" };

            // Encabezado de tabla
            float xCol = margen;
            float rowH = 20f * escala;
            g.FillRectangle(brFondoHeader, margen, y, col, rowH);
            for (int i = 0; i < colHeaders.Length; i++)
            {
                g.DrawString(colHeaders[i], fBold, brBlancoSolido,
                    new RectangleF(xCol + 3 * escala, y + 2 * escala, colWidths[i] - 4 * escala, rowH - 4 * escala),
                    i == 0 ? sfCentro : (i == 1 ? sfIzq : sfDer));
                xCol += colWidths[i];
            }
            y += rowH;

            // Filas de productos
            bool esAlternada = false;
            decimal totalExentas = 0;
            decimal totalIva10   = 0;
            decimal totalGeneral = 0;

            foreach (var det in _venta.Detalles)
            {
                decimal subtotal = det.Subtotal;
                // IVA 10 % incluido en precio: base = subtotal / 1.10, iva = subtotal - base
                decimal baseImp  = Math.Round(subtotal / 1.10m, 0);
                decimal ivaCalc  = subtotal - baseImp;

                totalExentas += 0;      // Todos los ítems con IVA 10 %
                totalIva10   += ivaCalc;
                totalGeneral += subtotal;

                if (esAlternada)
                    g.FillRectangle(brFondoCol, margen, y, col, rowH);

                string nombre = det.ProductoNombre.Length > 50
                    ? det.ProductoNombre.Substring(0, 47) + "..."
                    : det.ProductoNombre;

                float[] valores = { 0f, 0f, 0f, 0f, 0f, 0f };
                string[] textos = {
                    det.Cantidad.ToString(),
                    nombre,
                    Gs(det.PrecioUnitario),
                    Gs(0),
                    Gs(ivaCalc),
                    Gs(subtotal)
                };

                xCol = margen;
                for (int i = 0; i < textos.Length; i++)
                {
                    g.DrawString(textos[i], fNormal, brNegro,
                        new RectangleF(xCol + 3 * escala, y + 2 * escala, colWidths[i] - 6 * escala, rowH - 4 * escala),
                        i == 0 ? sfCentro : (i == 1 ? sfIzq : sfDer));
                    xCol += colWidths[i];
                }

                // Borde inferior de fila
                g.DrawLine(pLinea, margen, y + rowH, W - margen, y + rowH);
                y       += rowH;
                esAlternada = !esAlternada;
            }

            // Borde exterior de tabla
            g.DrawRectangle(pBordeN, margen, y - rowH * _venta.Detalles.Count - rowH, col, rowH * (_venta.Detalles.Count + 1));
            y += 8f * escala;

            // ── 4. Totales ───────────────────────────────────────────────────
            float xTotalLabel = margen + col * 0.50f;
            float wLabel      = col * 0.30f;
            float xTotalVal   = margen + col * 0.80f;
            float wVal        = col * 0.20f;

            // Sub-totales de IVA
            DrawTotalRow(g, fNormal, brNegro, brFondoCol, pLinea, escala,
                xTotalLabel, y, wLabel, xTotalVal, wVal, rowH,
                "Exentas:", Gs(totalExentas), sfDer);
            y += rowH;

            DrawTotalRow(g, fNormal, brNegro, brFondoCol, pLinea, escala,
                xTotalLabel, y, wLabel, xTotalVal, wVal, rowH,
                "IVA 5 %:", Gs(0), sfDer);
            y += rowH;

            DrawTotalRow(g, fNormal, brNegro, brFondoCol, pLinea, escala,
                xTotalLabel, y, wLabel, xTotalVal, wVal, rowH,
                "IVA 10 %:", Gs(totalIva10), sfDer);
            y += rowH;

            // Línea separadora antes del total
            DibujarLineaH(g, pBorde, xTotalLabel, y, W - margen);
            y += 4f * escala;

            // TOTAL
            g.FillRectangle(brPrim, xTotalLabel, y, wLabel + wVal, rowH + 4 * escala);
            g.DrawString("TOTAL:", fTotalBig, brBlancoSolido,
                new RectangleF(xTotalLabel + 4 * escala, y, wLabel, rowH + 4 * escala), sfIzq);
            g.DrawString(Gs(totalGeneral), fTotalBig, brBlancoSolido,
                new RectangleF(xTotalVal, y, wVal - 4 * escala, rowH + 4 * escala), sfDer);
            y += rowH + 4 * escala;

            // Equivalencias del Total en USD y BRL
            try
            {
                var configEmp = new GestorConfigEmpresa().ObtenerConfig();
                decimal totalUSD = Math.Round(totalGeneral / configEmp.CotizacionUSD, 2);
                decimal totalBRL = Math.Round(totalGeneral / configEmp.CotizacionBRL, 2);
                string equivTexto = $"Equiv. Monedas: US$ {totalUSD:N2}  |  R$ {totalBRL:N2}";
                g.DrawString(equivTexto, fNormal, brGris,
                    new RectangleF(xTotalLabel, y + 2 * escala, wLabel + wVal, 14 * escala), sfDer);
                y += 16f * escala;
            }
            catch { }

            // Pagó / Vuelto
            y += 10f * escala;
            g.DrawString($"Pagó: {Gs(_montoRecibido)}     Cambio: {Gs(_vuelto)}", fNormal, brGris,
                new RectangleF(xTotalLabel, y, wLabel + wVal, 14 * escala), sfDer);

            try
            {
                var configEmp = new GestorConfigEmpresa().ObtenerConfig();
                string cotizacionTexto = $"Cotización del día: 1 USD = {Gs(configEmp.CotizacionUSD)}  |  1 BRL = {Gs(configEmp.CotizacionBRL)}";
                g.DrawString(cotizacionTexto, fSmall, brGris,
                    new RectangleF(margen, y, col * 0.50f, 14 * escala), sfIzq);
            }
            catch { }

            y += 18f * escala;

            // ── 5. Firmas ────────────────────────────────────────────────────
            y = H - margen - 60f * escala;
            float wFirma = col / 3f;
            string[] firmas = { "Firma Vendedor", "Sello Empresa", "Firma Cliente" };
            for (int i = 0; i < 3; i++)
            {
                float xF = margen + i * wFirma;
                DibujarLineaH(g, pLinea, xF + 10 * escala, y + 40 * escala, xF + wFirma - 10 * escala);
                g.DrawString(firmas[i], fSmall, brGris,
                    new RectangleF(xF, y + 42 * escala, wFirma, 14 * escala), sfCentro);
            }

            // ── 6. Pie de página ─────────────────────────────────────────────
            y = H - margen - 16f * escala;
            g.DrawString("¡Gracias por su compra! — BobPartsPy", fSmall, brGris,
                new RectangleF(0, y, W, 50 * escala), sfCentro);

            // Liberar recursos
            fEmpresa.Dispose(); fTitDoc.Dispose(); fNormal.Dispose(); fBold.Dispose();
            fSmall.Dispose(); fTotalBig.Dispose();
            brNegro.Dispose(); brGris.Dispose(); brPrim.Dispose(); brPrimDk.Dispose();
            brBlancoSolido.Dispose(); brFondoHeader.Dispose(); brFondoCol.Dispose();
            pLinea.Dispose(); pBorde.Dispose(); pBordeN.Dispose();
        }

        private void DrawTotalRow(Graphics g, Font f, SolidBrush brText, SolidBrush brFondo,
            Pen pLinea, float escala,
            float xLabel, float y, float wLabel,
            float xVal, float wVal, float rowH,
            string label, string valor, StringFormat sfVal)
        {
            g.FillRectangle(brFondo, xLabel, y, wLabel + wVal, rowH);
            g.DrawString(label, f, brText, new RectangleF(xLabel + 4 * escala, y, wLabel, rowH), sfVal);
            g.DrawString(valor, f, brText, new RectangleF(xVal, y, wVal - 4 * escala, rowH), sfVal);
            g.DrawLine(pLinea, xLabel, y + rowH, xLabel + wLabel + wVal, y + rowH);
        }

        private void DibujarLineaH(Graphics g, Pen pen, float x1, float y, float x2)
            => g.DrawLine(pen, x1, y, x2, y);

        private string Gs(decimal valor) => UIHelper.FormatearGuarani(valor);

        // ────────────────────────────────────────────────────────────────────
        // Eventos
        // ────────────────────────────────────────────────────────────────────

        private void PanelPagina_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            DibujarFactura(e.Graphics, 1f);
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            using (var pd = new PrintDocument())
            {
                pd.DocumentName = $"Factura_{_venta.NumFactura ?? _venta.Id.ToString()}";
                pd.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169); // 1/100 pulgada
                pd.DefaultPageSettings.Margins   = new Margins(20, 20, 20, 20);
                pd.PrintPage += PrintDocument_PrintPage;

                using (var ppd = new PrintPreviewDialog())
                {
                    ppd.Document      = pd;
                    ppd.Text          = $"Vista previa — Factura {_venta.NumFactura}";
                    ppd.Width         = 900;
                    ppd.Height        = 800;
                    ppd.StartPosition = FormStartPosition.CenterParent;
                    ppd.ShowDialog(this);
                }
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float escX  = e.MarginBounds.Width  / (float)PAGE_W;
            float escY  = e.MarginBounds.Height / (float)PAGE_H;
            float escala = Math.Min(escX, escY);

            e.Graphics.TranslateTransform(e.MarginBounds.Left, e.MarginBounds.Top);
            e.Graphics.ScaleTransform(escala, escala);

            DibujarFactura(e.Graphics, 1f);
            e.HasMorePages = false;
        }
    }
}
