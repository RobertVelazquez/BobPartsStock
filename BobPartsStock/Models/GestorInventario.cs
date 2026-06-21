using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using BobPartsStock.Utilities;


namespace BobPartsStock.Models
{
    public class GestorInventario
    {
        public GestorInventario()
        {
            // Los datos ahora se gestionan directamente contra la base de datos SQLite
        }

        private Producto MapearProducto(SQLiteDataReader reader)
        {
            return new Producto
            {
                Id            = Convert.ToInt32(reader["Id"]),
                Nombre        = reader["Nombre"].ToString(),
                Codigo        = reader["Codigo"].ToString(),
                Descripcion   = reader["Descripcion"]?.ToString(),
                Precio        = Convert.ToDecimal(reader["Precio"]),
                PrecioCosto   = reader["PrecioCosto"] != DBNull.Value ? Convert.ToDecimal(reader["PrecioCosto"]) : 0m,
                Cantidad      = Convert.ToInt32(reader["Cantidad"]),
                Categoria     = reader["Categoria"] != DBNull.Value ? reader["Categoria"].ToString() : "",
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
            };
        }

        public List<Producto> ObtenerTodos()
        {
            var lista = new List<Producto>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Productos", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(MapearProducto(reader));
                    }
                }
            }
            return lista;
        }

        public Producto ObtenerPorId(int id)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Productos WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearProducto(reader);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Busca un producto por código exacto (ideal para lectores de código de barras).
        /// La comparación es insensible a mayúsculas/minúsculas.
        /// Retorna null si no se encuentra ningún producto.
        /// </summary>
        public Producto ObtenerPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return null;

            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                // COLLATE NOCASE permite la comparación insensible en SQLite
                var cmd = new SQLiteCommand(
                    "SELECT * FROM Productos WHERE Codigo = @Codigo COLLATE NOCASE LIMIT 1", conn);
                cmd.Parameters.AddWithValue("@Codigo", codigo.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapearProducto(reader);
                }
            }
            return null;
        }


        public void AgregarProducto(Producto producto)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    INSERT INTO Productos (Nombre, Codigo, Descripcion, Precio, PrecioCosto, Cantidad, Categoria, FechaCreacion) 
                    VALUES (@Nombre, @Codigo, @Descripcion, @Precio, @PrecioCosto, @Cantidad, @Categoria, @FechaCreacion);
                    SELECT last_insert_rowid();", conn);
                cmd.Parameters.AddWithValue("@Nombre",       producto.Nombre);
                cmd.Parameters.AddWithValue("@Codigo",       producto.Codigo);
                cmd.Parameters.AddWithValue("@Descripcion",  producto.Descripcion ?? "");
                cmd.Parameters.AddWithValue("@Precio",       producto.Precio);
                cmd.Parameters.AddWithValue("@PrecioCosto",  producto.PrecioCosto);
                cmd.Parameters.AddWithValue("@Cantidad",     producto.Cantidad);
                cmd.Parameters.AddWithValue("@Categoria",    string.IsNullOrWhiteSpace(producto.Categoria) ? (object)DBNull.Value : producto.Categoria);
                cmd.Parameters.AddWithValue("@FechaCreacion", producto.FechaCreacion == default ? DateTime.Now : producto.FechaCreacion);
                
                producto.Id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            AuditHelper.RegistrarAuditoria("Productos", "Crear", 
                $"Producto creado: Id={producto.Id}, Nombre='{producto.Nombre}', Código='{producto.Codigo}', Precio={producto.Precio}, Cantidad={producto.Cantidad}");
        }

        public void ActualizarProducto(Producto producto)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    UPDATE Productos 
                    SET Nombre = @Nombre, Codigo = @Codigo, Descripcion = @Descripcion, 
                        Precio = @Precio, PrecioCosto = @PrecioCosto,
                        Cantidad = @Cantidad, Categoria = @Categoria 
                    WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Nombre",      producto.Nombre);
                cmd.Parameters.AddWithValue("@Codigo",      producto.Codigo);
                cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion ?? "");
                cmd.Parameters.AddWithValue("@Precio",      producto.Precio);
                cmd.Parameters.AddWithValue("@PrecioCosto", producto.PrecioCosto);
                cmd.Parameters.AddWithValue("@Cantidad",    producto.Cantidad);
                cmd.Parameters.AddWithValue("@Categoria",   string.IsNullOrWhiteSpace(producto.Categoria) ? (object)DBNull.Value : producto.Categoria);
                cmd.Parameters.AddWithValue("@Id",          producto.Id);
                cmd.ExecuteNonQuery();
            }

            AuditHelper.RegistrarAuditoria("Productos", "Editar", 
                $"Producto editado: Id={producto.Id}, Nombre='{producto.Nombre}', Código='{producto.Codigo}', Precio={producto.Precio}, Cantidad={producto.Cantidad}");
        }

        public void EliminarProducto(int id)
        {
            var prod = ObtenerPorId(id);
            string detalle = prod != null
                ? $"Producto eliminado: Id={id}, Nombre='{prod.Nombre}', Código='{prod.Codigo}'"
                : $"Producto eliminado: Id={id} (Detalles no encontrados)";

            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Productos WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            AuditHelper.RegistrarAuditoria("Productos", "Eliminar", detalle);
        }

        public List<Producto> BuscarPorNombre(string nombre)
        {
            var lista = new List<Producto>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Productos WHERE Nombre LIKE @Nombre", conn);
                cmd.Parameters.AddWithValue("@Nombre", "%" + nombre + "%");
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(MapearProducto(reader));
                    }
                }
            }
            return lista;
        }

        public List<Producto> BuscarPorCategoria(string categoria)
        {
            var lista = new List<Producto>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Productos WHERE Categoria = @Categoria", conn);
                cmd.Parameters.AddWithValue("@Categoria", categoria);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(MapearProducto(reader));
                    }
                }
            }
            return lista;
        }

        public List<string> ObtenerCategorias()
        {
            var categorias = new List<string>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT DISTINCT Categoria FROM Productos WHERE Categoria IS NOT NULL AND Categoria != ''", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categorias.Add(reader["Categoria"].ToString());
                    }
                }
            }
            return categorias;
        }

        public decimal ObtenerValorTotalInventario()
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT SUM(Precio * Cantidad) FROM Productos", conn);
                var result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }
        }

        public int ObtenerCantidadTotalProductos()
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT SUM(Cantidad) FROM Productos", conn);
                var result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }

        public void RegistrarMovimiento(MovimientoInventario mov)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insertar registro de movimiento
                        var cmdInsert = new SQLiteCommand(@"
                            INSERT INTO MovimientosInventario (ProductoId, Tipo, Cantidad, Motivo, UsuarioNombre, Fecha)
                            VALUES (@ProductoId, @Tipo, @Cantidad, @Motivo, @UsuarioNombre, @Fecha)", conn, transaction);
                        cmdInsert.Parameters.AddWithValue("@ProductoId", mov.ProductoId);
                        cmdInsert.Parameters.AddWithValue("@Tipo", mov.Tipo);
                        cmdInsert.Parameters.AddWithValue("@Cantidad", mov.Cantidad);
                        cmdInsert.Parameters.AddWithValue("@Motivo", mov.Motivo);
                        cmdInsert.Parameters.AddWithValue("@UsuarioNombre", mov.UsuarioNombre);
                        cmdInsert.Parameters.AddWithValue("@Fecha", mov.Fecha == default ? DateTime.Now : mov.Fecha);
                        cmdInsert.ExecuteNonQuery();

                        // 2. Actualizar stock del producto
                        string sqlUpdate = "";
                        if (mov.Tipo == "Entrada")
                        {
                            sqlUpdate = "UPDATE Productos SET Cantidad = Cantidad + @Cantidad WHERE Id = @ProductoId";
                        }
                        else // Salida
                        {
                            // Evitar stock negativo en la base de datos
                            sqlUpdate = "UPDATE Productos SET Cantidad = Cantidad - @Cantidad WHERE Id = @ProductoId AND Cantidad >= @Cantidad";
                        }

                        var cmdUpdate = new SQLiteCommand(sqlUpdate, conn, transaction);
                        cmdUpdate.Parameters.AddWithValue("@Cantidad", mov.Cantidad);
                        cmdUpdate.Parameters.AddWithValue("@ProductoId", mov.ProductoId);

                        int filasAfectadas = cmdUpdate.ExecuteNonQuery();
                        if (filasAfectadas == 0 && mov.Tipo == "Salida")
                        {
                            throw new InvalidOperationException("Stock insuficiente para realizar esta salida.");
                        }

                        transaction.Commit();

                        // 3. Registrar auditoría general
                        AuditHelper.RegistrarAuditoria("Productos", "Ajuste Stock", 
                            $"Ajuste de stock ({mov.Tipo}): ProductoId={mov.ProductoId}, Cantidad={mov.Cantidad}, Motivo='{mov.Motivo}', Usuario='{mov.UsuarioNombre}'");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<MovimientoInventario> ObtenerMovimientos()
        {
            var lista = new List<MovimientoInventario>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var sql = @"
                    SELECT m.*, p.Nombre AS ProductoNombre
                    FROM MovimientosInventario m
                    JOIN Productos p ON m.ProductoId = p.Id
                    ORDER BY m.Fecha DESC";
                
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new MovimientoInventario
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            ProductoId = Convert.ToInt32(reader["ProductoId"]),
                            ProductoNombre = reader["ProductoNombre"].ToString(),
                            Tipo = reader["Tipo"].ToString(),
                            Cantidad = Convert.ToInt32(reader["Cantidad"]),
                            Motivo = reader["Motivo"].ToString(),
                            UsuarioNombre = reader["UsuarioNombre"].ToString(),
                            Fecha = Convert.ToDateTime(reader["Fecha"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}
