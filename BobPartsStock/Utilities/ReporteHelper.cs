using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace BobPartsStock.Utilities
{
    /// <summary>
    /// Helper genérico para exportar cualquier DataGridView a Excel (.xlsx) o PDF.
    /// </summary>
    public static class ReporteHelper
    {
        // Colores primarios del sistema
        private static readonly string HEX_HEADER_DARK  = "1565C0"; // Azul encabezado
        private static readonly string HEX_HEADER_COL   = "1976D2"; // Azul columnas
        private static readonly string HEX_ROW_ALT      = "F3F8FF"; // Fila alternada

        // ──────────────────────────────────────────────────────────────────────
        // EXCEL
        // ──────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Exporta el contenido visible de un DataGridView a un archivo .xlsx.
        /// Muestra SaveFileDialog y ofrece abrir el archivo al finalizar.
        /// </summary>
        public static void ExportarExcel(DataGridView dgv, string titulo)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title    = "Guardar reporte como Excel";
                dlg.Filter   = "Excel (*.xlsx)|*.xlsx";
                dlg.FileName = $"{Sanitizar(titulo)}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var wb = new XLWorkbook())
                    {
                        string nombreHoja = titulo.Length > 31 ? titulo.Substring(0, 31) : titulo;
                        var ws = wb.Worksheets.Add(nombreHoja);

                        int numCols = ColsVisibles(dgv);

                        // ── Fila 1: Título del reporte ────────────────────────
                        ws.Range(1, 1, 1, numCols).Merge();
                        var celdaTitulo = ws.Cell(1, 1);
                        celdaTitulo.Value = titulo;
                        celdaTitulo.Style.Font.Bold      = true;
                        celdaTitulo.Style.Font.FontSize  = 14;
                        celdaTitulo.Style.Font.FontColor = XLColor.White;
                        celdaTitulo.Style.Fill.BackgroundColor = XLColor.FromHtml(HEX_HEADER_DARK);
                        celdaTitulo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        celdaTitulo.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Center;
                        ws.Row(1).Height = 30;

                        // ── Fila 2: Fecha de generación ───────────────────────
                        ws.Range(2, 1, 2, numCols).Merge();
                        var celdaFecha = ws.Cell(2, 1);
                        celdaFecha.Value = $"Generado: {DateTime.Now:dd/MM/yyyy  HH:mm}   |   BobPartsStock";
                        celdaFecha.Style.Font.Italic    = true;
                        celdaFecha.Style.Font.FontSize  = 9;
                        celdaFecha.Style.Font.FontColor = XLColor.FromHtml("555555");
                        celdaFecha.Style.Fill.BackgroundColor = XLColor.FromHtml("ECEFF1");
                        celdaFecha.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // ── Fila 3: Encabezados de columna ────────────────────
                        int col = 1;
                        foreach (DataGridViewColumn dgvCol in dgv.Columns)
                        {
                            if (!dgvCol.Visible) continue;
                            var c = ws.Cell(3, col);
                            c.Value = dgvCol.HeaderText;
                            c.Style.Font.Bold      = true;
                            c.Style.Font.FontColor = XLColor.White;
                            c.Style.Fill.BackgroundColor = XLColor.FromHtml(HEX_HEADER_COL);
                            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            c.Style.Border.BottomBorder  = XLBorderStyleValues.Medium;
                            c.Style.Border.BottomBorderColor = XLColor.White;
                            col++;
                        }
                        ws.Row(3).Height = 22;

                        // ── Filas de datos (desde fila 4) ─────────────────────
                        int fila = 4;
                        bool par = false;
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (row.IsNewRow) continue;
                            col = 1;
                            foreach (DataGridViewColumn dgvCol in dgv.Columns)
                            {
                                if (!dgvCol.Visible) continue;
                                var val = row.Cells[dgvCol.Index].FormattedValue?.ToString() ?? "";
                                var c = ws.Cell(fila, col);
                                c.Value = val;
                                if (par)
                                    c.Style.Fill.BackgroundColor = XLColor.FromHtml(HEX_ROW_ALT);
                                col++;
                            }
                            par = !par;
                            fila++;
                        }

                        // ── Borde exterior y ajuste de columnas ───────────────
                        if (fila > 4)
                        {
                            var tabla = ws.Range(3, 1, fila - 1, numCols);
                            tabla.Style.Border.OutsideBorder      = XLBorderStyleValues.Medium;
                            tabla.Style.Border.OutsideBorderColor = XLColor.FromHtml(HEX_HEADER_DARK);
                            tabla.Style.Border.InsideBorder       = XLBorderStyleValues.Thin;
                            tabla.Style.Border.InsideBorderColor  = XLColor.FromHtml("CFD8DC");
                        }

                        ws.Columns().AdjustToContents(minWidth: 10, maxWidth: 60);
                        wb.SaveAs(dlg.FileName);
                    }

                    AbrirArchivo(dlg.FileName, "Excel");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar Excel:\n{ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // PDF
        // ──────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Exporta el contenido visible de un DataGridView a un archivo .pdf.
        /// Muestra SaveFileDialog y ofrece abrir el archivo al finalizar.
        /// </summary>
        public static void ExportarPDF(DataGridView dgv, string titulo)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title    = "Guardar reporte como PDF";
                dlg.Filter   = "PDF (*.pdf)|*.pdf";
                dlg.FileName = $"{Sanitizar(titulo)}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    int numCols = ColsVisibles(dgv);
                    if (numCols == 0) return;

                    // Landscape si hay más de 5 columnas visibles
                    Rectangle tamanio = numCols > 5
                        ? PageSize.A4.Rotate()
                        : PageSize.A4;

                    var doc    = new Document(tamanio, 25f, 25f, 40f, 25f);
                    var stream = new FileStream(dlg.FileName, FileMode.Create);
                    var writer = PdfWriter.GetInstance(doc, stream);

                    // Pie de página con número de página
                    writer.PageEvent = new PiePaginaPDF(titulo);

                    doc.Open();

                    // ── Fuentes ───────────────────────────────────────────────
                    var fTitulo  = FontFactory.GetFont(FontFactory.HELVETICA_BOLD,  16, new BaseColor(21, 101, 192));
                    var fFecha   = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8, new BaseColor(120, 120, 120));
                    var fHeader  = FontFactory.GetFont(FontFactory.HELVETICA_BOLD,    9, BaseColor.WHITE);
                    var fDato    = FontFactory.GetFont(FontFactory.HELVETICA,         8, new BaseColor(33, 33, 33));

                    // ── Título y fecha ────────────────────────────────────────
                    doc.Add(new Paragraph(titulo, fTitulo)
                    {
                        Alignment    = Element.ALIGN_CENTER,
                        SpacingAfter = 3
                    });
                    doc.Add(new Paragraph(
                        $"Generado: {DateTime.Now:dd/MM/yyyy  HH:mm}    |    BobPartsStock", fFecha)
                    {
                        Alignment    = Element.ALIGN_CENTER,
                        SpacingAfter = 12
                    });

                    // ── Tabla ─────────────────────────────────────────────────
                    var tabla = new PdfPTable(numCols);
                    tabla.WidthPercentage = 100;
                    tabla.SpacingBefore  = 6;

                    var colorHeader = new BaseColor(25, 118, 210);   // Azul
                    var colorAlt    = new BaseColor(232, 240, 254);  // Azul muy claro
                    var colorBorde  = new BaseColor(189, 189, 189);

                    // Encabezados
                    foreach (DataGridViewColumn dgvCol in dgv.Columns)
                    {
                        if (!dgvCol.Visible) continue;
                        var cell = new PdfPCell(new Phrase(dgvCol.HeaderText, fHeader))
                        {
                            BackgroundColor    = colorHeader,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            VerticalAlignment  = Element.ALIGN_MIDDLE,
                            Padding            = 6f,
                            BorderColor        = colorBorde,
                            BorderWidth        = 0.5f
                        };
                        tabla.AddCell(cell);
                    }

                    // Filas de datos
                    bool filaPar = false;
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        foreach (DataGridViewColumn dgvCol in dgv.Columns)
                        {
                            if (!dgvCol.Visible) continue;
                            var val  = row.Cells[dgvCol.Index].FormattedValue?.ToString() ?? "";
                            bool num = EsNumerico(val);
                            var cell = new PdfPCell(new Phrase(val, fDato))
                            {
                                BackgroundColor    = filaPar ? colorAlt : BaseColor.WHITE,
                                HorizontalAlignment = num ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT,
                                Padding            = 4.5f,
                                BorderColor        = colorBorde,
                                BorderWidth        = 0.4f
                            };
                            tabla.AddCell(cell);
                        }
                        filaPar = !filaPar;
                    }

                    doc.Add(tabla);
                    doc.Close();

                    AbrirArchivo(dlg.FileName, "PDF");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar PDF:\n{ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // Privados
        // ──────────────────────────────────────────────────────────────────────
        private static int ColsVisibles(DataGridView dgv)
        {
            int n = 0;
            foreach (DataGridViewColumn c in dgv.Columns)
                if (c.Visible) n++;
            return n;
        }

        private static string Sanitizar(string nombre)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                nombre = nombre.Replace(c.ToString(), "_");
            return nombre.Replace(' ', '_');
        }

        private static bool EsNumerico(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;
            // Quitar símbolos de moneda y separadores comunes
            val = val.Replace("₲", "").Replace("$", "")
                     .Replace(".", "").Replace(",", "")
                     .Replace(" ", "").Trim();
            return decimal.TryParse(val, out _) && val.Length > 0;
        }

        private static void AbrirArchivo(string path, string tipo)
        {
            if (MessageBox.Show(
                $"✅ {tipo} exportado correctamente.\n\n¿Deseas abrirlo ahora?",
                $"Exportar {tipo}", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
                catch { /* El usuario puede abrir manualmente */ }
            }
        }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Pie de página para PDF
    // ──────────────────────────────────────────────────────────────────────────
    internal class PiePaginaPDF : PdfPageEventHelper
    {
        private readonly string _titulo;
        private PdfContentByte _cb;
        private PdfTemplate _plantilla;

        public PiePaginaPDF(string titulo) { _titulo = titulo; }

        public override void OnOpenDocument(PdfWriter writer, Document doc)
        {
            _cb       = writer.DirectContent;
            _plantilla = _cb.CreateTemplate(30, 16);
        }

        public override void OnEndPage(PdfWriter writer, Document doc)
        {
            var fPie = FontFactory.GetFont(FontFactory.HELVETICA, 7, new BaseColor(120, 120, 120));
            float x  = doc.Left;
            float y  = doc.Bottom - 15;
            float w  = doc.Right - doc.Left;

            // Texto izquierda
            _cb.BeginText();
            _cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7);
            _cb.SetColorFill(new BaseColor(150, 150, 150));
            _cb.SetTextMatrix(x, y);
            _cb.ShowText($"BobPartsStock  |  {_titulo}");
            _cb.EndText();

            // Número de página derecha
            string pag = $"Página {writer.PageNumber} de ";
            _cb.BeginText();
            _cb.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7);
            _cb.SetColorFill(new BaseColor(150, 150, 150));
            float xPag = doc.Right - 60;
            _cb.SetTextMatrix(xPag, y);
            _cb.ShowText(pag);
            _cb.EndText();
            _cb.AddTemplate(_plantilla, xPag + BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false).GetWidthPoint(pag, 7), y);
        }

        public override void OnCloseDocument(PdfWriter writer, Document doc)
        {
            _plantilla.BeginText();
            _plantilla.SetFontAndSize(BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false), 7);
            _plantilla.SetColorFill(new BaseColor(150, 150, 150));
            _plantilla.SetTextMatrix(0, 0);
            _plantilla.ShowText(writer.PageNumber.ToString());
            _plantilla.EndText();
        }
    }
}
