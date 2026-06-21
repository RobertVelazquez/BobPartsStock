using System.Drawing;
using System.Windows.Forms;
using System.Globalization;

namespace BobPartsStock.Utilities
{
    public static class UIHelper
    {
        // Paleta de colores profesional - Diseño Moderno
        public static class Colores
        {
            // Colores principales - Azul moderno
            public static Color ColorPrimario = Color.FromArgb(33, 150, 243);          // Azul brillante
            public static Color ColorPrimarioOscuro = Color.FromArgb(21, 101, 192);    // Azul oscuro
            public static Color ColorPrimarioClaro = Color.FromArgb(227, 242, 253);    // Azul muy claro

            // Colores de estado
            public static Color ColorExito = Color.FromArgb(76, 175, 80);              // Verde
            public static Color ColorAdvertencia = Color.FromArgb(255, 152, 0);        // Naranja
            public static Color ColorError = Color.FromArgb(244, 67, 54);              // Rojo
            public static Color ColorInfo = Color.FromArgb(33, 150, 243);              // Azul info

            // Colores neutros
            public static Color ColorFondo = Color.FromArgb(245, 245, 245);            // Gris muy claro
            public static Color ColorFondoSecundario = Color.FromArgb(250, 250, 250);  // Blanco roto
            public static Color ColorTexto = Color.FromArgb(33, 33, 33);               // Gris oscuro
            public static Color ColorTextoClaro = Color.FromArgb(117, 117, 117);       // Gris medio
            public static Color ColorBorde = Color.FromArgb(224, 224, 224);            // Gris claro

            // Colores especiales
            public static Color ColorHover = Color.FromArgb(225, 245, 254);            // Azul hover
            public static Color ColorSeleccionado = Color.FromArgb(33, 150, 243);      // Azul selección
        }

        // ========== MONEDA: GUARANÍ PARAGUAYO ==========
        /// <summary>Cultura para el guaraní paraguayo (₲). Sin decimales, separador de miles con punto.</summary>
        public static readonly CultureInfo CulturaGuarani = CrearCulturaGuarani();

        private static CultureInfo CrearCulturaGuarani()
        {
            CultureInfo cultura = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            cultura.NumberFormat.CurrencySymbol = "₲";
            cultura.NumberFormat.CurrencyDecimalDigits = 0;
            cultura.NumberFormat.CurrencyGroupSeparator = ".";
            cultura.NumberFormat.CurrencyPositivePattern = 2; // ₲ N (símbolo espacio número)
            return cultura;
        }

        /// <summary>Formatea un valor decimal como Guaraní paraguayo. Ej: ₲ 125.000</summary>
        public static string FormatearGuarani(decimal valor)
        {
            return valor.ToString("C0", CulturaGuarani);
        }

        // Fuentes consistentes
        public static class Fuentes
        {
            public static Font TituloPrincipal = new Font("Segoe UI", 18, FontStyle.Bold);
            public static Font Titulo = new Font("Segoe UI", 14, FontStyle.Bold);
            public static Font TituloSecundario = new Font("Segoe UI", 12, FontStyle.Bold);
            public static Font Normal = new Font("Segoe UI", 10, FontStyle.Regular);
            public static Font NormalBold = new Font("Segoe UI", 10, FontStyle.Bold);
            public static Font Pequeño = new Font("Segoe UI", 9, FontStyle.Regular);
            public static Font BotonPequeno = new Font("Segoe UI", 8, FontStyle.Regular);
        }

        // ========== ESTILOS DE BOTONES ==========
        public static void EstilizarBotonPrimario(Button btn)
        {
            btn.BackColor = Colores.ColorPrimario;
            btn.ForeColor = Color.White;
            btn.Font = Fuentes.BotonPequeno;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Colores.ColorPrimarioOscuro;
            btn.FlatAppearance.MouseOverBackColor = Colores.ColorPrimarioOscuro;
            btn.Padding = new Padding(0);
            btn.Height = 32;
        }

        public static void EstilizarBotonSecundario(Button btn)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = Colores.ColorPrimario;
            btn.Font = Fuentes.BotonPequeno;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Colores.ColorPrimario;
            btn.FlatAppearance.MouseDownBackColor = Colores.ColorPrimarioClaro;
            btn.FlatAppearance.MouseOverBackColor = Colores.ColorPrimarioClaro;
            
            btn.Height = 32;
        }

