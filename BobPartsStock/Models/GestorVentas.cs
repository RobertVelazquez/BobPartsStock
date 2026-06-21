using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using BobPartsStock.Utilities;

namespace BobPartsStock.Models
{
    public class GestorVentas
    {
        public List<Venta> ObtenerHistorialVentas()
        {
            // Un solo LEFT JOIN trae ventas y detalles en una única consulta.
            // Antes: 1 query por ventas + 1 query por cada venta = N+1 queries.
            // Ahora: siempre 1 query, sin importar cuántas ventas existan.
            // Además unimos con Clientes para obtener el NumeroIdentidad como ClienteRUC.
            const string sql = @"
                SELECT
                    v.Id             AS VentaId,
                    v.Fecha,
                    v.Total,
                    v.ClienteId,
                    v.ClienteNombre,
                    c.NumeroIdentidad AS ClienteRUC,
                    v.VendedorNombre,
                    v.EsFactura,
                    v.NumFactura,
                    dv.ProductoId,
                    dv.ProductoNombre,
                    dv.Cantidad      AS DetCantidad,
                    dv.PrecioUnitario
                FROM Ventas v
                LEFT JOIN Clientes c ON v.ClienteId = c.Id
                LEFT JOIN DetallesVenta dv ON dv.VentaId = v.Id
                ORDER BY v.Fecha DESC, v.Id";

            // Usamos un Dictionary para agrupar filas por VentaId sin duplicar objetos Venta.
            var ventasPorId = new Dictionary<int, Venta>();
            // Lista separada para preservar el orden de llegada (ORDER BY Fecha DESC).
            var ordenLlegada = new List<int>();

            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int ventaId = Convert.ToInt32(reader["VentaId"]);

                        // Primera vez que vemos esta venta → crearla
                        if (!ventasPorId.TryGetValue(ventaId, out Venta venta))
                        {
                            venta = new Venta
                            {
                                Id             = ventaId,
                                Fecha          = Convert.ToDateTime(reader["Fecha"]),
                                ClienteId      = reader["ClienteId"]      != DBNull.Value ? (int?)Convert.ToInt32(reader["ClienteId"]) : null,
                                ClienteNombre  = reader["ClienteNombre"]  != DBNull.Value ? reader["ClienteNombre"].ToString()  : "Público general",
                                ClienteRUC     = reader["ClienteRUC"]     != DBNull.Value ? reader["ClienteRUC"].ToString()     : null,
                                VendedorNombre = reader["VendedorNombre"] != DBNull.Value ? reader["VendedorNombre"].ToString() : "(Sin registro)",
                                EsFactura      = reader["EsFactura"]      != DBNull.Value && Convert.ToInt32(reader["EsFactura"]) == 1,
                                NumFactura     = reader["NumFactura"]      != DBNull.Value ? reader["NumFactura"].ToString() : null
                            };
                            ventasPorId[ventaId] = venta;
                            ordenLlegada.Add(ventaId);
                        }

                        // Agregar detalle si existe (LEFT JOIN puede traer NULL cuando la venta no tiene detalles)
                        if (reader["ProductoId"] != DBNull.Value)
                        {
                            venta.Detalles.Add(new DetalleVenta
                            {
                                ProductoId     = Convert.ToInt32(reader["ProductoId"]),
                                ProductoNombre = reader["ProductoNombre"].ToString(),
                                Cantidad       = Convert.ToInt32(reader["DetCantidad"]),
                                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"])
                            });
                        }
                    }
                }
            }

            // Devolver en el orden original (Fecha DESC)
            return ordenLlegada.Select(id => ventasPorId[id]).ToList();
        }

        public void RegistrarVenta(Venta venta)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var cmdVenta = new SQLiteCommand(
                            "INSERT INTO Ventas (Fecha, Total, ClienteId, ClienteNombre, VendedorNombre, EsFactura, NumFactura) " +
                            "VALUES (@Fecha, @Total, @ClienteId, @ClienteNombre, @VendedorNombre, @EsFactura, @NumFactura); " +
                            "SELECT last_insert_rowid();",
                            conn, transaction);
                        cmdVenta.Parameters.AddWithValue("@Fecha",         venta.Fecha == default ? DateTime.Now : venta.Fecha);
                        cmdVenta.Parameters.AddWithValue("@Total",         venta.Total);
                        cmdVenta.Parameters.AddWithValue("@ClienteId",     venta.ClienteId.HasValue ? (object)venta.ClienteId.Value : DBNull.Value);
                        cmdVenta.Parameters.AddWithValue("@ClienteNombre",  string.IsNullOrWhiteSpace(venta.ClienteNombre)  ? (object)DBNull.Value : venta.ClienteNombre);
                        cmdVenta.Parameters.AddWithValue("@VendedorNombre", string.IsNullOrWhiteSpace(venta.VendedorNombre) ? (object)DBNull.Value : venta.VendedorNombre);
                        cmdVenta.Parameters.AddWithValue("@EsFactura",     venta.EsFactura ? 1 : 0);
                        cmdVenta.Parameters.AddWithValue("@NumFactura",    string.IsNullOrWhiteSpace(venta.NumFactura) ? (object)DBNull.Value : venta.NumFactura);

                        venta.Id = Convert.ToInt32(cmdVenta.ExecuteScalar());

                        foreach (var detalle in venta.Detalles)
                        {
                            var cmdDetalle = new SQLiteCommand(@"
                                INSERT INTO DetallesVenta (VentaId, ProductoId, ProductoNombre, Cantidad, PrecioUnitario) 
                                VALUES (@VentaId, @ProductoId, @ProductoNombre, @Cantidad, @PrecioUnitario)", conn, transaction);
                            cmdDetalle.Parameters.AddWithValue("@VentaId", venta.Id);
                            cmdDetalle.Parameters.AddWithValue("@ProductoId", detalle.ProductoId);
                            cmdDetalle.Parameters.AddWithValue("@ProductoNombre", detalle.ProductoNombre);
                            cmdDetalle.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                            cmdDetalle.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                            cmdDetalle.ExecuteNonQuery();

                            // La condición "AND Cantidad >= @Cantidad" evita que el stock quede negativo
                            // aunque haya dos operaciones concurrentes sobre el mismo producto.
                            var cmdUpdateStock = new SQLiteCommand(
                                "UPDATE Productos SET Cantidad = Cantidad - @Cantidad " +
                                "WHERE Id = @ProductoId AND Cantidad >= @Cantidad",
                                conn, transaction);
                            cmdUpdateStock.Parameters.AddWithValue("@Cantidad",    detalle.Cantidad);
                            cmdUpdateStock.Parameters.AddWithValue("@ProductoId",  detalle.ProductoId);

                            int filasAfectadas = cmdUpdateStock.ExecuteNonQuery();
                            if (filasAfectadas == 0)
                            {
                                // Stock insuficiente al momento de confirmar → abortar toda la venta
                                throw new InvalidOperationException(
                                    $"Stock insuficiente para '{detalle.ProductoNombre}'. " +
                                    $"Se solicitaron {detalle.Cantidad} unidades pero ya no hay disponibles. " +
                                    "La venta fue cancelada.");
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
