using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class NuevaVentaForm : Form
    {
        private GestorInventario gestor;
        private GestorClientes gestorClientes;
        private GestorVentas gestorVentas;
        private Venta ventaActual;
        private BindingList<DetalleVenta> detallesBindingList;
        private string _vendedorNombre;
        private List<Producto> todosLosProductos;

        private TextBox txtBuscar;
        private ComboBox cbProductos;
        private ComboBox cbCliente;
        private NumericUpDown numCantidad;
        private DataGridView dgvCarrito;
        private Label lblTotal;
        private Label lblFeedbackCodigo;

        public NuevaVentaForm(GestorInventario gestor, User usuarioLogueado = null, Producto productoInicial = null)
        {
            this.gestor = gestor;
            this.gestorClientes = new GestorClientes();
            this.gestorVentas = new GestorVentas();
            this._vendedorNombre = usuarioLogueado?.Username ?? "(Sin registro)";
            
            if (MainForm.VentaEnProgreso != null)
            {
                this.ventaActual = MainForm.VentaEnProgreso;
            }
            else
            {
                this.ventaActual = new Venta();
                MainForm.VentaEnProgreso = this.ventaActual;
            }
            
            this.detallesBindingList = new BindingList<DetalleVenta>(ventaActual.Detalles);
            InitializeComponent();
            CargarProductos();
            CargarClientes();

            if (productoInicial != null)
            {
                cbProductos.SelectedValue = productoInicial.Id;
                numCantidad.Value = 1;
                BtnAgregar_Click(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Constructor para agregar múltiples productos desde el apartado de Productos (selección por checkbox).
        /// </summary>
        public NuevaVentaForm(GestorInventario gestor, List<Producto> productosSeleccionados, User usuarioLogueado = null)
        {
            this.gestor = gestor;
            this.gestorClientes = new GestorClientes();
            this.gestorVentas = new GestorVentas();
            this._vendedorNombre = usuarioLogueado?.Username ?? "(Sin registro)";
            
            if (MainForm.VentaEnProgreso != null)
            {
                this.ventaActual = MainForm.VentaEnProgreso;
            }
            else
            {
                this.ventaActual = new Venta();
                MainForm.VentaEnProgreso = this.ventaActual;
            }
            
            this.detallesBindingList = new BindingList<DetalleVenta>(ventaActual.Detalles);
            InitializeComponent();
            CargarProductos();
            CargarClientes();

            foreach (var producto in productosSeleccionados)
            {
                if (producto.Cantidad > 0)
                {
                    var detalleExistente = ventaActual.Detalles.FirstOrDefault(d => d.ProductoId == producto.Id);
                    if (detalleExistente == null)
                    {
                        ventaActual.Detalles.Add(new DetalleVenta
                        {
                            ProductoId = producto.Id,
                            ProductoNombre = producto.Nombre,
                            Cantidad = 1,
                            PrecioUnitario = producto.Precio
                        });
                    }
                    else
                    {
                        if (detalleExistente.Cantidad + 1 <= producto.Cantidad)
                        {
                            detalleExistente.Cantidad += 1;
                        }
                    }
                }
            }

            ActualizarCarrito();
        }

        private void InitializeComponent()
        {
            this.Text = "🛒 Nueva Venta - Punto de Venta";
            this.Size = new System.Drawing.Size(950, 600);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel Encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "🛒 Registrar Nueva Venta",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 25)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // ── Panel de selección principal (búsqueda inteligente + combo + cantidad + agregar) ──
            Panel panelSeleccion = new Panel();
            panelSeleccion.Dock      = DockStyle.Top;
            panelSeleccion.Height    = 115;
            panelSeleccion.Padding   = new Padding(20);
            panelSeleccion.BackColor = UIHelper.Colores.ColorFondoSecundario;

            // Fila 1: Cliente | Buscar | Producto | Cantidad | Agregar
            Label lblCliente = new Label { Text = "👤 Cliente:", Location = new Point(18, 15), AutoSize = true, Font = UIHelper.Fuentes.NormalBold };
            cbCliente = new ComboBox { Location = new Point(100, 12), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            UIHelper.EstilizarComboBox(cbCliente);

            Label lblBuscar = new Label { Text = "🔍 Buscar:", Location = new Point(310, 15), AutoSize = true, Font = UIHelper.Fuentes.NormalBold };
            txtBuscar = new TextBox { Location = new Point(400, 12), Width = 120 };
            UIHelper.EstilizarTextBox(txtBuscar);
            txtBuscar.TextChanged += (s, e) => FiltrarProductos();

            Label lblProd = new Label { Text = "Producto:", Location = new Point(524, 15), AutoSize = true, Font = UIHelper.Fuentes.NormalBold };
            cbProductos = new ComboBox { Location = new Point(600, 12), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            UIHelper.EstilizarComboBox(cbProductos);

            Label lblCant = new Label { Text = "Cant.:", Location = new Point(820, 15), AutoSize = true, Font = UIHelper.Fuentes.NormalBold };
            numCantidad = new NumericUpDown { Location = new Point(870, 12), Width = 55, Minimum = 1, Maximum = 10000, Value = 1 };

            Button btnAgregar = new Button { Text = "➕ Agregar", Location = new Point(870, 42), Width = 55, Height = 28 };
            UIHelper.EstilizarBotonSecundario(btnAgregar);
            btnAgregar.Click += BtnAgregar_Click;

            // Fila 2: feedback y ayuda visual
            Panel panelBarra = new Panel
            {
                Location  = new Point(18, 50),
                Size      = new Size(840, 36),
                BackColor = System.Drawing.Color.Transparent
            };

            lblFeedbackCodigo = new Label
            {
                Text      = "🔍 Escribí para buscar o escaneá un código de barras y presioná Enter",
                Font      = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                AutoSize  = true,
                Location  = new Point(0, 10)
            };

            // Enter en el campo de búsqueda inteligente
            txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    string texto = txtBuscar.Text.Trim();
                    if (string.IsNullOrWhiteSpace(texto)) return;

                    // Comprobar si hay un producto con este código exacto
                    Producto prodExacto = todosLosProductos.FirstOrDefault(p => p.Codigo.Equals(texto, StringComparison.OrdinalIgnoreCase));
                    if (prodExacto != null)
                    {
                        AgregarPorCodigo(texto);
                    }
                    else
                    {
                        // Si no hay código exacto, pero son solo dígitos, intentar buscar por código
                        if (texto.All(char.IsDigit))
                        {
                            AgregarPorCodigo(texto);
                        }
                        else
                        {
                            // Si es texto libre, simular click en Agregar para el seleccionado
                            BtnAgregar_Click(this, EventArgs.Empty);
                        }
                    }
                }
            };

            panelBarra.Controls.Add(lblFeedbackCodigo);

            panelSeleccion.Controls.Add(lblCliente);
            panelSeleccion.Controls.Add(cbCliente);
            panelSeleccion.Controls.Add(lblBuscar);
            panelSeleccion.Controls.Add(txtBuscar);
            panelSeleccion.Controls.Add(lblProd);
            panelSeleccion.Controls.Add(cbProductos);
            panelSeleccion.Controls.Add(lblCant);
            panelSeleccion.Controls.Add(numCantidad);
            panelSeleccion.Controls.Add(btnAgregar);
            panelSeleccion.Controls.Add(panelBarra);

            // DataGridView Carrito
            dgvCarrito = new DataGridView();
            dgvCarrito.Dock = DockStyle.Fill;
            dgvCarrito.AutoGenerateColumns = false;
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.ReadOnly = true;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UIHelper.EstilizarDataGridView(dgvCarrito);

            dgvCarrito.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Producto", DataPropertyName = "ProductoNombre", Width = 300 });
            dgvCarrito.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio Unit.", DataPropertyName = "PrecioUnitario", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvCarrito.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = "Cantidad", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvCarrito.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = "Subtotal", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });

            dgvCarrito.DataSource = detallesBindingList;

            // Panel Inferior (Totales y Botón Finalizar)
            Panel panelInferior = UIHelper.CrearPanelBotones();
            panelInferior.Height = 80;

            lblTotal = new Label
            {
                Text = "Total: ₲ 0",
                Font = UIHelper.Fuentes.Titulo,
                ForeColor = UIHelper.Colores.ColorPrimario,
                AutoSize = true,
                Location = new Point(20, 25)
            };

            Button btnFinalizar = new Button { Text = "✅ Realizar Venta", Location = new Point(760, 25), Width = 150, Height = 40 };
            UIHelper.EstilizarBotonPrimario(btnFinalizar);
            btnFinalizar.Click += BtnFinalizar_Click;

            Button btnLimpiar = new Button { Text = "🧹 Limpiar Carrito", Location = new Point(440, 25), Width = 150, Height = 40 };
            UIHelper.EstilizarBotonSecundario(btnLimpiar);
            btnLimpiar.Click += (s, e) => {
                if (MessageBox.Show("¿Está seguro de que desea limpiar la venta actual? Se perderán todos los productos agregados.", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    MainForm.VentaEnProgreso = null;
                    this.ventaActual = new Venta();
                    MainForm.VentaEnProgreso = this.ventaActual;
                    this.detallesBindingList = new BindingList<DetalleVenta>(ventaActual.Detalles);
                    this.dgvCarrito.DataSource = detallesBindingList;
                    cbCliente.SelectedIndex = 0;
                    ActualizarCarrito();
                }
            };

            Button btnQuitar = new Button { Text = "🗑️ Quitar Item", Location = new Point(600, 25), Width = 150, Height = 40 };
            UIHelper.EstilizarBotonDanger(btnQuitar);
            btnQuitar.Click += BtnQuitar_Click;

            panelInferior.Controls.Add(lblTotal);
            panelInferior.Controls.Add(btnLimpiar);
            panelInferior.Controls.Add(btnQuitar);
            panelInferior.Controls.Add(btnFinalizar);

            this.Controls.Add(dgvCarrito);
            this.Controls.Add(panelSeleccion);
            this.Controls.Add(panelInferior);
            this.Controls.Add(panelEncabezado);
        }

        private void CargarProductos()
        {
            todosLosProductos = gestor.ObtenerTodos();
            FiltrarProductos();
        }

        private void CargarClientes()
        {
            var clientes = gestorClientes.ObtenerTodos();
            // Primer ítem: sin cliente (público general)
            var opciones = new System.Collections.Generic.List<object>
            {
                new { Id = (int?)null, Nombre = "👤 Público general", NumeroIdentidad = (string)null }
            };
            foreach (var c in clientes)
                opciones.Add(new { Id = (int?)c.Id, Nombre = $"{c.Nombre} ({c.NumeroIdentidad})", NumeroIdentidad = c.NumeroIdentidad });

            cbCliente.DataSource    = opciones;
            cbCliente.DisplayMember = "Nombre";
            cbCliente.ValueMember   = "Id";

            if (ventaActual.ClienteId != null)
            {
                cbCliente.SelectedValue = ventaActual.ClienteId;
            }
            else
            {
                cbCliente.SelectedIndex = 0;
            }

            cbCliente.SelectedIndexChanged += (s, e) =>
            {
                if (cbCliente.SelectedItem != null)
                {
                    dynamic seleccion = cbCliente.SelectedItem;
                    ventaActual.ClienteId     = seleccion.Id;
                    ventaActual.ClienteNombre = seleccion.Id == null ? null : seleccion.Nombre;
                    ventaActual.ClienteRUC    = seleccion.Id == null ? null : seleccion.NumeroIdentidad;
                }
            };
        }

        private void FiltrarProductos()
        {
            string filtro = txtBuscar?.Text?.ToLower() ?? "";
            var productosDisponibles = (todosLosProductos ?? new List<Producto>()).Where(p => p.Cantidad > 0).ToList();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                productosDisponibles = productosDisponibles.Where(p => 
                    p.Nombre.ToLower().Contains(filtro) || 
                    p.Codigo.ToLower().Contains(filtro) ||
                    p.Id.ToString().Contains(filtro)).ToList();
            }

            // Recordar el producto seleccionado para no perderlo al escribir si sigue coincidiendo
            var idSeleccionado = cbProductos.SelectedValue;

            cbProductos.DataSource = productosDisponibles;
            cbProductos.DisplayMember = "Nombre";
            cbProductos.ValueMember = "Id";

            if (idSeleccionado != null && productosDisponibles.Any(p => p.Id == (int)idSeleccionado))
            {
                cbProductos.SelectedValue = idSeleccionado;
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (cbProductos.SelectedItem is Producto productoSeleccionado)
            {
                int cantidad = (int)numCantidad.Value;

                // Validar stock
                if (cantidad > productoSeleccionado.Cantidad)
                {
                    MessageBox.Show($"Stock insuficiente. Solo hay {productoSeleccionado.Cantidad} disponibles.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Revisar si ya está en el carrito
                var detalleExistente = ventaActual.Detalles.FirstOrDefault(d => d.ProductoId == productoSeleccionado.Id);
                if (detalleExistente != null)
                {
                    if (detalleExistente.Cantidad + cantidad > productoSeleccionado.Cantidad)
                    {
                        MessageBox.Show($"Al agregar esto se excedería el stock disponible ({productoSeleccionado.Cantidad}).", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    detalleExistente.Cantidad += cantidad;
                }
                else
                {
                    ventaActual.Detalles.Add(new DetalleVenta
                    {
                        ProductoId = productoSeleccionado.Id,
                        ProductoNombre = productoSeleccionado.Nombre,
                        Cantidad = cantidad,
                        PrecioUnitario = productoSeleccionado.Precio
                    });
                }

                ActualizarCarrito();
                numCantidad.Value = 1;
            }
        }

        private void BtnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.SelectedRows.Count > 0)
            {
                var detalleSeleccionado = dgvCarrito.SelectedRows[0].DataBoundItem as DetalleVenta;
                if (detalleSeleccionado != null)
                {
                    ventaActual.Detalles.Remove(detalleSeleccionado);
                    ActualizarCarrito();
                }
            }
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (ventaActual.Detalles.Count == 0)
            {
                MessageBox.Show("Agrega al menos un producto al carrito.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vincular cliente seleccionado a la venta
            if (cbCliente.SelectedItem != null)
            {
                dynamic seleccion = cbCliente.SelectedItem;
                ventaActual.ClienteId     = seleccion.Id;
                ventaActual.ClienteNombre = seleccion.Id == null ? null : seleccion.Nombre;
                ventaActual.ClienteRUC    = seleccion.Id == null ? null : seleccion.NumeroIdentidad;
            }

            // Asignar vendedor
            ventaActual.VendedorNombre = _vendedorNombre;

            using (var cobro = new CobroVueltoForm(ventaActual.Total))
            {
                if (cobro.ShowDialog(this) != DialogResult.OK || !cobro.VentaConfirmada)
                    return;

                decimal montoRecibido = cobro.MontoRecibido;
                decimal vuelto        = cobro.Vuelto;

                // ── Selección de comprobante ─────────────────────────────────
                using (var dlg = new Form())
                {
                    dlg.Text            = "🧾 Comprobante";
                    dlg.Size            = new System.Drawing.Size(400, 190);
                    dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                    dlg.StartPosition   = FormStartPosition.CenterParent;
                    dlg.MaximizeBox     = false;
                    dlg.MinimizeBox     = false;
                    dlg.ShowInTaskbar   = false;
                    dlg.BackColor       = UIHelper.Colores.ColorFondo;

                    Label lblPregunta = new Label
                    {
                        Text     = "¿Qué comprobante desea emitir?",
                        Font     = UIHelper.Fuentes.NormalBold,
                        AutoSize = true,
                        Location = new System.Drawing.Point(20, 22)
                    };

                    Button btnTicket = new Button { Text = "🧾 Ticket",          Location = new System.Drawing.Point(20,  65), Width = 110, Height = 38 };
                    Button btnFact   = new Button { Text = "📄 Factura",          Location = new System.Drawing.Point(145, 65), Width = 110, Height = 38 };
                    Button btnSin    = new Button { Text = "❌ Sin comprobante",  Location = new System.Drawing.Point(270, 65), Width = 110, Height = 38 };

                    UIHelper.EstilizarBotonPrimario(btnTicket);
                    UIHelper.EstilizarBotonSecundario(btnFact);
                    UIHelper.EstilizarBotonSecundario(btnSin);

                    // Resultado: 1=ticket, 2=factura, 3=sin comprobante
                    int eleccion = 0;
                    btnTicket.Click += (s2, e2) => { eleccion = 1; dlg.Close(); };
                    btnFact.Click   += (s2, e2) => { eleccion = 2; dlg.Close(); };
                    btnSin.Click    += (s2, e2) => { eleccion = 3; dlg.Close(); };

                    dlg.Controls.Add(lblPregunta);
                    dlg.Controls.Add(btnTicket);
                    dlg.Controls.Add(btnFact);
                    dlg.Controls.Add(btnSin);
                    dlg.ShowDialog(this);

                    if (eleccion == 0) return; // Cerró sin elegir → cancelar

                    // ── Si eligió factura, validar configuración ──────────────
                    Models.ConfigEmpresa empresa = null;
                    if (eleccion == 2)
                    {
                        var gestorCfg = new Models.GestorConfigEmpresa();
                        empresa = gestorCfg.ObtenerConfig();

                        if (!empresa.EstaConfigurada)
                        {
                            var respuesta = MessageBox.Show(
                                "La configuración de la empresa no está completa.\n" +
                                "Se necesita al menos el Nombre y RUC para emitir una factura.\n\n" +
                                "¿Desea ir a Configuración ahora?\n" +
                                "(Si elige 'No' se emitirá un ticket en su lugar.)",
                                "Empresa no configurada",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);

                            if (respuesta == DialogResult.Yes)
                            {
                                using (var cfgForm = new ConfigEmpresaForm())
                                    cfgForm.ShowDialog(this);

                                // Recargar después de configurar
                                empresa = gestorCfg.ObtenerConfig();

                                if (!empresa.EstaConfigurada)
                                {
                                    eleccion = 1; // Retrocede a ticket
                                    empresa  = null;
                                }
                            }
                            else
                            {
                                eleccion = 1; // Retrocede a ticket
                                empresa  = null;
                            }
                        }
                    }

                    // ── Determinar datos de factura ───────────────────────────
                    if (eleccion == 2 && empresa != null)
                    {
                        ventaActual.EsFactura  = true;
                        ventaActual.NumFactura  = new Models.GestorConfigEmpresa().GenerarNumFactura();
                    }
                    else
                    {
                        ventaActual.EsFactura  = false;
                        ventaActual.NumFactura  = null;
                    }

                    // ── Registrar venta ───────────────────────────────────────
                    try
                    {
                        gestorVentas.RegistrarVenta(ventaActual);
                    }
                    catch (InvalidOperationException ex)
                    {
                        // Stock insuficiente detectado en la BD (ver GestorInventario.RegistrarVenta)
                        MessageBox.Show(ex.Message, "⚠️ Stock insuficiente",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Dejar el carrito abierto para que el vendedor corrija
                    }

                    MainForm.VentaEnProgreso = null;

                    // ── Mostrar comprobante ───────────────────────────────────
                    if (eleccion == 1)
                    {
                        using (var ticket = new TicketVentaForm(ventaActual, montoRecibido, vuelto))
                            ticket.ShowDialog(this);
                    }
                    else if (eleccion == 2 && empresa != null)
                    {
                        using (var fact = new FacturaVentaForm(ventaActual, empresa, montoRecibido, vuelto))
                            fact.ShowDialog(this);
                    }
                    // eleccion == 3 → sin comprobante, solo cerrar

                    this.Close();
                }
            }
        }

        private void ActualizarCarrito()
        {
            detallesBindingList.ResetBindings();
            lblTotal.Text = $"Total: {UIHelper.FormatearGuarani(ventaActual.Total)}";
        }

        /// <summary>
        /// Busca un producto por código exacto (flujo de lector de barras).
        /// Si se encuentra con stock disponible, lo agrega al carrito (cantidad = 1, o +1 si ya existe).
        /// Muestra feedback de color en el campo y un mensaje descriptivo.
        /// </summary>
        private void AgregarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return;

            Producto prod = (todosLosProductos ?? new List<Producto>()).FirstOrDefault(p => p.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));

            if (prod == null)
            {
                // No encontrado → feedback rojo
                MostrarFeedbackCodigo(false, $"❌  Código '{codigo}' no encontrado.");
                return;
            }

            if (prod.Cantidad <= 0)
            {
                MostrarFeedbackCodigo(false, $"⚠️  '{prod.Nombre}' sin stock disponible.");
                return;
            }

            // Actualizar combo para reflejar el producto encontrado
            var lista = (todosLosProductos ?? new List<Producto>()).Where(p => p.Cantidad > 0).ToList();
            cbProductos.DataSource    = lista;
            cbProductos.DisplayMember = "Nombre";
            cbProductos.ValueMember   = "Id";
            cbProductos.SelectedValue = prod.Id;

            // Revisar si ya está en el carrito
            var detalleExistente = ventaActual.Detalles.FirstOrDefault(d => d.ProductoId == prod.Id);
            if (detalleExistente != null)
            {
                if (detalleExistente.Cantidad + 1 > prod.Cantidad)
                {
                    MostrarFeedbackCodigo(false, $"⚠️  '{prod.Nombre}' alcanzó el stock máximo ({prod.Cantidad}).");
                    return;
                }
                detalleExistente.Cantidad += 1;
            }
            else
            {
                ventaActual.Detalles.Add(new DetalleVenta
                {
                    ProductoId     = prod.Id,
                    ProductoNombre = prod.Nombre,
                    Cantidad       = 1,
                    PrecioUnitario = prod.Precio
                });
            }

            ActualizarCarrito();
            MostrarFeedbackCodigo(true, $"✅  {prod.Nombre}  —  {UIHelper.FormatearGuarani(prod.Precio)}");
            txtBuscar.Clear();
        }

        /// <summary>
        /// Muestra feedback visual en el campo de búsqueda inteligente y el label.
        /// Verde = éxito, Rojo = error. Se auto-limpia tras 2 segundos.
        /// </summary>
        private void MostrarFeedbackCodigo(bool exito, string mensaje)
        {
            System.Drawing.Color colorFondo = exito
                ? System.Drawing.Color.FromArgb(200, 240, 200)   // verde suave
                : System.Drawing.Color.FromArgb(255, 210, 210);  // rojo suave

            txtBuscar.BackColor    = colorFondo;
            lblFeedbackCodigo.Text       = mensaje;
            lblFeedbackCodigo.ForeColor  = exito
                ? UIHelper.Colores.ColorExito
                : UIHelper.Colores.ColorError;

            // Restaurar color de fondo tras 2 segundos
            var timer = new System.Windows.Forms.Timer { Interval = 2000 };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                if (!txtBuscar.IsDisposed)
                {
                    txtBuscar.BackColor   = System.Drawing.Color.White;
                    lblFeedbackCodigo.Text      = "← Escaneá o buscá un producto y presioná Enter";
                    lblFeedbackCodigo.ForeColor = UIHelper.Colores.ColorTextoClaro;
                }
                timer.Dispose();
            };
            timer.Start();
        }
    }
}
