using System;
using System.Windows.Forms;
using BobPartsStock.Models;
using BobPartsStock.Utilities;

namespace BobPartsStock.Views
{
    public partial class BajoStockForm : Form
    {
        private GestorInventario gestor;
        private DataGridView dgvBajoStock;
        private NumericUpDown numLimite;

        public BajoStockForm(GestorInventario gestor)
        {
            this.gestor = gestor;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "⚠️ Productos Bajo Stock - BobPartsStock";
            this.Size = new System.Drawing.Size(1100, 650);
            this.BackColor = UIHelper.Colores.ColorFondo;
            UIHelper.EstilizarFormulario(this);

            // Panel de encabezado
            Panel panelEncabezado = UIHelper.CrearPanelEncabezado();
            Label lblEncabezado = new Label
            {
                Text = "⚠️ Productos Bajo Stock",
                Font = UIHelper.Fuentes.TituloPrincipal,
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 20)
            };
            panelEncabezado.Controls.Add(lblEncabezado);

            // Panel de filtro
            Panel panelFiltro = new Panel();
            panelFiltro.Dock = DockStyle.Top;
            panelFiltro.Height = 70;
            panelFiltro.BackColor = UIHelper.Colores.ColorFondoSecundario;
            panelFiltro.Padding = new Padding(20);

            Label lblLimite = new Label 
            { 
                Text = "📉 Mostrar productos con cantidad menor que:", 
                Location = new System.Drawing.Point(20, 18), 
                AutoSize = true,
                Font = UIHelper.Fuentes.NormalBold,
                ForeColor = UIHelper.Colores.ColorTexto
            };

            int limiteGuardado = Properties.Settings.Default.LimiteBajoStock;
            if (limiteGuardado <= 0) limiteGuardado = 50;

            numLimite = new NumericUpDown 
            { 
                Location = new System.Drawing.Point(370, 14), 
                Width = 80, 
                Value = limiteGuardado, 
                Maximum = 1000,
                Height = 32
            };

            Button btnActualizar = new Button 
            { 
                Text = "🔄 Actualizar", 
                Location = new System.Drawing.Point(460, 12), 
                Width = 120, 
                Height = 32 
            };
            UIHelper.EstilizarBotonPrimario(btnActualizar);
            btnActualizar.Click += (s, e) => ActualizarFiltro();

            panelFiltro.Controls.Add(lblLimite);
            panelFiltro.Controls.Add(numLimite);
            panelFiltro.Controls.Add(btnActualizar);

            // Crear DataGridView
            dgvBajoStock = new DataGridView();
            dgvBajoStock.Dock = DockStyle.Fill;
            dgvBajoStock.AllowUserToAddRows = false;
            dgvBajoStock.AutoGenerateColumns = false;
            dgvBajoStock.ReadOnly = true;

            UIHelper.EstilizarDataGridView(dgvBajoStock);

            // Columnas
            dgvBajoStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            dgvBajoStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 300 });
            dgvBajoStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Cantidad", 
                DataPropertyName = "Cantidad", 
                Width = 100, 
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    BackColor = System.Drawing.Color.FromArgb(255, 238, 224),
                    ForeColor = UIHelper.Colores.ColorAdvertencia,
                    Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleRight
                } 
            });
            dgvBajoStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código", DataPropertyName = "Codigo", Width = 100 });
            dgvBajoStock.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Precio", 
                DataPropertyName = "Precio", 
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            this.Controls.Add(dgvBajoStock);
            this.Controls.Add(panelFiltro);
            this.Controls.Add(panelEncabezado);

            this.Load += (s, e) => ActualizarFiltro();
        }

        private void ActualizarFiltro()
        {
            int limite = (int)numLimite.Value;
            
            // Guardar de forma persistente el límite de stock bajo configurado
            Properties.Settings.Default.LimiteBajoStock = limite;
            Properties.Settings.Default.Save();

            var productos = gestor.ObtenerTodos();
            var bajoStock = productos.FindAll(p => p.Cantidad < limite);
            dgvBajoStock.DataSource = bajoStock;
            this.Text = $"⚠️ Productos Bajo Stock ({bajoStock.Count}) - BobPartsStock";
        }
    }
}
