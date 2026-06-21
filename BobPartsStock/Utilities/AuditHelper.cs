using System;
using System.Data.SQLite;

namespace BobPartsStock.Utilities
{
    public static class AuditHelper
    {
        public static void RegistrarAuditoria(string tabla, string accion, string detalle)
        {
            try
            {
                int? usuarioId = SessionHelper.UsuarioActual?.Id;
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand(@"
                        INSERT INTO AuditLog (Tabla, Accion, UsuarioId, Fecha, Detalle)
                        VALUES (@Tabla, @Accion, @UsuarioId, @Fecha, @Detalle)", conn);
                    cmd.Parameters.AddWithValue("@Tabla", tabla);
                    cmd.Parameters.AddWithValue("@Accion", accion);
                    cmd.Parameters.AddWithValue("@UsuarioId", usuarioId.HasValue ? (object)usuarioId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Detalle", detalle ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al registrar auditoría: " + ex.Message);
            }
        }
    }
}
