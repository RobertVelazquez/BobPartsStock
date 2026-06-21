using System;
using System.IO;
using System.Data.SQLite;
using System.Windows.Forms;
using BobPartsStock.Views;
using BobPartsStock.Models;
using BobPartsStock.Utilities;


namespace BobPartsStock
{
    public partial class MainForm : Form
    {
        private GestorInventario gestor;
        private GestorVentas gestorVentas;
        private Form formularioActual;
        private User usuarioLogueado;
        private Panel panelPrincipal;

        public static Venta VentaEnProgreso { get; set; }

        public MainForm(User usuario)
        {
            InitializeComponent();
            UIHelper.EstilizarFormulario(this);

            // Inicializar panel contenedor principal
            panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UIHelper.Colores.ColorFondo
            };
            this.Controls.Add(panelPrincipal);
            panelPrincipal.SendToBack();

            gestor = new GestorInventario();
            gestorVentas = new GestorVentas();
            usuarioLogueado = usuario;
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "BobPartsPy - Sistema de Inventario";
            this.Size = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.IsMdiContainer = false;
            this.BackColor = UIHelper.Colores.ColorFondo;

            CrearMenu();
            MostrarPanelBienvenida();
        }

        private void CrearMenu()
        {
            MenuStrip menuStrip = new MenuStrip();
            menuStrip.BackColor = UIHelper.Colores.ColorPrimario;
            menuStrip.ForeColor = System.Drawing.Color.White;
            menuStrip.Font = UIHelper.Fuentes.NormalBold;

            // Menú Archivo
            ToolStripMenuItem menuArchivo = new ToolStripMenuItem("📁 Archivo");
            menuArchivo.ForeColor = System.Drawing.Color.White;
            if (usuarioLogueado.Role == "Administrador")
            {
                menuArchivo.DropDownItems.Add("⚙️ Configuración de Empresa", null,
                    (s, e) => AbrirFormulario(new Views.ConfigEmpresaForm()));
                menuArchivo.DropDownItems.Add(new ToolStripSeparator());
                menuArchivo.DropDownItems.Add("📦 Hacer Backup", null, (s, e) => RealizarBackup());
                menuArchivo.DropDownItems.Add("📂 Restaurar Backup", null, (s, e) => RealizarRestauracion());
                menuArchivo.DropDownItems.Add("⚠️ Restauración de Fábrica", null, (s, e) => RealizarRestauracionFabrica());
                menuArchivo.DropDownItems.Add(new ToolStripSeparator());
            }
            menuArchivo.DropDownItems.Add("🚪 Salir", null, (s, e) => this.Close());

            // Menú Productos
            ToolStripMenuItem menuProductos = new ToolStripMenuItem("📦 Productos");
            menuProductos.ForeColor = System.Drawing.Color.White;
            menuProductos.DropDownItems.Add("📋 Ver Todos", null, (s, e) => AbrirFormulario(new ProductosForm(gestor, usuarioLogueado)));
            if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Repositor")
            {
                menuProductos.DropDownItems.Add("➕ Agregar Nuevo", null, (s, e) => AbrirFormulario(new EditarProductoForm(gestor)));
            }
            menuProductos.DropDownItems.Add("🔍 Buscar", null, (s, e) => AbrirFormulario(new BuscarProductoForm(gestor)));

            // Menú Ventas
            ToolStripMenuItem menuVentas = new ToolStripMenuItem("🛒 Ventas");
            menuVentas.ForeColor = System.Drawing.Color.White;
            menuVentas.DropDownItems.Add("➕ Nueva Venta",          null, (s, e) => AbrirFormulario(new NuevaVentaForm(gestor, usuarioLogueado)));
            menuVentas.DropDownItems.Add("📜 Historial de Ventas",  null, (s, e) => AbrirFormulario(new HistorialVentasForm(gestorVentas)));
            menuVentas.DropDownItems.Add("🖨️ Reimprimir Factura",   null, (s, e) => AbrirFormulario(new HistorialVentasForm(gestorVentas)));

            // Menú Clientes
            ToolStripMenuItem menuClientes = new ToolStripMenuItem("👥 Clientes");
            menuClientes.ForeColor = System.Drawing.Color.White;
            menuClientes.DropDownItems.Add("📋 Gestionar Clientes", null, (s, e) => AbrirFormulario(new ClientesForm()));

            // Menú Almacén
            ToolStripMenuItem menuAlmacen = new ToolStripMenuItem("🏭 Almacén");
            menuAlmacen.ForeColor = System.Drawing.Color.White;
            menuAlmacen.DropDownItems.Add("📊 Stock Total", null, (s, e) => AbrirFormulario(new StockForm(gestor)));
            menuAlmacen.DropDownItems.Add("⚠️ Productos Bajo Stock", null, (s, e) => AbrirFormulario(new BajoStockForm(gestor)));
            menuAlmacen.DropDownItems.Add("🔄 Movimientos de Stock", null, (s, e) => AbrirFormulario(new Views.MovimientosForm(gestor, usuarioLogueado)));

            // Menú Reportes
            ToolStripMenuItem menuReportes = new ToolStripMenuItem("📈 Reportes");
            menuReportes.ForeColor = System.Drawing.Color.White;
            menuReportes.DropDownItems.Add("📄 Resumen de Inventario", null, (s, e) => AbrirFormulario(new ResumenForm(gestor)));
            menuReportes.DropDownItems.Add("💰 Valor Total", null, (s, e) => MostrarValorTotal());
            menuReportes.DropDownItems.Add("📑 Por Categoría", null, (s, e) => AbrirFormulario(new ReporteCategoriaForm(gestor)));

            // Menú Ayuda
            ToolStripMenuItem menuAyuda = new ToolStripMenuItem("❓ Ayuda");
            menuAyuda.ForeColor = System.Drawing.Color.White;
            menuAyuda.DropDownItems.Add("📖 Manual de Usuario", null, (s, e) => AbrirManualUsuario());
            menuAyuda.DropDownItems.Add("ℹ️ Acerca de", null, (s, e) => MostrarAcercaDe());

            menuStrip.Items.Add(menuArchivo);
            if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Vendedor")
            {
                menuStrip.Items.Add(menuClientes);
                menuStrip.Items.Add(menuVentas);
            }
            menuStrip.Items.Add(menuProductos);

            if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Repositor")
            {
                menuStrip.Items.Add(menuAlmacen);
            }

            if (usuarioLogueado.Role == "Administrador")
            {
                menuStrip.Items.Add(menuReportes);
                
                ToolStripMenuItem menuUsuarios = new ToolStripMenuItem("👥 Usuarios");
                menuUsuarios.ForeColor = System.Drawing.Color.White;
                menuUsuarios.DropDownItems.Add("🛠️ Gestionar Usuarios", null, (s, e) => AbrirFormulario(new UsuariosForm()));
                menuUsuarios.DropDownItems.Add("📋 Historial de Auditoría", null, (s, e) => AbrirFormulario(new HistorialAuditoriaForm()));
                menuStrip.Items.Add(menuUsuarios);
            }

            menuStrip.Items.Add(menuAyuda);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        private void MostrarPanelBienvenida()
        {
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblTituloEncabezado = new Label
            {
                Text = "🎉 Bienvenido a BobPartsPy",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 15)
            };
            panelEncabezado.Controls.Add(lblTituloEncabezado);

            Panel panelContenido = new Panel();
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.BackColor = UIHelper.Colores.ColorFondo;
            panelContenido.Padding = new Padding(40);

            // ── Calcular KPIs ──
            // 1. Ventas hoy
            var ventasHoy = gestorVentas.ObtenerHistorialVentas().FindAll(v => v.Fecha.Date == DateTime.Today);
            decimal totalVentasHoy = 0;
            foreach (var v in ventasHoy) totalVentasHoy += v.Total;

            // 2. Productos bajo stock
            int limiteBajoStock = Properties.Settings.Default.LimiteBajoStock;
            if (limiteBajoStock <= 0) limiteBajoStock = 50;

            var bajoStockList = gestor.ObtenerTodos().FindAll(p => p.Cantidad < limiteBajoStock);
            int bajoStockCount = bajoStockList.Count;

            // 3. Valor total del inventario
            decimal valorTotalInventario = gestor.ObtenerValorTotalInventario();

            // 4. Clientes registrados
            var gestorClientes = new GestorClientes();
            int totalClientes = gestorClientes.ObtenerTodos().Count;

            int posY = bajoStockCount > 0 ? 120 : 40;

            // Panel de información principal
            Panel panelInfoPrincipal = new Panel();
            panelInfoPrincipal.BackColor = System.Drawing.Color.White;
            panelInfoPrincipal.BorderStyle = BorderStyle.FixedSingle;
            panelInfoPrincipal.Location = new System.Drawing.Point(40, posY);
            panelInfoPrincipal.Size = new System.Drawing.Size(700, 300);
            panelInfoPrincipal.Padding = new Padding(30);

            Label lblTitulo = new Label();
            lblTitulo.Text = "Sistema de Gestión de Inventario Profesional";
            lblTitulo.Font = UIHelper.Fuentes.Titulo;
            lblTitulo.ForeColor = UIHelper.Colores.ColorPrimario;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new System.Drawing.Point(30, 20);

            Label lblDescripcion = new Label();
            if (usuarioLogueado.Role == "Administrador")
            {
                lblDescripcion.Text = @"Gestiona tu inventario de forma eficiente:

📦 Gestión de Productos
• Ver, agregar, editar y eliminar productos
• Buscar por nombre o categoría
• Seguimiento completo de stock

🏭 Administración de Almacén
• Vista completa de stock disponible
• Alertas de productos bajo stock
• Cálculos automáticos

📈 Reportes Detallados
• Resumen de inventario
• Valor total del inventario
• Análisis por categoría";
            }
            else if (usuarioLogueado.Role == "Repositor")
            {
                lblDescripcion.Text = @"Gestiona el stock de forma eficiente:

📦 Gestión de Productos
• Ver, agregar y editar productos
• Buscar por nombre o categoría
• Seguimiento completo de stock

🏭 Administración de Almacén
• Vista completa de stock disponible
• Alertas de productos bajo stock
• Registrar movimientos y ajustes de stock";
            }
            else
            {
                lblDescripcion.Text = @"Gestiona tus ventas de forma eficiente:

🛒 Gestión de Ventas
• Registrar nuevas ventas
• Consultar el historial de ventas

📦 Gestión de Productos
• Ver productos disponibles
• Buscar por nombre o categoría";
            }

            lblDescripcion.Font = UIHelper.Fuentes.Normal;
            lblDescripcion.ForeColor = UIHelper.Colores.ColorTexto;
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new System.Drawing.Point(30, 80);

            panelInfoPrincipal.Controls.Add(lblTitulo);
            panelInfoPrincipal.Controls.Add(lblDescripcion);

            // Panel de inicio rápido
            Panel panelInicio = new Panel();
            panelInicio.BackColor = UIHelper.Colores.ColorPrimarioClaro;
            panelInicio.BorderStyle = BorderStyle.FixedSingle;
            panelInicio.Location = new System.Drawing.Point(760, posY);
            panelInicio.Size = new System.Drawing.Size(340, 300);
            panelInicio.Padding = new Padding(20);

            Label lblInicio = new Label();
            lblInicio.Text = "🚀 Inicio Rápido";
            lblInicio.Font = UIHelper.Fuentes.TituloSecundario;
            lblInicio.ForeColor = UIHelper.Colores.ColorPrimario;
            lblInicio.AutoSize = true;
            lblInicio.Location = new System.Drawing.Point(20, 10);

            Label lblAcciones = new Label();
            if (usuarioLogueado.Role == "Administrador")
            {
                lblAcciones.Text = @"Acciones disponibles:

• Ventas → Nueva Venta
  Registra una venta rápida

• Productos → Ver Todos
  Consulta tu inventario

• Almacén → Stock Total
  Resumen de disponibilidad

• Reportes → Resumen
  Análisis completo";
            }
            else if (usuarioLogueado.Role == "Repositor")
            {
                lblAcciones.Text = @"Acciones disponibles:

• Productos → Ver Todos
  Consulta y gestiona tu inventario

• Almacén → Stock Total
  Resumen de disponibilidad

• Almacén → Movimientos de Stock
  Registra entradas/salidas de mercadería";
            }
            else
            {
                lblAcciones.Text = @"Acciones disponibles:

• Ventas → Nueva Venta
  Registra una venta rápida

• Ventas → Historial de Ventas
  Consulta tus ventas anteriores

• Productos → Ver Todos
  Consulta el inventario";
            }

            lblAcciones.Font = UIHelper.Fuentes.Pequeño;
            lblAcciones.ForeColor = UIHelper.Colores.ColorTexto;
            lblAcciones.AutoSize = true;
            lblAcciones.Location = new System.Drawing.Point(20, 65);

            panelInicio.Controls.Add(lblInicio);
            panelInicio.Controls.Add(lblAcciones);

            // ── Crear Tarjetas KPI ──
            Panel cardVentas = CrearTarjetaKPI(
                "💰 Ventas de Hoy",
                UIHelper.FormatearGuarani(totalVentasHoy),
                UIHelper.Colores.ColorPrimario,
                40, posY + 320, 250, 100,
                () => {
                    if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Vendedor")
                        AbrirFormulario(new HistorialVentasForm(gestorVentas));
                    else
                        MessageBox.Show("Acceso restringido a ventas.", "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            );

            
            Panel cardBajoStock = CrearTarjetaKPI(
                
            
            "⚠️ Stock Crítico " ,
                $"{bajoStockCount} {(bajoStockCount == 1 ? "producto" : "productos")}",
                UIHelper.Colores.ColorAdvertencia,
                310, posY + 320, 250, 100,
                () => {
                    if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Repositor")
                        AbrirFormulario(new BajoStockForm(gestor));
                    else
                        MessageBox.Show("Acceso restringido.", "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            );

            Panel cardValor = CrearTarjetaKPI(
                "📊 Valor del Inventario",
                UIHelper.FormatearGuarani(valorTotalInventario),
                UIHelper.Colores.ColorExito,
                580, posY + 320, 250, 100,
                () => {
                    if (usuarioLogueado.Role == "Administrador")
                        AbrirFormulario(new ResumenForm(gestor));
                    else
                        MessageBox.Show("Acceso restringido a administradores.", "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            );

            Panel cardClientes = CrearTarjetaKPI(
                "👥 Clientes Registrados",
                $"{totalClientes} {(totalClientes == 1 ? "cliente" : "clientes")}",
                System.Drawing.Color.FromArgb(156, 39, 176), // Morado
                850, posY + 320, 250, 100,
                () => {
                    if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Vendedor")
                        AbrirFormulario(new ClientesForm());
                    else
                        MessageBox.Show("Acceso restringido a clientes.", "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            );

            // Acción para reordenar la interfaz si la alerta es cerrada
            Action<bool> ajustarDisposicion = (bool alertaVisible) =>
            {
                int currentY = alertaVisible ? 120 : 40;
                panelInfoPrincipal.Location = new System.Drawing.Point(40, currentY);
                panelInicio.Location = new System.Drawing.Point(760, currentY);

                int cardsY = currentY + 320;
                cardVentas.Location = new System.Drawing.Point(40, cardsY);
                cardBajoStock.Location = new System.Drawing.Point(310, cardsY);
                cardValor.Location = new System.Drawing.Point(580, cardsY);
                cardClientes.Location = new System.Drawing.Point(850, cardsY);
            };

            panelContenido.Controls.Add(panelInfoPrincipal);
            panelContenido.Controls.Add(panelInicio);
            panelContenido.Controls.Add(cardVentas);
            panelContenido.Controls.Add(cardBajoStock);
            panelContenido.Controls.Add(cardValor);
            panelContenido.Controls.Add(cardClientes);

            if (bajoStockCount > 0)
            {
                Panel panelAlerta = new Panel
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 244, 229),
                    Location = new System.Drawing.Point(40, 40),
                    Size = new System.Drawing.Size(1060, 60),
                    Cursor = Cursors.Default
                };

                panelAlerta.Paint += (s, ev) =>
                {
                    using (System.Drawing.Pen pen = new System.Drawing.Pen(UIHelper.Colores.ColorAdvertencia, 2))
                    {
                        ev.Graphics.DrawRectangle(pen, 0, 0, panelAlerta.Width - 1, panelAlerta.Height - 1);
                    }
                };

                Label lblAlertaIcon = new Label
                {
                    Text = "⚠️",
                    Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold),
                    ForeColor = UIHelper.Colores.ColorAdvertencia,
                    Location = new System.Drawing.Point(15, 12),
                    AutoSize = true
                };

                Label lblAlertaText = new Label
                {
                    Text = $"¡Alerta de Stock! Hay {bajoStockCount} producto(s) con stock crítico (menos de {limiteBajoStock} unidades).",
                    Font = UIHelper.Fuentes.NormalBold,
                    ForeColor = UIHelper.Colores.ColorTexto,
                    Location = new System.Drawing.Point(55, 20),
                    AutoSize = true
                };

                Button btnVerProductos = new Button
                {
                    Text = "🔍 Ver Productos",
                    Location = new System.Drawing.Point(830, 14),
                    Width = 140,
                    Height = 32,
                    Cursor = Cursors.Hand
                };
                UIHelper.EstilizarBotonPrimario(btnVerProductos);
                btnVerProductos.BackColor = UIHelper.Colores.ColorAdvertencia;
                btnVerProductos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(230, 137, 0);
                btnVerProductos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(230, 137, 0);
                btnVerProductos.Click += (s, ev) => {
                    if (usuarioLogueado.Role == "Administrador" || usuarioLogueado.Role == "Repositor")
                        AbrirFormulario(new BajoStockForm(gestor));
                    else
                        MessageBox.Show("Acceso restringido.", "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                };

                Button btnCerrar = new Button
                {
                    Text = "✕",
                    Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold),
                    ForeColor = UIHelper.Colores.ColorTextoClaro,
                    FlatStyle = FlatStyle.Flat,
                    Location = new System.Drawing.Point(1010, 16),
                    Width = 30,
                    Height = 28,
                    Cursor = Cursors.Hand
                };
                btnCerrar.FlatAppearance.BorderSize = 0;
                btnCerrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
                btnCerrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
                btnCerrar.MouseEnter += (s, e) => btnCerrar.ForeColor = UIHelper.Colores.ColorError;
                btnCerrar.MouseLeave += (s, e) => btnCerrar.ForeColor = UIHelper.Colores.ColorTextoClaro;
                
                btnCerrar.Click += (s, ev) =>
                {
                    panelAlerta.Visible = false;
                    ajustarDisposicion(false);
                };

                panelAlerta.Controls.Add(lblAlertaIcon);
                panelAlerta.Controls.Add(lblAlertaText);
                panelAlerta.Controls.Add(btnVerProductos);
                panelAlerta.Controls.Add(btnCerrar);

                panelContenido.Controls.Add(panelAlerta);
            }

            // Limpiar controles previos de panelPrincipal
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(panelContenido);
            panelPrincipal.Controls.Add(panelEncabezado);
        }

        private Panel CrearTarjetaKPI(string titulo, string valor, System.Drawing.Color colorIndicador, int x, int y, int width, int height, Action onClickAction)
        {
            Panel tarjeta = new Panel
            {
                BackColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(width, height),
                Cursor = Cursors.Hand
            };

            tarjeta.Paint += (s, ev) =>
            {
                using (System.Drawing.Pen borderPen = new System.Drawing.Pen(UIHelper.Colores.ColorBorde, 1))
                {
                    ev.Graphics.DrawRectangle(borderPen, 0, 0, tarjeta.Width - 1, tarjeta.Height - 1);
                }
                using (System.Drawing.SolidBrush brush = new System.Drawing.SolidBrush(colorIndicador))
                {
                    ev.Graphics.FillRectangle(brush, 0, 0, 6, tarjeta.Height);
                }
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = UIHelper.Fuentes.Pequeño,
                ForeColor = UIHelper.Colores.ColorTextoClaro,
                Location = new System.Drawing.Point(18, 15),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            Label lblValor = new Label
            {
                Text = valor,
                Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold),
                ForeColor = UIHelper.Colores.ColorTexto,
                Location = new System.Drawing.Point(18, 40),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            if (onClickAction != null)
            {
                tarjeta.Click += (s, e) => onClickAction();
                lblTitulo.Click += (s, e) => onClickAction();
                lblValor.Click += (s, e) => onClickAction();
            }

            // Efecto Hover
            tarjeta.MouseEnter += (s, e) => tarjeta.BackColor = UIHelper.Colores.ColorHover;
            tarjeta.MouseLeave += (s, e) => tarjeta.BackColor = System.Drawing.Color.White;
            lblTitulo.MouseEnter += (s, e) => tarjeta.BackColor = UIHelper.Colores.ColorHover;
            lblTitulo.MouseLeave += (s, e) => tarjeta.BackColor = System.Drawing.Color.White;
            lblValor.MouseEnter += (s, e) => tarjeta.BackColor = UIHelper.Colores.ColorHover;
            lblValor.MouseLeave += (s, e) => tarjeta.BackColor = System.Drawing.Color.White;

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblValor);

            return tarjeta;
        }

        public void AbrirFormulario(Form formulario)
        {
            if (formularioActual != null && !formularioActual.IsDisposed)
            {
                formularioActual.Close();
            }

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            // Limpiar y preparar el contenedor
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(formulario);
            formulario.Show();
            formularioActual = formulario;

            // Salvaguarda para el bug de interop de ElementHost (LiveCharts) en formularios hijos
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            this.Activate();
        }

        private void MostrarValorTotal()
        {
            decimal valor = gestor.ObtenerValorTotalInventario();
            int cantidad = gestor.ObtenerCantidadTotalProductos();

            MessageBox.Show(
                $"💰 Valor Total del Inventario: {BobPartsStock.Utilities.UIHelper.FormatearGuarani(valor)}\n\n" +
                $"📦 Cantidad Total: {cantidad} unidades",
                "💼 Análisis de Valor",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void MostrarAcercaDe()
        {
            MessageBox.Show(
                "🎉 BobPartsStock v1.0\n\n" +
                "Sistema Profesional de Gestión de Inventario\n\n" +
                "Desarrollado para optimizar tu gestión de stock\n\n" +
                "© 2024 - Todos los derechos reservados",
                "ℹ️ Acerca de BobPartsStock",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void AbrirManualUsuario()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "manual.html");
                if (File.Exists(path))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
                }
                else
                {
                    MessageBox.Show("El archivo de manual no se encuentra en: " + path, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el manual de usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RealizarBackup()
        {
            try
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Base de datos SQLite (*.db)|*.db";
                    sfd.FileName = $"bobparts_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
                    sfd.Title = "Guardar Copia de Seguridad";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        string dbPath = DatabaseHelper.DbFileName;
                        if (!File.Exists(dbPath))
                        {
                            MessageBox.Show("No se encontró el archivo de base de datos actual.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        SQLiteConnection.ClearAllPools();
                        
                        using (var source = new SQLiteConnection(DatabaseHelper.ConnectionString))
                        using (var destination = new SQLiteConnection($"Data Source={sfd.FileName};Version=3;"))
                        {
                            source.Open();
                            destination.Open();
                            source.BackupDatabase(destination, "main", "main", -1, null, 0);
                        }

                        MessageBox.Show("Copia de seguridad realizada con éxito.", "Backup Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar el backup: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RealizarRestauracion()
        {
            try
            {
                var confirmResult = MessageBox.Show(
                    "¿Está seguro de que desea restaurar la base de datos?\nEsta acción reemplazará TODOS los datos actuales por los de la copia de seguridad y reiniciará la aplicación.",
                    "Confirmar Restauración",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult != DialogResult.Yes) return;

                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Base de datos SQLite (*.db)|*.db";
                    ofd.Title = "Seleccionar Copia de Seguridad para Restaurar";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string backupPath = ofd.FileName;
                        string dbPath = DatabaseHelper.DbFileName;

                        if (formularioActual != null)
                        {
                            formularioActual.Close();
                            formularioActual = null;
                        }

                        SQLiteConnection.ClearAllPools();
                        GC.Collect();
                        GC.WaitForPendingFinalizers();

                        File.Copy(backupPath, dbPath, true);

                        MessageBox.Show(
                            "Base de datos restaurada con éxito. La aplicación se reiniciará para cargar los nuevos datos.",
                            "Restauración Completada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        Application.Restart();
                        Environment.Exit(0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al restaurar la base de datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RealizarRestauracionFabrica()
        {
            try
            {
                var confirmResult1 = MessageBox.Show(
                    "⚠️ ¡ADVERTENCIA CRÍTICA!\n\n" +
                    "Esta acción borrará permanentemente toda la información del sistema (productos, clientes, ventas y configuraciones).\n" +
                    "Se restablecerá el usuario administrador por defecto ('admin' con contraseña 'admin').\n\n" +
                    "¿Está absolutamente seguro de que desea realizar la restauración de fábrica?",
                    "Restauración de Fábrica - Paso 1",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult1 != DialogResult.Yes) return;

                var confirmResult2 = MessageBox.Show(
                    "Por favor, confirme una vez más.\n¿Realmente desea eliminar todos los datos y reiniciar el sistema a su estado de fábrica?",
                    "Confirmación Final - Paso 2",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult2 != DialogResult.Yes) return;

                string dbPath = DatabaseHelper.DbFileName;

                if (formularioActual != null)
                {
                    formularioActual.Close();
                    formularioActual = null;
                }

                SQLiteConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (File.Exists(dbPath))
                {
                    File.Delete(dbPath);
                }

                DatabaseHelper.Inicializar();

                MessageBox.Show(
                    "El sistema se ha restablecido de fábrica con éxito. La aplicación se reiniciará ahora.",
                    "Restauración de Fábrica Completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Application.Restart();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar la restauración de fábrica: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
