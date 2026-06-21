// Ejemplos de Código - Extensiones para BobPartsStock

// ============================================================
// EJEMPLO 1: Agregar Persistencia con SQLite
// ============================================================

/*
using System.Data.SQLite;

namespace BobPartsStock.Data
{
    public class RepositorioProductoSQLite
    {
        private string connectionString = "Data Source=Inventario.db;Version=3;";

        public void CrearBaseDatos()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Productos (
                    Id INTEGER PRIMARY KEY,
                    Nombre TEXT NOT NULL,
                    Codigo TEXT UNIQUE NOT NULL,
                    Descripcion TEXT,
                    Precio REAL NOT NULL,
                    Cantidad INTEGER NOT NULL,
                    Categoria TEXT,
                    FechaCreacion DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public void GuardarProducto(Producto producto)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO Productos 
                    (Nombre, Codigo, Descripcion, Precio, Cantidad, Categoria) 
                    VALUES (@nombre, @codigo, @desc, @precio, @cantidad, @categoria)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@nombre", producto.Nombre);
                    command.Parameters.AddWithValue("@codigo", producto.Codigo);
                    command.Parameters.AddWithValue("@desc", producto.Descripcion ?? "");
                    command.Parameters.AddWithValue("@precio", producto.Precio);
                    command.Parameters.AddWithValue("@cantidad", producto.Cantidad);
                    command.Parameters.AddWithValue("@categoria", producto.Categoria ?? "");

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Producto> ObtenerTodos()
        {
            List<Producto> productos = new List<Producto>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Productos";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                Id = (int)reader["Id"],
                                Nombre = (string)reader["Nombre"],
                                Codigo = (string)reader["Codigo"],
                                Descripcion = (string)reader["Descripcion"],
                                Precio = (decimal)reader["Precio"],
                                Cantidad = (int)reader["Cantidad"],
                                Categoria = (string)reader["Categoria"]
                            });
                        }
                    }
                }
            }

            return productos;
        }
    }
}
*/

// ============================================================
// EJEMPLO 2: Agregar Exportación a Excel
// ============================================================

/*
using System.IO;
using System.Text;

namespace BobPartsStock.Utilities
{
    public static class ExcelExporter
    {
        public static void ExportarInventario(List<Producto> productos, string rutaArchivo)
        {
            StringBuilder sb = new StringBuilder();

            // Encabezados
            sb.AppendLine("ID,Código,Nombre,Descripción,Precio,Cantidad,Categoría");

            // Datos
            foreach (var producto in productos)
            {
                sb.AppendLine($"{producto.Id},\"{producto.Codigo}\",\"{producto.Nombre}\"," +
                    $"\"{producto.Descripcion}\",{producto.Precio},{producto.Cantidad},\"{producto.Categoria}\"");
            }

            // Guardar archivo
            File.WriteAllText(rutaArchivo, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Inventario exportado a: {rutaArchivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
*/

// ============================================================
// EJEMPLO 3: Agregar Historial de Cambios
// ============================================================

/*
using System;

namespace BobPartsStock.Models
{
    public class MovimientoInventario
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int CantidadAnterior { get; set; }
        public int CantidadNueva { get; set; }
        public string Tipo { get; set; } // "Entrada", "Salida", "Ajuste"
        public string Razon { get; set; }
        public DateTime Fecha { get; set; }
        public string UsuarioId { get; set; }
    }

    public class GestorMovimientos
    {
        private List<MovimientoInventario> movimientos = new List<MovimientoInventario>();

        public void RegistrarMovimiento(int productoId, int cantidadAnterior, 
            int cantidadNueva, string tipo, string razon, string usuarioId)
        {
            movimientos.Add(new MovimientoInventario
            {
                ProductoId = productoId,
                CantidadAnterior = cantidadAnterior,
                CantidadNueva = cantidadNueva,
                Tipo = tipo,
                Razon = razon,
                Fecha = DateTime.Now,
                UsuarioId = usuarioId
            });
        }

        public List<MovimientoInventario> ObtenerHistorialProducto(int productoId)
        {
            return movimientos.Where(m => m.ProductoId == productoId).ToList();
        }
    }
}
*/

