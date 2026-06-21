using System;
using System.Drawing;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public class CobroVueltoForm : Form
    {
        private readonly decimal totalVenta;
        private decimal cotizacionUSD = 7500;
        private decimal cotizacionBRL = 1400;

        private Label lblVueltoValor;
        private Label lblVueltoEquiv;
        private TextBox txtRecibido;
        private TextBox txtRecibidoUSD;
        private TextBox txtRecibidoBRL;
        private Label lblUSDInfo; // Información del monto ingresado
        private RadioButton rbGuarani;
        private RadioButton rbDolar;
        private RadioButton rbReal;

        private Button btnConfirmar;
        private Button btnCancelar;
        private Label lblEstado;

        /// <summary>
        /// Resultado: true si la venta fue confirmada, false si fue cancelada.
        /// </summary>
        public bool VentaConfirmada { get; private set; } = false;

        /// <summary>Monto entregado por el cliente en Guaraníes.</summary>
        public decimal MontoRecibido { get; private set; } = 0;

        /// <summary>Vuelto devuelto al cliente en Guaraníes.</summary>
        public decimal Vuelto { get; private set; } = 0;

        public CobroVueltoForm(decimal totalVenta)
        {
            this.totalVenta = totalVenta;
            try
            {
                var config = new GestorConfigEmpresa().ObtenerConfig();
                if (config.CotizacionUSD > 0) this.cotizacionUSD = config.CotizacionUSD;
                if (config.CotizacionBRL > 0) this.cotizacionBRL = config.CotizacionBRL;
            }
            catch { /* Usar valores predeterminados */ }
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "💵 Cobro y Vuelto";
            this.Size = new Size(460, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.BackColor = UIHelper.Colores.ColorFondo;
            this.Font = UIHelper.Fuentes.Normal;

            // ── Encabezado ──────────────────────────────────────────────
            Panel panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = UIHelper.Colores.ColorPrimario
            };

            Label lblTitulo = new Label
            {
                Text = "💵 Cobro y Vuelto",
                Font = UIHelper.Fuentes.Titulo,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            panelHeader.Controls.Add(lblTitulo);

            // ── Cuerpo ───────────────────────────────────────────────────
            Panel panelCuerpo = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 15, 30, 15),
                BackColor = UIHelper.Colores.ColorFondo
            };

            // Total a cobrar
            Label lblTotalLeyenda = new Label
            {
                Text = "Total a cobrar:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                AutoSize = true,
                Location = new Point(30, 10)
            };

            Label lblTotalValor = new Label
            {
                Text = UIHelper.FormatearGuarani(totalVenta) + $"\nUS$ {(totalVenta / cotizacionUSD):N2}  |  R$ {(totalVenta / cotizacionBRL):N2}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorPrimario,
                AutoSize = true,
                Location = new Point(30, 28)
            };

            // Separador
            Panel separador1 = new Panel
            {
                Location = new Point(30, 95),
                Size = new Size(390, 1),
                BackColor = UIHelper.Colores.ColorBorde
            };

            // Moneda de Pago
            Label lblMoneda = new Label
            {
                Text = "Moneda de Pago:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                AutoSize = true,
                Location = new Point(30, 105)
            };

            rbGuarani = new RadioButton
            {
                Text = "₲ Gs.",
                Font = UIHelper.Fuentes.NormalBold,
                Location = new Point(30, 128),
                Size = new Size(110, 24),
                Checked = true
            };

            rbDolar = new RadioButton
            {
                Text = "US$ USD",
                Font = UIHelper.Fuentes.NormalBold,
                Location = new Point(155, 128),
                Size = new Size(110, 24)
            };

            rbReal = new RadioButton
            {
                Text = "R$ BRL",
                Font = UIHelper.Fuentes.NormalBold,
                Location = new Point(280, 128),
                Size = new Size(110, 24)
            };

            // Separador Intermedio
            Panel separadorIntermedio = new Panel
            {
                Location = new Point(30, 160),
                Size = new Size(390, 1),
                BackColor = UIHelper.Colores.ColorBorde
            };

            // Monto recibido
            Label lblRecibidoLeyenda = new Label
            {
                Text = "Monto recibido del cliente:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto,
                AutoSize = true,
                Location = new Point(30, 170)
            };

            txtRecibido = new TextBox
            {
                Location = new Point(30, 195),
                Width = 390,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                Text = "0",
                Visible = true
            };
            UIHelper.EstilizarTextBox(txtRecibido);
            txtRecibido.Height = 40;
            txtRecibido.TextChanged += TxtRecibido_TextChanged;
            txtRecibido.KeyPress += TxtRecibido_KeyPress;

            txtRecibidoUSD = new TextBox
            {
                Location = new Point(30, 195),
                Width = 390,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                Text = "0.00",
                Visible = false
            };
            UIHelper.EstilizarTextBox(txtRecibidoUSD);
            txtRecibidoUSD.Height = 40;
            txtRecibidoUSD.TextChanged += TxtRecibidoUSD_TextChanged;
            txtRecibidoUSD.KeyPress += TxtRecibidoUSD_KeyPress;

            txtRecibidoBRL = new TextBox
            {
                Location = new Point(30, 195),
                Width = 390,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                Text = "0.00",
                Visible = false
            };
            UIHelper.EstilizarTextBox(txtRecibidoBRL);
            txtRecibidoBRL.Height = 40;
            txtRecibidoBRL.TextChanged += TxtRecibidoBRL_TextChanged;
            txtRecibidoBRL.KeyPress += TxtRecibidoBRL_KeyPress;

            lblUSDInfo = new Label
            {
                Text = "",
                Font = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                AutoSize = true,
                Location = new Point(30, 242),
                Visible = false
            };

            // Separador 2
            Panel separador2 = new Panel
            {
                Location = new Point(30, 265),
                Size = new Size(390, 1),
                BackColor = UIHelper.Colores.ColorBorde
            };

            // Vuelto
            Label lblVueltoLeyenda = new Label
            {
                Text = "Vuelto:",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                AutoSize = true,
                Location = new Point(30, 275)
            };

            lblVueltoValor = new Label
            {
                Text = UIHelper.FormatearGuarani(0),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorExito,
                AutoSize = true,
                Location = new Point(30, 298)
            };

            lblVueltoEquiv = new Label
            {
                Text = "US$ 0.00  |  R$ 0.00",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                AutoSize = true,
                Location = new Point(30, 338)
            };

            // Estado (monto insuficiente)
            lblEstado = new Label
            {
                Text = "",
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorError,
                AutoSize = true,
                Location = new Point(30, 365)
            };

            panelCuerpo.Controls.Add(lblTotalLeyenda);
            panelCuerpo.Controls.Add(lblTotalValor);
            panelCuerpo.Controls.Add(separador1);
            panelCuerpo.Controls.Add(lblMoneda);
            panelCuerpo.Controls.Add(rbGuarani);
            panelCuerpo.Controls.Add(rbDolar);
            panelCuerpo.Controls.Add(rbReal);
            panelCuerpo.Controls.Add(separadorIntermedio);
            panelCuerpo.Controls.Add(lblRecibidoLeyenda);
            panelCuerpo.Controls.Add(txtRecibido);
            panelCuerpo.Controls.Add(txtRecibidoUSD);
            panelCuerpo.Controls.Add(txtRecibidoBRL);
            panelCuerpo.Controls.Add(lblUSDInfo);
            panelCuerpo.Controls.Add(separador2);
            panelCuerpo.Controls.Add(lblVueltoLeyenda);
            panelCuerpo.Controls.Add(lblVueltoValor);
            panelCuerpo.Controls.Add(lblVueltoEquiv);
            panelCuerpo.Controls.Add(lblEstado);

            // ── Panel de botones ─────────────────────────────────────────
            Panel panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 12)
            };

            Panel lineaBotones = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = UIHelper.Colores.ColorBorde
            };
            panelBotones.Controls.Add(lineaBotones);

            btnCancelar = new Button
            {
                Text = "✖ Cancelar",
                Location = new Point(170, 15),
                Width = 120,
                Height = 36
            };
            UIHelper.EstilizarBotonSecundario(btnCancelar);
            btnCancelar.Click += (s, e) =>
            {
                VentaConfirmada = false;
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            btnConfirmar = new Button
            {
                Text = "✅ Confirmar Venta",
                Location = new Point(300, 15),
                Width = 145,
                Height = 36,
                Enabled = false
            };
            UIHelper.EstilizarBotonPrimario(btnConfirmar);
            btnConfirmar.Click += BtnConfirmar_Click;

            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnConfirmar);

            this.Controls.Add(panelCuerpo);
            this.Controls.Add(panelBotones);
            this.Controls.Add(panelHeader);

            // Eventos de selección de moneda
            rbGuarani.CheckedChanged += (s, e) => {
                if (rbGuarani.Checked)
                {
                    txtRecibido.Visible = true;
                    txtRecibidoUSD.Visible = false;
                    txtRecibidoBRL.Visible = false;
                    lblUSDInfo.Visible = false;
                    txtRecibido.Focus();
                    TxtRecibido_TextChanged(s, e);
                }
            };

            rbDolar.CheckedChanged += (s, e) => {
                if (rbDolar.Checked)
                {
                    txtRecibido.Visible = false;
                    txtRecibidoUSD.Visible = true;
                    txtRecibidoBRL.Visible = false;
                    lblUSDInfo.Visible = true;
                    txtRecibidoUSD.Focus();
                    TxtRecibidoUSD_TextChanged(s, e);
                }
            };

            rbReal.CheckedChanged += (s, e) => {
                if (rbReal.Checked)
                {
                    txtRecibido.Visible = false;
                    txtRecibidoUSD.Visible = false;
                    txtRecibidoBRL.Visible = true;
                    lblUSDInfo.Visible = true;
                    txtRecibidoBRL.Focus();
                    TxtRecibidoBRL_TextChanged(s, e);
                }
            };

            this.Shown += (s, e) =>
            {
                if (rbGuarani.Checked)
                {
                    txtRecibido.SelectAll();
                    txtRecibido.Focus();
                }
                else if (rbDolar.Checked)
                {
                    txtRecibidoUSD.SelectAll();
                    txtRecibidoUSD.Focus();
                }
                else
                {
                    txtRecibidoBRL.SelectAll();
                    txtRecibidoBRL.Focus();
                }
            };

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && btnConfirmar.Enabled)
                    BtnConfirmar_Click(s, EventArgs.Empty);
                else if (e.KeyCode == Keys.Escape)
                {
                    VentaConfirmada = false;
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };
        }

        private void TxtRecibido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void TxtRecibidoUSD_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
                return;
            }

            if ((e.KeyChar == '.' || e.KeyChar == ',') && (txtRecibidoUSD.Text.Contains(".") || txtRecibidoUSD.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private void TxtRecibidoBRL_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
                return;
            }

            if ((e.KeyChar == '.' || e.KeyChar == ',') && (txtRecibidoBRL.Text.Contains(".") || txtRecibidoBRL.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private void ActualizarVueltoUI(decimal vueltoGs)
        {
            if (vueltoGs <= 0)
            {
                lblVueltoValor.Text = UIHelper.FormatearGuarani(0);
                lblVueltoValor.ForeColor = UIHelper.Colores.ColorExito;
                lblVueltoEquiv.Text = "US$ 0.00  |  R$ 0.00";
                lblVueltoEquiv.ForeColor = UIHelper.Colores.ColorTextoClaro;
                return;
            }

            decimal vueltoUSD = Math.Round(vueltoGs / cotizacionUSD, 2);
            decimal vueltoBRL = Math.Round(vueltoGs / cotizacionBRL, 2);

            lblVueltoValor.Text = UIHelper.FormatearGuarani(vueltoGs);
            lblVueltoValor.ForeColor = UIHelper.Colores.ColorExito;
            
            lblVueltoEquiv.Text = $"US$ {vueltoUSD:N2}  |  R$ {vueltoBRL:N2}";
            lblVueltoEquiv.ForeColor = UIHelper.Colores.ColorExito;
        }

        private void TxtRecibido_TextChanged(object sender, EventArgs e)
        {
            decimal recibido = 0;
            if (!string.IsNullOrWhiteSpace(txtRecibido.Text))
                decimal.TryParse(txtRecibido.Text, out recibido);

            decimal vuelto = recibido - totalVenta;

            if (recibido == 0)
            {
                ActualizarVueltoUI(0);
                lblEstado.Text = "";
                btnConfirmar.Enabled = false;
            }
            else if (recibido < totalVenta)
            {
                decimal falta = totalVenta - recibido;
                lblVueltoValor.Text = $"- {UIHelper.FormatearGuarani(falta)}";
                lblVueltoValor.ForeColor = UIHelper.Colores.ColorError;
                lblVueltoEquiv.Text = "Monto insuficiente";
                lblVueltoEquiv.ForeColor = UIHelper.Colores.ColorError;
                lblEstado.Text = $"⚠️ Faltan {UIHelper.FormatearGuarani(falta)} para completar el pago";
                btnConfirmar.Enabled = false;
            }
            else
            {
                ActualizarVueltoUI(vuelto);
                lblEstado.Text = recibido == totalVenta ? "✅ Pago exacto" : "";
                btnConfirmar.Enabled = true;
            }
        }

        private void TxtRecibidoUSD_TextChanged(object sender, EventArgs e)
        {
            decimal recibidoUSD = 0;
            string text = txtRecibidoUSD.Text.Replace(",", ".");
            if (!string.IsNullOrWhiteSpace(text))
                decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out recibidoUSD);

            decimal recibidoGs = Math.Round(recibidoUSD * cotizacionUSD, 0);
            decimal vuelto = recibidoGs - totalVenta;

            lblUSDInfo.Text = $"Equivale a: {UIHelper.FormatearGuarani(recibidoGs)} (Cotización: 1 USD = {UIHelper.FormatearGuarani(cotizacionUSD)})";

            if (recibidoUSD == 0)
            {
                ActualizarVueltoUI(0);
                lblEstado.Text = "";
                btnConfirmar.Enabled = false;
            }
            else if (recibidoGs < totalVenta)
            {
                decimal falta = totalVenta - recibidoGs;
                lblVueltoValor.Text = $"- {UIHelper.FormatearGuarani(falta)}";
                lblVueltoValor.ForeColor = UIHelper.Colores.ColorError;
                lblVueltoEquiv.Text = "Monto insuficiente";
                lblVueltoEquiv.ForeColor = UIHelper.Colores.ColorError;
                lblEstado.Text = $"⚠️ Faltan {UIHelper.FormatearGuarani(falta)} para completar el pago";
                btnConfirmar.Enabled = false;
            }
            else
            {
                ActualizarVueltoUI(vuelto);
                lblEstado.Text = recibidoGs == totalVenta ? "✅ Pago exacto" : "";
                btnConfirmar.Enabled = true;
            }
        }

        private void TxtRecibidoBRL_TextChanged(object sender, EventArgs e)
        {
            decimal recibidoBRL = 0;
            string text = txtRecibidoBRL.Text.Replace(",", ".");
            if (!string.IsNullOrWhiteSpace(text))
                decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out recibidoBRL);

            decimal recibidoGs = Math.Round(recibidoBRL * cotizacionBRL, 0);
            decimal vuelto = recibidoGs - totalVenta;

            lblUSDInfo.Text = $"Equivale a: {UIHelper.FormatearGuarani(recibidoGs)} (Cotización: 1 BRL = {UIHelper.FormatearGuarani(cotizacionBRL)})";

            if (recibidoBRL == 0)
            {
                ActualizarVueltoUI(0);
                lblEstado.Text = "";
                btnConfirmar.Enabled = false;
            }
            else if (recibidoGs < totalVenta)
            {
                decimal falta = totalVenta - recibidoGs;
                lblVueltoValor.Text = $"- {UIHelper.FormatearGuarani(falta)}";
                lblVueltoValor.ForeColor = UIHelper.Colores.ColorError;
                lblVueltoEquiv.Text = "Monto insuficiente";
                lblVueltoEquiv.ForeColor = UIHelper.Colores.ColorError;
                lblEstado.Text = $"⚠️ Faltan {UIHelper.FormatearGuarani(falta)} para completar el pago";
                btnConfirmar.Enabled = false;
            }
            else
            {
                ActualizarVueltoUI(vuelto);
                lblEstado.Text = recibidoGs == totalVenta ? "✅ Pago exacto" : "";
                btnConfirmar.Enabled = true;
            }
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            decimal recibido = 0;
            if (rbGuarani.Checked)
            {
                decimal.TryParse(txtRecibido.Text, out recibido);
            }
            else if (rbDolar.Checked)
            {
                decimal recibidoUSD = 0;
                string text = txtRecibidoUSD.Text.Replace(",", ".");
                decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out recibidoUSD);
                recibido = Math.Round(recibidoUSD * cotizacionUSD, 0);
            }
            else
            {
                decimal recibidoBRL = 0;
                string text = txtRecibidoBRL.Text.Replace(",", ".");
                decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out recibidoBRL);
                recibido = Math.Round(recibidoBRL * cotizacionBRL, 0);
            }

            MontoRecibido  = recibido;
            Vuelto         = recibido - totalVenta;
            VentaConfirmada = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
