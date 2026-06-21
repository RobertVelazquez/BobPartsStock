using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class HistorialAuditoriaForm : Form
    {
        private GestorAuditoria gestorAuditoria;
        
        // Controles UI
        private TextBox txtBuscar;
        private ComboBox cbUsuario;
        private ComboBox cbTabla;
        private ComboBox cbAccion;
        private Button btnLimpiar;
        private Button btnExportExcel;
        private Button btnExportPdf;
        private DataGridView dgvAuditoria;

        // Caché de auditoría en memoria
        private List<AuditEntry> todosLosRegistros;
        private bool cargandoFiltros = false;

        public HistorialAuditoriaForm()
        {
            this.gestorAuditoria = new GestorAuditoria();
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.Text = "📋 Historial de Auditoría - BobPartsStock";
            this.Size = new Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // 1. Encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "📋 Historial de Auditoría del Sistema",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            panelEncabezado.Controls.Add(lblEncabezado);
            this.Controls.Add(panelEncabezado);

            // 2. Toolbar para Filtros y Exportaciones
            Panel panelToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = UIHelper.Colores.ColorFondoSecundario,
                Padding = new Padding(15, 5, 15, 5)
            };
            this.Controls.Add(panelToolbar);

            // Filtro: Buscar texto
            Label lblBuscar = new Label { Text = "🔎 Buscar texto:", Location = new Point(15, 10), Font = UIHelper.Fuentes.Pequeño };
            txtBuscar = new TextBox { Location = new Point(15, 30), Width = 200 };
            UIHelper.EstilizarTextBox(txtBuscar);
            txtBuscar.TextChanged += (s, e) => AplicarFiltros();

            // Filtro: Usuario
            Label lblUsuario = new Label { Text = "👤 Usuario:", Location = new Point(230, 10), Font = UIHelper.Fuentes.Pequeño };
            cbUsuario = new ComboBox { Location = new Point(230, 30), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            UIHelper.EstilizarComboBox(cbUsuario);
            cbUsuario.SelectedIndexChanged += (s, e) => AplicarFiltros();

            // Filtro: Tabla / Entidad
            Label lblTabla = new Label { Text = "📊 Tabla/Entidad:", Location = new Point(395, 10), Font = UIHelper.Fuentes.Pequeño };
            cbTabla = new ComboBox { Location = new Point(395, 30), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            UIHelper.EstilizarComboBox(cbTabla);
            cbTabla.SelectedIndexChanged += (s, e) => AplicarFiltros();

            // Filtro: Acción
            Label lblAccion = new Label { Text = "⚡ Acción:", Location = new Point(560, 10), Font = UIHelper.Fuentes.Pequeño };
            cbAccion = new ComboBox { Location = new Point(560, 30), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            UIHelper.EstilizarComboBox(cbAccion);
            cbAccion.SelectedIndexChanged += (s, e) => AplicarFiltros();

            // Botón Limpiar Filtros
            btnLimpiar = new Button { Text = "🧹 Limpiar", Location = new Point(695, 30), Width = 110, Height = 32 };
            UIHelper.EstilizarBotonSecundario(btnLimpiar);
            btnLimpiar.Click += (s, e) => RestablecerFiltros();

            // Botón Exportar Excel
            btnExportExcel = new Button { Text = "📊 Excel", Location = new Point(815, 30), Width = 120, Height = 32 };
            UIHelper.EstilizarBotonExito(btnExportExcel);
            btnExportExcel.Click += (s, e) => ReporteHelper.ExportarExcel(dgvAuditoria, "Historial de Auditoría");

            // Botón Exportar PDF
            btnExportPdf = new Button
            {
                Text = "📄 PDF",
                Location = new Point(945, 30),
                Width = 120,
                Height = 32,
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExportPdf.FlatAppearance.BorderSize = 0;
            btnExportPdf.Font = UIHelper.Fuentes.BotonPequeno;
            btnExportPdf.Click += (s, e) => ReporteHelper.ExportarPDF(dgvAuditoria, "Historial de Auditoría");

            panelToolbar.Controls.Add(lblBuscar);
            panelToolbar.Controls.Add(txtBuscar);
            panelToolbar.Controls.Add(lblUsuario);
            panelToolbar.Controls.Add(cbUsuario);
            panelToolbar.Controls.Add(lblTabla);
            panelToolbar.Controls.Add(cbTabla);
            panelToolbar.Controls.Add(lblAccion);
            panelToolbar.Controls.Add(cbAccion);
            panelToolbar.Controls.Add(btnLimpiar);
            panelToolbar.Controls.Add(btnExportExcel);
            panelToolbar.Controls.Add(btnExportPdf);

            // 3. Grid de auditoría
            dgvAuditoria = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                ReadOnly = true
            };
            UIHelper.EstilizarDataGridView(dgvAuditoria);

            // Configurar Columnas
            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 60 });
            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Fecha", 
                DataPropertyName = "Fecha", 
                Width = 160, 
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" } 
            });
            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Usuario", DataPropertyName = "UsuarioNombre", Width = 130 });
            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Entidad/Tabla", DataPropertyName = "Tabla", Width = 140 });
            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Acción", DataPropertyName = "Accion", Name = "ColAccion", Width = 110 });
            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Detalles de Operación", DataPropertyName = "Detalle", Width = 450 });

            // Estilos dinámicos para las celdas de Acción
            dgvAuditoria.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var colName = dgvAuditoria.Columns[e.ColumnIndex].Name;
                if (colName == "ColAccion" && e.Value != null)
                {
                    string accion = e.Value.ToString().ToUpper();
                    if (accion.Contains("DELETE") || accion.Contains("ELIMINAR") || accion.Contains("BAJA"))
                    {
                        e.CellStyle.ForeColor = UIHelper.Colores.ColorError;
                        e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
                    }
                    else if (accion.Contains("INSERT") || accion.Contains("CREAR") || accion.Contains("ALTA"))
                    {
                        e.CellStyle.ForeColor = UIHelper.Colores.ColorExito;
                        e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
                    }
                    else if (accion.Contains("UPDATE") || accion.Contains("MODIFICAR") || accion.Contains("EDITAR"))
                    {
                        e.CellStyle.ForeColor = UIHelper.Colores.ColorAdvertencia;
                        e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
                    }
                    else if (accion.Contains("LOGIN") || accion.Contains("ACCESO"))
                    {
                        e.CellStyle.ForeColor = Color.DarkCyan;
                        e.CellStyle.Font = UIHelper.Fuentes.NormalBold;
                    }
                }
            };

            this.Controls.Add(dgvAuditoria);

            // Ajuste de orden de controles
            panelEncabezado.SendToBack();
            panelToolbar.SendToBack();
            dgvAuditoria.BringToFront();
        }

        private void CargarDatos()
        {
            try
            {
                // Cargar registros
                todosLosRegistros = gestorAuditoria.ObtenerTodos();

                cargandoFiltros = true;

                // Cargar filtros dinámicos
                // Usuarios
                var usuarios = todosLosRegistros
                    .Select(r => r.UsuarioNombre)
                    .Where(u => !string.IsNullOrEmpty(u))
                    .Distinct()
                    .OrderBy(u => u)
                    .ToList();
                cbUsuario.Items.Clear();
                cbUsuario.Items.Add("Todos");
                cbUsuario.Items.AddRange(usuarios.ToArray());
                cbUsuario.SelectedIndex = 0;

                // Tablas
                var tablas = gestorAuditoria.ObtenerTablasAuditadas();
                cbTabla.Items.Clear();
                cbTabla.Items.Add("Todas");
                cbTabla.Items.AddRange(tablas.ToArray());
                cbTabla.SelectedIndex = 0;

                // Acciones
                var acciones = gestorAuditoria.ObtenerAccionesAuditadas();
                cbAccion.Items.Clear();
                cbAccion.Items.Add("Todas");
                cbAccion.Items.AddRange(acciones.ToArray());
                cbAccion.SelectedIndex = 0;

                cargandoFiltros = false;

                AplicarFiltros();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al cargar datos de auditoría:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFiltros()
        {
            if (cargandoFiltros || todosLosRegistros == null) return;

            string search = txtBuscar.Text.Trim().ToLower();
            string userFilter = cbUsuario.SelectedItem?.ToString();
            string tableFilter = cbTabla.SelectedItem?.ToString();
            string actionFilter = cbAccion.SelectedItem?.ToString();

            var filtrado = todosLosRegistros.AsEnumerable();

            // Búsqueda de texto libre
            if (!string.IsNullOrEmpty(search))
            {
                filtrado = filtrado.Where(r => 
                    r.Detalle.ToLower().Contains(search) || 
                    r.Tabla.ToLower().Contains(search) || 
                    r.Accion.ToLower().Contains(search) ||
                    r.UsuarioNombre.ToLower().Contains(search) ||
                    r.Id.ToString().Contains(search)
                );
            }

            // Filtro por usuario
            if (!string.IsNullOrEmpty(userFilter) && userFilter != "Todos")
            {
                filtrado = filtrado.Where(r => r.UsuarioNombre == userFilter);
            }

            // Filtro por tabla
            if (!string.IsNullOrEmpty(tableFilter) && tableFilter != "Todas")
            {
                filtrado = filtrado.Where(r => r.Tabla == tableFilter);
            }

            // Filtro por acción
            if (!string.IsNullOrEmpty(actionFilter) && actionFilter != "Todas")
            {
                filtrado = filtrado.Where(r => r.Accion == actionFilter);
            }

            dgvAuditoria.DataSource = filtrado.ToList();
        }

        private void RestablecerFiltros()
        {
            cargandoFiltros = true;
            txtBuscar.Text = "";
            cbUsuario.SelectedIndex = 0;
            cbTabla.SelectedIndex = 0;
            cbAccion.SelectedIndex = 0;
            cargandoFiltros = false;
            AplicarFiltros();
        }
    }
}
