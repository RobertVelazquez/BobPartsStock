using System;
using System.Data.SQLite;
using BobPartsStock.Utilities;

namespace BobPartsStock.Models
{
    /// <summary>
    /// CRUD de la configuración de empresa y generación de número de factura correlativo.
    /// </summary>
    public class GestorConfigEmpresa
    {
        // ── Lectura ─────────────────────────────────────────────────────────
        public ConfigEmpresa ObtenerConfig()
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM ConfigEmpresa WHERE Id = 1", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearConfig(reader);
                    }
                }
            }
            // Si por alguna razón no existe, devolver config vacía
            return new ConfigEmpresa();
        }

        // ── Escritura ────────────────────────────────────────────────────────
        public void GuardarConfig(ConfigEmpresa cfg)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    INSERT OR REPLACE INTO ConfigEmpresa
                        (Id, NombreEmpresa, RUC, Direccion, Telefono, NumTimbrado, InicioTimbrado, FinTimbrado, NumFacturaActual, CotizacionUSD, CotizacionBRL, BackupRuta, BackupAuto, BackupUltimaFecha)
                    VALUES
                        (1, @NombreEmpresa, @RUC, @Direccion, @Telefono, @NumTimbrado, @InicioTimbrado, @FinTimbrado, @NumFacturaActual, @CotizacionUSD, @CotizacionBRL, @BackupRuta, @BackupAuto, @BackupUltimaFecha);",
                    conn);

                cmd.Parameters.AddWithValue("@NombreEmpresa",    cfg.NombreEmpresa    ?? "");
                cmd.Parameters.AddWithValue("@RUC",              cfg.RUC              ?? "");
                cmd.Parameters.AddWithValue("@Direccion",        cfg.Direccion        ?? "");
                cmd.Parameters.AddWithValue("@Telefono",         cfg.Telefono         ?? "");
                cmd.Parameters.AddWithValue("@NumTimbrado",      cfg.NumTimbrado      ?? "");
                cmd.Parameters.AddWithValue("@InicioTimbrado",   cfg.InicioTimbrado   ?? "");
                cmd.Parameters.AddWithValue("@FinTimbrado",      cfg.FinTimbrado      ?? "");
                cmd.Parameters.AddWithValue("@NumFacturaActual", cfg.NumFacturaActual);
                cmd.Parameters.AddWithValue("@CotizacionUSD",     cfg.CotizacionUSD);
                cmd.Parameters.AddWithValue("@CotizacionBRL",     cfg.CotizacionBRL);
                cmd.Parameters.AddWithValue("@BackupRuta",       cfg.BackupRuta       ?? "");
                cmd.Parameters.AddWithValue("@BackupAuto",       cfg.BackupAuto ? 1 : 0);
                cmd.Parameters.AddWithValue("@BackupUltimaFecha", cfg.BackupUltimaFecha ?? "");
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarFechaUltimoBackup(string fecha)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("UPDATE ConfigEmpresa SET BackupUltimaFecha = @Fecha WHERE Id = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@Fecha", fecha);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Numeración correlativa ───────────────────────────────────────────
        /// <summary>
        /// Devuelve el número de factura actual formateado (ej: "001-001-0000001")
        /// e incrementa el contador en la BD de forma atómica.
        /// </summary>
        public string GenerarNumFactura()
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Leer número actual
                        var cmdLeer = new SQLiteCommand(
                            "SELECT NumFacturaActual, NumTimbrado FROM ConfigEmpresa WHERE Id = 1",
                            conn, tx);
                        int num;
                        string timbrado;
                        using (var r = cmdLeer.ExecuteReader())
                        {
                            r.Read();
                            num      = Convert.ToInt32(r["NumFacturaActual"]);
                            timbrado = r["NumTimbrado"].ToString();
                        }

                        // Incrementar
                        var cmdInc = new SQLiteCommand(
                            "UPDATE ConfigEmpresa SET NumFacturaActual = NumFacturaActual + 1 WHERE Id = 1",
                            conn, tx);
                        cmdInc.ExecuteNonQuery();

                        tx.Commit();

                        // Formato: TimbradoPadded-000-0000000
                        // Si el timbrado está vacío se usa "001" como sucursal y "001" como caja
                        return $"001-001-{num:D7}";
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ── Mapeo privado ────────────────────────────────────────────────────
        private ConfigEmpresa MapearConfig(SQLiteDataReader reader)
        {
            return new ConfigEmpresa
            {
                Id              = Convert.ToInt32(reader["Id"]),
                NombreEmpresa   = reader["NombreEmpresa"].ToString(),
                RUC             = reader["RUC"].ToString(),
                Direccion       = reader["Direccion"].ToString(),
                Telefono        = reader["Telefono"].ToString(),
                NumTimbrado     = reader["NumTimbrado"].ToString(),
                InicioTimbrado  = reader["InicioTimbrado"].ToString(),
                FinTimbrado     = reader["FinTimbrado"].ToString(),
                NumFacturaActual = Convert.ToInt32(reader["NumFacturaActual"]),
                CotizacionUSD    = reader["CotizacionUSD"] != DBNull.Value ? Convert.ToDecimal(reader["CotizacionUSD"]) : 7500m,
                CotizacionBRL    = reader["CotizacionBRL"] != DBNull.Value ? Convert.ToDecimal(reader["CotizacionBRL"]) : 1400m,
                BackupRuta      = reader["BackupRuta"] != DBNull.Value ? reader["BackupRuta"].ToString() : "",
                BackupAuto      = reader["BackupAuto"] != DBNull.Value && Convert.ToInt32(reader["BackupAuto"]) == 1,
                BackupUltimaFecha = reader["BackupUltimaFecha"] != DBNull.Value ? reader["BackupUltimaFecha"].ToString() : ""
            };
        }
    }
}
