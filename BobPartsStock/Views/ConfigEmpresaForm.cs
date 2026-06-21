using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Data.SQLite;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    /// <summary>
    /// Formulario de edición de los datos del emisor para la factura.
    /// Solo accesible por el rol Administrador.
    /// </summary>
    public class ConfigEmpresaForm : Form
    {
        private readonly GestorConfigEmpresa _gestor = new GestorConfigEmpresa();

        private TextBox txtNombre;
        private TextBox txtRUC;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtTimbrado;
        private TextBox txtInicioVig;
        private TextBox txtFinVig;
        private NumericUpDown numFacturaActual;
        private NumericUpDown numCotizacionUSD;
        private NumericUpDown numCotizacionBRL;
        private CheckBox chkBackupAuto;
        private TextBox txtBackupRuta;
        private Button btnBuscarBackupRuta;
        private Button btnBackupManual;

        public ConfigEmpresaForm()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.Text            = "⚙️ Configuración de Empresa";
            this.Size            = new Size(1100, 780);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.ShowInTaskbar   = false;
            this.BackColor       = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormularioModal(this);

            // Encabezado
            Panel panelHeader = UIHelper.CrearPanelEncabezado();
            Label lblTitulo = new Label
            {
                Text      = "⚙️ Datos de la Empresa Emisora",
                Font      = UIHelper.Fuentes.Titulo,
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(20, 18)
            };
            panelHeader.Controls.Add(lblTitulo);

            // Panel de contenido con scroll
            Panel panelContenido = new Panel
            {
                Dock       = DockStyle.Fill,
                AutoScroll = true,
                Padding    = new Padding(20),
                BackColor  = UIHelper.Colores.ColorFondo
            };

            // Contenedor principal centrado
            Panel containerCenter = new Panel
            {
                Size      = new Size(960, 650),
                BackColor = Color.Transparent
            };

            // ── Tarjeta 1: Datos de la Empresa y Timbrado ────────────────────────
            Panel card1 = new Panel
            {
                Size      = new Size(460, 440),
                Location  = new Point(0, 0),
                BackColor = Color.White
            };
            card1.Paint += (s, ev) =>
            {
                using (Pen pen = new Pen(UIHelper.Colores.ColorBorde, 1))
                {
                    ev.Graphics.DrawRectangle(pen, 0, 0, card1.Width - 1, card1.Height - 1);
                }
            };

            Panel accent1 = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 5,
                BackColor = UIHelper.Colores.ColorPrimario
            };
            card1.Controls.Add(accent1);

            Label lblTitle1 = new Label
            {
                Text      = "🏢 Datos Generales y Fiscales",
                Font      = UIHelper.Fuentes.TituloSecundario,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, 15),
                AutoSize  = true
            };
            card1.Controls.Add(lblTitle1);

            Panel sep1 = new Panel
            {
                Location  = new Point(20, 48),
                Size      = new Size(420, 1),
                BackColor = UIHelper.Colores.ColorBorde
            };
            card1.Controls.Add(sep1);

            txtNombre    = AgregarCampoTexto(card1, "Nombre de Empresa *",     70);
            txtRUC       = AgregarCampoTexto(card1, "RUC *",                  120);
            txtDireccion = AgregarCampoTexto(card1, "Dirección",              170);
            txtTelefono  = AgregarCampoTexto(card1, "Teléfono",               220);
            txtTimbrado  = AgregarCampoTexto(card1, "N° de Timbrado",         270);
            txtInicioVig = AgregarCampoTexto(card1, "Vigencia (inicio)",      320);
            txtFinVig    = AgregarCampoTexto(card1, "Vigencia (fin)",         370);

            Label lblAyuda = new Label
            {
                Text      = "* Campos obligatorios para emitir facturas.",
                Font      = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                Location  = new Point(20, 412),
                AutoSize  = true
            };
            card1.Controls.Add(lblAyuda);

            // ── Tarjeta 2: Numeración y Cotizaciones ────────────────────────────
            Panel card2 = new Panel
            {
                Size      = new Size(460, 440),
                Location  = new Point(500, 0),
                BackColor = Color.White
            };
            card2.Paint += (s, ev) =>
            {
                using (Pen pen = new Pen(UIHelper.Colores.ColorBorde, 1))
                {
                    ev.Graphics.DrawRectangle(pen, 0, 0, card2.Width - 1, card2.Height - 1);
                }
            };

            Panel accent2 = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 5,
                BackColor = UIHelper.Colores.ColorExito
            };
            card2.Controls.Add(accent2);

            Label lblTitle2 = new Label
            {
                Text      = "💲 Numeración y Cotizaciones",
                Font      = UIHelper.Fuentes.TituloSecundario,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, 15),
                AutoSize  = true
            };
            card2.Controls.Add(lblTitle2);

            Panel sep2 = new Panel
            {
                Location  = new Point(20, 48),
                Size      = new Size(420, 1),
                BackColor = UIHelper.Colores.ColorBorde
            };
            card2.Controls.Add(sep2);

            Label lblDesc2 = new Label
            {
                Text      = "Configure la numeración de las facturas correlativas y el tipo de cambio oficial para las conversiones automáticas en los cobros.",
                Font      = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                Location  = new Point(20, 65),
                Size      = new Size(420, 45)
            };
            card2.Controls.Add(lblDesc2);

            numFacturaActual = AgregarCampoNumerico(card2, "Próxima Factura N°:",  125, 1, 9999999, 1);
            numCotizacionUSD = AgregarCampoNumerico(card2, "Cotización 1 USD = ₲:", 185, 1, 100000, 7500);
            numCotizacionBRL = AgregarCampoNumerico(card2, "Cotización 1 BRL = ₲:", 245, 1, 100000, 1400);

            // Panel de información / ayuda sobre cotizaciones
            Panel panelInfo = new Panel
            {
                Location  = new Point(20, 310),
                Size      = new Size(420, 110),
                BackColor = UIHelper.Colores.ColorPrimarioClaro
            };
            panelInfo.Paint += (s, ev) =>
            {
                using (Pen pen = new Pen(UIHelper.Colores.ColorPrimario, 1))
                {
                    // Left border highlight
                    using (SolidBrush b = new SolidBrush(UIHelper.Colores.ColorPrimario))
                    {
                        ev.Graphics.FillRectangle(b, 0, 0, 4, panelInfo.Height);
                    }
                }
            };

            Label lblInfoIcon = new Label
            {
                Text      = "💡",
                Font      = new Font("Segoe UI", 12, FontStyle.Bold),
                Location  = new Point(15, 15),
                AutoSize  = true
            };
            Label lblInfoText = new Label
            {
                Text      = "Las cotizaciones aquí definidas se utilizarán de manera global en el módulo de facturación rápida (Nueva Venta). Esto permitirá al cajero calcular el vuelto correspondiente en Guaraníes, Dólares y Reales de forma automática y precisa.",
                Font      = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(45, 15),
                Size      = new Size(360, 85)
            };
            panelInfo.Controls.Add(lblInfoIcon);
            panelInfo.Controls.Add(lblInfoText);
            card2.Controls.Add(panelInfo);

            containerCenter.Controls.Add(card1);
            containerCenter.Controls.Add(card2);

            // ── Tarjeta 3: Copia de Seguridad (Backup) ─────────────────────────
            Panel card3 = new Panel
            {
                Size      = new Size(960, 180),
                Location  = new Point(0, 460),
                BackColor = Color.White
            };
            card3.Paint += (s, ev) =>
            {
                using (Pen pen = new Pen(UIHelper.Colores.ColorBorde, 1))
                {
                    ev.Graphics.DrawRectangle(pen, 0, 0, card3.Width - 1, card3.Height - 1);
                }
            };

            Panel accent3 = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 5,
                BackColor = Color.FromArgb(0, 122, 204)
            };
            card3.Controls.Add(accent3);

            Label lblTitle3 = new Label
            {
                Text      = "💾 Copias de Seguridad (Backup)",
                Font      = UIHelper.Fuentes.TituloSecundario,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, 15),
                AutoSize  = true
            };
            card3.Controls.Add(lblTitle3);

            Panel sep3 = new Panel
            {
                Location  = new Point(20, 48),
                Size      = new Size(920, 1),
                BackColor = UIHelper.Colores.ColorBorde
            };
            card3.Controls.Add(sep3);

            chkBackupAuto = new CheckBox
            {
                Text      = "Hacer copia de seguridad automática al iniciar la app cada día",
                Font      = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, 65),
                AutoSize  = true
            };
            card3.Controls.Add(chkBackupAuto);

            Label lblRuta = new Label
            {
                Text      = "Carpeta de destino:",
                Font      = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, 105),
                AutoSize  = true
            };
            card3.Controls.Add(lblRuta);

            txtBackupRuta = new TextBox
            {
                Location = new Point(185, 100),
                Width    = 520,
                ReadOnly = true
            };
            UIHelper.EstilizarTextBox(txtBackupRuta);
            card3.Controls.Add(txtBackupRuta);

            btnBuscarBackupRuta = new Button
            {
                Text   = "📂 Seleccionar Carpeta...",
                Location = new Point(715, 98),
                Width  = 160,
                Height = 32
            };
            UIHelper.EstilizarBotonSecundario(btnBuscarBackupRuta);
            btnBuscarBackupRuta.Click += BtnBuscarBackupRuta_Click;
            card3.Controls.Add(btnBuscarBackupRuta);

            btnBackupManual = new Button
            {
                Text   = "⚙️ Copia Manual Ahora...",
                Location = new Point(715, 138),
                Width  = 160,
                Height = 32
            };
            UIHelper.EstilizarBotonExito(btnBackupManual);
            btnBackupManual.Click += BtnBackupManual_Click;
            card3.Controls.Add(btnBackupManual);

            containerCenter.Controls.Add(card3);
            panelContenido.Controls.Add(containerCenter);

            // Centrar dinámicamente el contenedor en base al tamaño de la pantalla
            panelContenido.SizeChanged += (s, e) =>
            {
                int x = Math.Max(20, (panelContenido.Width - containerCenter.Width) / 2);
                int y = Math.Max(20, (panelContenido.Height - containerCenter.Height) / 2);
                containerCenter.Location = new Point(x, y);
            };

            // Panel de botones
            Panel panelBotones = UIHelper.CrearPanelBotones();
            panelBotones.Height = 55;

            Button btnCancelar = new Button
            {
                Text   = "✕ Cancelar",
                Width  = 110,
                Height = 36
            };
            UIHelper.EstilizarBotonSecundario(btnCancelar);
            btnCancelar.Click += (s, e) => this.Close();

            Button btnGuardar = new Button
            {
                Text   = "💾 Guardar Cambios",
                Width  = 160,
                Height = 36
            };
            UIHelper.EstilizarBotonPrimario(btnGuardar);
            btnGuardar.Click += BtnGuardar_Click;

            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Controls.Add(btnCancelar);

            panelBotones.Resize += (s, e) =>
            {
                btnCancelar.Location = new Point(panelBotones.Width - btnCancelar.Width - 30, (panelBotones.Height - btnCancelar.Height) / 2);
                btnGuardar.Location  = new Point(btnCancelar.Left - btnGuardar.Width - 10, (panelBotones.Height - btnGuardar.Height) / 2);
            };

            this.Controls.Add(panelContenido);
            this.Controls.Add(panelBotones);
            this.Controls.Add(panelHeader);
        }

        // ── Helpers de UI ────────────────────────────────────────────────────

        private TextBox AgregarCampoTexto(Panel card, string labelText, int y)
        {
            Label lbl = new Label
            {
                Text      = labelText,
                Font      = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, y + 5),
                AutoSize  = true
            };

            TextBox txt = new TextBox
            {
                Location = new Point(185, y),
                Width    = 255,
                Font     = UIHelper.Fuentes.Normal
            };
            UIHelper.EstilizarTextBox(txt);

            card.Controls.Add(lbl);
            card.Controls.Add(txt);
            return txt;
        }

        private NumericUpDown AgregarCampoNumerico(Panel card, string labelText, int y, decimal min, decimal max, decimal val)
        {
            Label lbl = new Label
            {
                Text      = labelText,
                Font      = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                Location  = new Point(20, y + 5),
                AutoSize  = true
            };

            NumericUpDown num = new NumericUpDown
            {
                Location = new Point(185, y),
                Width    = 255,
                Font     = UIHelper.Fuentes.Normal,
                Minimum  = min,
                Maximum  = max,
                Value    = val
            };
            num.Height = 32;

            card.Controls.Add(lbl);
            card.Controls.Add(num);
            return num;
        }

        // ── Carga y guardado ─────────────────────────────────────────────────

        private void CargarDatos()
        {
            try
            {
                var cfg = _gestor.ObtenerConfig();
                txtNombre.Text        = cfg.NombreEmpresa;
                txtRUC.Text           = cfg.RUC;
                txtDireccion.Text     = cfg.Direccion;
                txtTelefono.Text      = cfg.Telefono;
                txtTimbrado.Text      = cfg.NumTimbrado;
                txtInicioVig.Text     = cfg.InicioTimbrado;
                txtFinVig.Text        = cfg.FinTimbrado;
                numFacturaActual.Value = Math.Max(1, cfg.NumFacturaActual);
                numCotizacionUSD.Value = Math.Max(1, cfg.CotizacionUSD);
                numCotizacionBRL.Value = Math.Max(1, cfg.CotizacionBRL);
                chkBackupAuto.Checked = cfg.BackupAuto;
                txtBackupRuta.Text    = cfg.BackupRuta;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuración: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de la empresa es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (chkBackupAuto.Checked && string.IsNullOrWhiteSpace(txtBackupRuta.Text))
            {
                MessageBox.Show("Si activa el backup automático, debe seleccionar una carpeta de destino.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnBuscarBackupRuta.Focus();
                return;
            }

            try
            {
                var cfg = new ConfigEmpresa
                {
                    NombreEmpresa    = txtNombre.Text.Trim(),
                    RUC              = txtRUC.Text.Trim(),
                    Direccion        = txtDireccion.Text.Trim(),
                    Telefono         = txtTelefono.Text.Trim(),
                    NumTimbrado      = txtTimbrado.Text.Trim(),
                    InicioTimbrado   = txtInicioVig.Text.Trim(),
                    FinTimbrado      = txtFinVig.Text.Trim(),
                    NumFacturaActual = (int)numFacturaActual.Value,
                    CotizacionUSD    = numCotizacionUSD.Value,
                    CotizacionBRL    = numCotizacionBRL.Value,
                    BackupRuta       = txtBackupRuta.Text.Trim(),
                    BackupAuto       = chkBackupAuto.Checked,
                    BackupUltimaFecha = _gestor.ObtenerConfig().BackupUltimaFecha
                };

                _gestor.GuardarConfig(cfg);
                MessageBox.Show("✅ Configuración guardada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBuscarBackupRuta_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Seleccione la carpeta donde se guardarán las copias de seguridad de la base de datos";
                fbd.ShowNewFolderButton = true;
                if (!string.IsNullOrWhiteSpace(txtBackupRuta.Text) && System.IO.Directory.Exists(txtBackupRuta.Text))
                {
                    fbd.SelectedPath = txtBackupRuta.Text;
                }
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtBackupRuta.Text = fbd.SelectedPath;
                }
            }
        }

        private void BtnBackupManual_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBackupRuta.Text))
                {
                    MessageBox.Show("Por favor, seleccione una carpeta de destino para el backup.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!System.IO.Directory.Exists(txtBackupRuta.Text))
                {
                    System.IO.Directory.CreateDirectory(txtBackupRuta.Text);
                }

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string archivoDestino = System.IO.Path.Combine(txtBackupRuta.Text, $"bobparts_backup_{timestamp}.db");

                SQLiteConnection.ClearAllPools();
                using (var source = new SQLiteConnection(DatabaseHelper.ConnectionString))
                using (var destination = new SQLiteConnection($"Data Source={archivoDestino};Version=3;"))
                {
                    source.Open();
                    destination.Open();
                    source.BackupDatabase(destination, "main", "main", -1, null, 0);
                }

                MessageBox.Show($"✅ Copia de seguridad manual creada con éxito en:\n{archivoDestino}", "Copia Realizada",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar la copia de seguridad manual: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