        public static void EstilizarBotonDanger(Button btn)
        {
            btn.BackColor = Colores.ColorError;
            btn.ForeColor = Color.White;
            btn.Font = Fuentes.BotonPequeno;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(211, 47, 47);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 47, 47);
            btn.Padding = new Padding(0);
            btn.Height = 32;
        }

        public static void EstilizarBotonExito(Button btn)
        {
            btn.BackColor = Colores.ColorExito;
            btn.ForeColor = Color.White;
            btn.Font = Fuentes.BotonPequeno;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(56, 142, 60);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 142, 60);
            btn.Padding = new Padding(0);
            btn.Height = 32;
        }

        // ========== ESTILOS DE DATAGRIDVIEW ==========
        public static void EstilizarDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Colores.ColorFondo;
            dgv.GridColor = Colores.ColorBorde;
            dgv.BorderStyle = BorderStyle.None;

            // Estilo de celdas
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Colores.ColorTexto;
            dgv.DefaultCellStyle.Font = Fuentes.Normal;
            dgv.DefaultCellStyle.Padding = new Padding(8);
            dgv.DefaultCellStyle.SelectionBackColor = Colores.ColorHover;
            dgv.DefaultCellStyle.SelectionForeColor = Colores.ColorTexto;

            // Estilo de encabezados
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Colores.ColorPrimario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = Fuentes.NormalBold;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Altura de celdas y filas auto-adaptativa
            dgv.RowTemplate.Height = 35;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;

            // Filas alternas
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Colores.ColorFondoSecundario;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Colores.ColorTexto;

            // Selección
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
        }

        // ========== ESTILOS DE TEXTBOX ==========
        public static void EstilizarTextBox(TextBox txt)
        {
            txt.BackColor = Color.White;
            txt.ForeColor = Colores.ColorTexto;
            txt.Font = Fuentes.Normal;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Height = 32;
        }

        public static void EstilizarComboBox(ComboBox cmb)
        {
            cmb.BackColor = Color.White;
            cmb.ForeColor = Colores.ColorTexto;
            cmb.Font = Fuentes.Normal;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Height = 32;
        }

        // ========== ESTILOS DE LABELS ==========
        public static void EstilizarLabel(Label lbl, TipoLabel tipo = TipoLabel.Normal)
        {
            lbl.Font = Fuentes.Normal;
            lbl.ForeColor = Colores.ColorTexto;
            lbl.AutoSize = true;

            switch (tipo)
            {
                case TipoLabel.Titulo:
                    lbl.Font = Fuentes.Titulo;
                    break;
                case TipoLabel.TituloSecundario:
                    lbl.Font = Fuentes.TituloSecundario;
                    break;
                case TipoLabel.Importante:
                    lbl.Font = Fuentes.NormalBold;
                    break;
                case TipoLabel.Error:
                    lbl.ForeColor = Colores.ColorError;
                    lbl.Font = Fuentes.NormalBold;
                    break;
                case TipoLabel.Exito:
                    lbl.ForeColor = Colores.ColorExito;
                    lbl.Font = Fuentes.NormalBold;
                    break;
            }
        }

        public enum TipoLabel
        {
            Normal,
            Titulo,
            TituloSecundario,
            Importante,
            Error,
            Exito
        }

        // ========== ESTILOS DE PANELES ==========
        public static Panel CrearPanelEncabezado()
        {
            Panel panel = new Panel();
            panel.BackColor = Colores.ColorPrimario;
            panel.Dock = DockStyle.Top;
            panel.Height = 70;
            panel.Padding = new Padding(20);
            return panel;
        }

        public static Panel CrearPanelInfo()
        {
            Panel panel = new Panel();
            panel.BackColor = Colores.ColorPrimarioClaro;
            panel.Dock = DockStyle.Top;
            panel.Height = 80;
            panel.Padding = new Padding(20);
            panel.BorderStyle = BorderStyle.None;
            return panel;
        }

        public static Panel CrearPanelBotones()
        {
            Panel panel = new Panel();
            panel.BackColor = Colores.ColorFondo;
            panel.Dock = DockStyle.Bottom;
            panel.Height = 60;
            panel.Padding = new Padding(15);
            return panel;
        }

        public static Panel CrearPanelLateral()
        {
            Panel panel = new Panel();
            panel.BackColor = Colores.ColorFondoSecundario;
            panel.Dock = DockStyle.Left;
            panel.Width = 250;
            panel.Padding = new Padding(15);
            return panel;
        }

        // ========== ESTILOS DE FORMULARIOS ==========
        public static void EstilizarFormulario(Form form)
        {
            form.BackColor = Colores.ColorFondo;
            form.Font = Fuentes.Normal;
            form.ForeColor = Colores.ColorTexto;
            form.StartPosition = FormStartPosition.CenterParent;

            try
            {
                string iconPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "app_icon.ico");
                if (System.IO.File.Exists(iconPath))
                {
                    form.Icon = new Icon(iconPath);
                }
            }
            catch { }
        }

        public static void EstilizarFormularioModal(Form form)
        {
            EstilizarFormulario(form);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ShowInTaskbar = false;
        }

        // ========== UTILIDADES DE SOMBRA Y EFECTOS ==========
        public static void AgregarSombraPanel(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.ForeColor = Colores.ColorTexto;
        }

        public static void AgregarSombraLabel(Label lbl)
        {
            lbl.AutoSize = true;
            lbl.ForeColor = Colores.ColorTexto;
        }
    }
}
