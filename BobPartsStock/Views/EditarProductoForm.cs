using System;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class EditarProductoForm : Form
    {
        private GestorInventario gestor;
        private Producto producto;
        private bool esNuevo;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private TextBox txtDescripcion;
        private TextBox txtPrecio;
        private TextBox txtPrecioCosto;
        private TextBox txtCantidad;
        private ComboBox cbCategoria;

        public EditarProductoForm(GestorInventario gestor, Producto producto = null)
        {
            this.gestor = gestor;
            this.producto = producto ?? new Producto();
            this.esNuevo = producto == null;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = esNuevo ? "➕ Agregar Producto" : "✏️ Editar Producto";
            this.Size = new System.Drawing.Size(600, 600);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormularioModal(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            panelEncabezado.Height = 60;
            panelEncabezado.Dock = DockStyle.Top;
            Label lblEncabezado = new Label
            {
                Text = esNuevo ? "➕ Nuevo Producto" : "✏️ Editar Producto",
                Font = UIHelper.Fuentes.Titulo,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 32)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // Panel de botones
            Panel panelBotones = UIHelper.CrearPanelBotones();
            panelBotones.Height = 50;
            panelBotones.Dock = DockStyle.Bottom;

            Button btnGuardar = new Button { Text = "💾 Guardar", Location = new System.Drawing.Point(200, 12), Width = 120, Height = 32};
            UIHelper.EstilizarBotonPrimario(btnGuardar);
            btnGuardar.Click += (s, e) =>
            {
                if (ValidarFormulario(txtNombre, txtCodigo, txtPrecio, txtCantidad))
                {
                    producto.Nombre      = txtNombre.Text;
                    producto.Codigo      = txtCodigo.Text;
                    producto.Descripcion = txtDescripcion.Text;
                    producto.Precio = decimal.Parse(txtPrecio.Text);
                    if (SessionHelper.UsuarioActual?.Role == "Administrador" && txtPrecioCosto != null)
                    {
                        producto.PrecioCosto = (txtPrecioCosto.Text == "Opcional" || !decimal.TryParse(txtPrecioCosto.Text, out decimal costo)) ? 0m : costo;
                    }
                    producto.Cantidad    = int.Parse(txtCantidad.Text);
                    producto.Categoria   = cbCategoria.SelectedItem != null ? cbCategoria.SelectedItem.ToString() : cbCategoria.Text;

                    if (esNuevo)
                    {
                        gestor.AgregarProducto(producto);
                    }
                    else
                    {
                        gestor.ActualizarProducto(producto);
                    }

                    MessageBox.Show("✅ Producto guardado correctamente", "✅ Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            };

            Button btnCancelar = new Button { Text = "❌ Cancelar", Location = new System.Drawing.Point(330, 12), Width = 120, Height = 32};
            UIHelper.EstilizarBotonPrimario(btnCancelar);
            btnCancelar.Click += (s, e) => this.Close();

            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Controls.Add(btnCancelar);

            // Panel de contenido
            Panel panelContenido = new Panel();
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.BackColor = UIHelper.Colores.ColorFondoSecundario;
            panelContenido.Padding = new Padding(30);
            panelContenido.AutoScroll = true;

            int y = 20;
            int labelWidth = 120;
            int fieldWidth = 400;

            // Nombre
            Label lblNombre = new Label { Text = "📝 Nombre:", Location = new System.Drawing.Point(20, y), Width = labelWidth, Font = UIHelper.Fuentes.NormalBold };
            txtNombre = new TextBox { Location = new System.Drawing.Point(160, y), Width = fieldWidth, Text = producto.Nombre };
            UIHelper.EstilizarTextBox(txtNombre);
            y += 45;

            // Código
            Label lblCodigo = new Label { Text = "🔖 Código:", Location = new System.Drawing.Point(20, y), Width = labelWidth, Font = UIHelper.Fuentes.NormalBold };
            txtCodigo = new TextBox { Location = new System.Drawing.Point(160, y), Width = fieldWidth, Text = producto.Codigo };
            UIHelper.EstilizarTextBox(txtCodigo);
            y += 45;

            // Descripción
            Label lblDescripcion = new Label { Text = "📄 Descripción:", Location = new System.Drawing.Point(20, y), Width = labelWidth, Font = UIHelper.Fuentes.NormalBold };
            txtDescripcion = new TextBox { Location = new System.Drawing.Point(160, y), Width = fieldWidth, Height = 70, Multiline = true, Text = producto.Descripcion };
            UIHelper.EstilizarTextBox(txtDescripcion);
            txtDescripcion.Height = 70;
            y += 85;

            // Precio de Venta
            Label lblPrecio = new Label { Text = "💰 Precio venta:", Location = new System.Drawing.Point(20, y), Width = labelWidth + 20, Font = UIHelper.Fuentes.NormalBold };
            txtPrecio = new TextBox { Location = new System.Drawing.Point(160, y), Width = fieldWidth, Text = producto.Precio.ToString() };
            UIHelper.EstilizarTextBox(txtPrecio);
            y += 45;

            bool esAdmin = SessionHelper.UsuarioActual?.Role == "Administrador";

            if (esAdmin)
            {
                // Precio de Costo
                Label lblPrecioCosto = new Label { Text = "🏷️ Precio costo:", Location = new System.Drawing.Point(20, y), Width = labelWidth + 20, Font = UIHelper.Fuentes.NormalBold };
                txtPrecioCosto = new TextBox
                {
                    Location  = new System.Drawing.Point(160, y),
                    Width     = fieldWidth - 120,
                    Text      = producto.PrecioCosto > 0 ? producto.PrecioCosto.ToString() : "Opcional",
                    ForeColor = producto.PrecioCosto > 0
                        ? UIHelper.Colores.ColorTexto
                        : UIHelper.Colores.ColorTextoClaro
                };
                UIHelper.EstilizarTextBox(txtPrecioCosto);
                // Simulación de placeholder para .NET Framework 4.7.2
                txtPrecioCosto.GotFocus  += (s, e) => { if (txtPrecioCosto.Text == "Opcional") { txtPrecioCosto.Text = ""; txtPrecioCosto.ForeColor = UIHelper.Colores.ColorTexto; } };
                txtPrecioCosto.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtPrecioCosto.Text)) { txtPrecioCosto.Text = "Opcional"; txtPrecioCosto.ForeColor = UIHelper.Colores.ColorTextoClaro; } };

                // Indicador de margen en tiempo real
                Label lblMargenLive = new Label
                {
                    Text      = producto.PrecioCosto > 0 ? $"Margen: {producto.Margen:0.0} %" : "Margen: —",
                    Font      = UIHelper.Fuentes.NormalBold,
                    ForeColor = UIHelper.Colores.ColorExito,
                    Location  = new System.Drawing.Point(160 + fieldWidth - 110, y + 4),
                    AutoSize  = true
                };

                // Actualizar margen en tiempo real al cambiar cualquiera de los dos precios
                EventHandler actualizarMargen = (s, e) =>
                {
                    decimal pv = decimal.TryParse(txtPrecio.Text, out decimal _pv) ? _pv : 0m;
                    decimal pc = decimal.TryParse(txtPrecioCosto.Text, out decimal _pc) ? _pc : 0m;
                    if (pv > 0 && pc > 0)
                    {
                        decimal margen = Math.Round((pv - pc) / pv * 100m, 1);
                        lblMargenLive.Text      = $"Margen: {margen:0.0} %";
                        lblMargenLive.ForeColor = margen >= 0
                            ? UIHelper.Colores.ColorExito
                            : UIHelper.Colores.ColorError;
                    }
                    else
                    {
                        lblMargenLive.Text      = "Margen: —";
                        lblMargenLive.ForeColor = UIHelper.Colores.ColorTextoClaro;
                    }
                };
                txtPrecio.TextChanged     += actualizarMargen;
                txtPrecioCosto.TextChanged += actualizarMargen;

                panelContenido.Controls.Add(lblPrecioCosto);
                panelContenido.Controls.Add(txtPrecioCosto);
                panelContenido.Controls.Add(lblMargenLive);

                y += 45;
            }

            // Cantidad
            Label lblCantidad = new Label { Text = "📦 Cantidad:", Location = new System.Drawing.Point(20, y), Width = labelWidth, Font = UIHelper.Fuentes.NormalBold };
            txtCantidad = new TextBox { Location = new System.Drawing.Point(160, y), Width = fieldWidth, Text = producto.Cantidad.ToString() };
            UIHelper.EstilizarTextBox(txtCantidad);
            y += 45;

            // Categoría
            Label lblCategoria = new Label { Text = "🏷️ Categoría:", Location = new System.Drawing.Point(20, y), Width = labelWidth, Font = UIHelper.Fuentes.NormalBold };
            cbCategoria = new ComboBox { Location = new System.Drawing.Point(160, y), Width = fieldWidth, DropDownStyle = ComboBoxStyle.DropDown };
            UIHelper.EstilizarComboBox(cbCategoria);
            var categorias = gestor.ObtenerCategorias();
            if (categorias.Count == 0)
            {
                categorias = new System.Collections.Generic.List<string> { "Componentes Pasivos", "Semiconductores", "Conectores", "Herramientas", "Otros" };
            }
            cbCategoria.Items.AddRange(categorias.ToArray());
            cbCategoria.Text = producto.Categoria;

            panelContenido.Controls.Add(lblNombre);
            panelContenido.Controls.Add(txtNombre);
            panelContenido.Controls.Add(lblCodigo);
            panelContenido.Controls.Add(txtCodigo);
            panelContenido.Controls.Add(lblDescripcion);
            panelContenido.Controls.Add(txtDescripcion);
            panelContenido.Controls.Add(lblPrecio);
            panelContenido.Controls.Add(txtPrecio);
            panelContenido.Controls.Add(lblCantidad);
            panelContenido.Controls.Add(txtCantidad);
            panelContenido.Controls.Add(lblCategoria);
            panelContenido.Controls.Add(cbCategoria);

            this.Controls.Add(panelContenido);
            this.Controls.Add(panelBotones);
            this.Controls.Add(panelEncabezado);
        }

        private bool ValidarFormulario(TextBox txtNombre, TextBox txtCodigo, TextBox txtPrecio, TextBox txtCantidad)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("⚠️ El nombre es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out _))
            {
                MessageBox.Show("⚠️ El precio debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtCantidad.Text, out _))
            {
                MessageBox.Show("⚠️ La cantidad debe ser un número entero válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