// ============================================================
// EJEMPLO 4: Agregar Búsqueda Avanzada
// ============================================================

/*
namespace BobPartsStock.Models
{
    public class FiltroProducto
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public int? CantidadMinima { get; set; }
        public int? CantidadMaxima { get; set; }
        public decimal? PrecioMinimo { get; set; }
        public decimal? PrecioMaximo { get; set; }
    }

    public partial class GestorInventario
    {
        public List<Producto> BuscarAvanzado(FiltroProducto filtro)
        {
            var resultado = productos.AsEnumerable();

            if (!string.IsNullOrEmpty(filtro.Nombre))
                resultado = resultado.Where(p => p.Nombre.IndexOf(filtro.Nombre, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!string.IsNullOrEmpty(filtro.Categoria))
                resultado = resultado.Where(p => p.Categoria == filtro.Categoria);

            if (filtro.CantidadMinima.HasValue)
                resultado = resultado.Where(p => p.Cantidad >= filtro.CantidadMinima);

            if (filtro.CantidadMaxima.HasValue)
                resultado = resultado.Where(p => p.Cantidad <= filtro.CantidadMaxima);

            if (filtro.PrecioMinimo.HasValue)
                resultado = resultado.Where(p => p.Precio >= filtro.PrecioMinimo);

            if (filtro.PrecioMaximo.HasValue)
                resultado = resultado.Where(p => p.Precio <= filtro.PrecioMaximo);

            return resultado.ToList();
        }
    }
}
*/

// ============================================================
// EJEMPLO 5: Agregar Validación Avanzada
// ============================================================

/*
namespace BobPartsStock.Utilities
{
    public static class ValidadorProducto
    {
        public static List<string> Validar(Producto producto, List<Producto> productosExistentes)
        {
            List<string> errores = new List<string>();

            // Validar nombre
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                errores.Add("El nombre es requerido");

            if (producto.Nombre?.Length > 100)
                errores.Add("El nombre no puede exceder 100 caracteres");

            // Validar código
            if (string.IsNullOrWhiteSpace(producto.Codigo))
                errores.Add("El código es requerido");

            // Verificar código duplicado
            if (productosExistentes.Any(p => p.Codigo == producto.Codigo && p.Id != producto.Id))
                errores.Add("El código ya existe");

            // Validar precio
            if (producto.Precio < 0)
                errores.Add("El precio no puede ser negativo");

            // Validar cantidad
            if (producto.Cantidad < 0)
                errores.Add("La cantidad no puede ser negativa");

            // Validar categoría
            if (string.IsNullOrWhiteSpace(producto.Categoria))
                errores.Add("La categoría es requerida");

            return errores;
        }
    }
}
*/

// ============================================================
// EJEMPLO 6: Agregar Gráficas
// ============================================================

/*
using System.Windows.Forms.DataVisualization.Charting;

namespace BobPartsStock.Views
{
    public class GraficasForm : Form
    {
        private Chart chartStockPorCategoria;
        private GestorInventario gestor;

        public GraficasForm(GestorInventario gestor)
        {
            this.gestor = gestor;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gráficas de Inventario";
            this.Size = new System.Drawing.Size(800, 600);

            chartStockPorCategoria = new Chart();
            chartStockPorCategoria.Dock = DockStyle.Fill;

            ChartArea chartArea = new ChartArea();
            chartStockPorCategoria.ChartAreas.Add(chartArea);

            Series series = new Series("Stock por Categoría");
            series.ChartType = SeriesChartType.Column;

            var categorias = gestor.ObtenerCategorias();
            foreach (var categoria in categorias)
            {
                var cantidad = gestor.BuscarPorCategoria(categoria).Sum(p => p.Cantidad);
                series.Points.AddXY(categoria, cantidad);
            }

            chartStockPorCategoria.Series.Add(series);
            this.Controls.Add(chartStockPorCategoria);
        }
    }
}
*/

// ============================================================
// Notas:
// - Estos ejemplos son solo demostraciones
// - Para usarlos, descomenta el código necesario
// - Requiere agregar referencias adicionales (NuGet)
// - Para SQLite: Install-Package System.Data.SQLite
// - Para Gráficas: Ya incluido en .NET Framework
// ============================================================
