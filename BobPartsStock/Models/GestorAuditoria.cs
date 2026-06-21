using System;
using System.Collections.Generic;
using System.Data.SQLite;
using BobPartsStock.Utilities;

namespace BobPartsStock.Models
{
    public class GestorAuditoria
    {
        public List<AuditEntry> ObtenerTodos()
        {
            var lista = new List<AuditEntry>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var sql = @"
                    SELECT a.*, u.Username AS UsuarioNombre
                    FROM AuditLog a
                    LEFT JOIN Usuarios u ON a.UsuarioId = u.Id
                    ORDER BY a.Fecha DESC";
                
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var entry = new AuditEntry
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Tabla = reader["Tabla"].ToString(),
                            Accion = reader["Accion"].ToString(),
                            UsuarioId = reader["UsuarioId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UsuarioId"]),
                            UsuarioNombre = reader["UsuarioNombre"] == DBNull.Value ? "Sistema" : reader["UsuarioNombre"].ToString(),
                            Fecha = Convert.ToDateTime(reader["Fecha"]),
                            Detalle = reader["Detalle"].ToString()
                        };
                        lista.Add(entry);
                    }
                }
            }
            return lista;
        }

        public List<string> ObtenerTablasAuditadas()
        {
            var lista = new List<string>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var sql = "SELECT DISTINCT Tabla FROM AuditLog ORDER BY Tabla ASC";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var t = reader["Tabla"].ToString();
                        if (!string.IsNullOrWhiteSpace(t))
                            lista.Add(t);
                    }
                }
            }
            return lista;
        }

        public List<string> ObtenerAccionesAuditadas()
        {
            var lista = new List<string>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var sql = "SELECT DISTINCT Accion FROM AuditLog ORDER BY Accion ASC";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var a = reader["Accion"].ToString();
                        if (!string.IsNullOrWhiteSpace(a))
                            lista.Add(a);
                    }
                }
            }
            return lista;
        }
    }
}
