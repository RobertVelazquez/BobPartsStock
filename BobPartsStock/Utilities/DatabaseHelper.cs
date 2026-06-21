using System;
using System.Data.SQLite;
using System.IO;

namespace BobPartsStock.Utilities
{
    public static class DatabaseHelper
    {
        /// <summary>
        /// Carpeta de datos de la aplicación.
        /// En Windows: C:\Users\{usuario}\AppData\Roaming\BobPartsStock\
        /// </summary>
        public static readonly string AppDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BobPartsStock");

        public static readonly string DbFileName = Path.Combine(AppDataFolder, "bobparts.db");

        public static readonly string ConnectionString = $"Data Source={DbFileName};Version=3;";

        public static void Inicializar()
        {
            // Crear el directorio de AppData si no existe
            if (!Directory.Exists(AppDataFolder))
                Directory.CreateDirectory(AppDataFolder);

            // ── Migración desde versiones anteriores ──────────────────────────────
            // Si existe un bobparts.db junto al ejecutable (formato antiguo), copiarlo
            // a AppData y eliminarlo del directorio original para no usarlo más.
            string dbLegada = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "bobparts.db");

            bool isNew = !File.Exists(DbFileName);

            if (isNew && File.Exists(dbLegada))
            {
                // Hay datos previos → copiar en lugar de crear vacío
                File.Copy(dbLegada, DbFileName);
                isNew = false; // La BD copiada ya tiene tablas y datos

                try { File.Delete(dbLegada); }
                catch { /* Si no se puede borrar, no es crítico */ }
            }
            else if (isNew)
            {
                SQLiteConnection.CreateFile(DbFileName);
            }


            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                if (isNew)
                {
                    string createProductos = @"
                        CREATE TABLE Productos (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Codigo TEXT NOT NULL,
                            Descripcion TEXT,
                            Precio REAL NOT NULL,
                            Cantidad INTEGER NOT NULL,
                            Categoria TEXT,
                            FechaCreacion DATETIME NOT NULL
                        );";

                    string createVentas = @"
                        CREATE TABLE Ventas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Fecha DATETIME NOT NULL,
                            Total REAL NOT NULL
                        );";

                    string createUsuarios = @"
                        CREATE TABLE Usuarios (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            Password TEXT NOT NULL,
                            Role TEXT NOT NULL
                        );";

                    string createDetalleVentas = @"
                        CREATE TABLE DetallesVenta (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            VentaId INTEGER NOT NULL,
                            ProductoId INTEGER NOT NULL,
                            ProductoNombre TEXT NOT NULL,
                            Cantidad INTEGER NOT NULL,
                            PrecioUnitario REAL NOT NULL,
                            FOREIGN KEY(VentaId) REFERENCES Ventas(Id),
                            FOREIGN KEY(ProductoId) REFERENCES Productos(Id)
                        );";

                    using (var cmd = new SQLiteCommand(createProductos, connection)) cmd.ExecuteNonQuery();
                    using (var cmd = new SQLiteCommand(createVentas, connection)) cmd.ExecuteNonQuery();
                    using (var cmd = new SQLiteCommand(createDetalleVentas, connection)) cmd.ExecuteNonQuery();
                    using (var cmd = new SQLiteCommand(createUsuarios, connection)) cmd.ExecuteNonQuery();

                    string insertAdmin = @"
                        INSERT INTO Usuarios (Username, Password, Role) 
                        VALUES ('admin', 'admin', 'Administrador');";
                    using (var cmd = new SQLiteCommand(insertAdmin, connection)) cmd.ExecuteNonQuery();
                }

                // Migración: agregar PrecioCosto a Productos si no existe
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE Productos ADD COLUMN PrecioCosto REAL NOT NULL DEFAULT 0;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Asegurar que la tabla Clientes exista en actualizaciones
                string createClientes = @"
                    CREATE TABLE IF NOT EXISTS Clientes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        NumeroIdentidad TEXT NOT NULL,
                        Telefono TEXT,
                        Direccion TEXT
                    );";
                using (var cmd = new SQLiteCommand(createClientes, connection)) cmd.ExecuteNonQuery();

                // Migración: agregar ClienteId y ClienteNombre a Ventas si no existen
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE Ventas ADD COLUMN ClienteId INTEGER REFERENCES Clientes(Id);", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE Ventas ADD COLUMN ClienteNombre TEXT;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Migración: agregar VendedorNombre a Ventas si no existe
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE Ventas ADD COLUMN VendedorNombre TEXT;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Migración: agregar EsFactura a Ventas si no existe
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE Ventas ADD COLUMN EsFactura INTEGER NOT NULL DEFAULT 0;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Migración: agregar NumFactura a Ventas si no existe
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE Ventas ADD COLUMN NumFactura TEXT;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Crear tabla ConfigEmpresa si no existe
                string createConfigEmpresa = @"
                    CREATE TABLE IF NOT EXISTS ConfigEmpresa (
                        Id                INTEGER PRIMARY KEY AUTOINCREMENT,
                        NombreEmpresa     TEXT NOT NULL DEFAULT '',
                        RUC               TEXT NOT NULL DEFAULT '',
                        Direccion         TEXT NOT NULL DEFAULT '',
                        Telefono          TEXT NOT NULL DEFAULT '',
                        NumTimbrado       TEXT NOT NULL DEFAULT '',
                        InicioTimbrado    TEXT NOT NULL DEFAULT '',
                        FinTimbrado       TEXT NOT NULL DEFAULT '',
                        NumFacturaActual  INTEGER NOT NULL DEFAULT 1,
                        CotizacionUSD     REAL NOT NULL DEFAULT 7500,
                        CotizacionBRL     REAL NOT NULL DEFAULT 1400
                    );";
                using (var cmd = new SQLiteCommand(createConfigEmpresa, connection))
                    cmd.ExecuteNonQuery();

                // Migración: agregar CotizacionUSD a ConfigEmpresa si no existe (para bases de datos creadas antes)
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE ConfigEmpresa ADD COLUMN CotizacionUSD REAL NOT NULL DEFAULT 7500;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Migración: agregar CotizacionBRL a ConfigEmpresa si no existe (para bases de datos creadas antes)
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE ConfigEmpresa ADD COLUMN CotizacionBRL REAL NOT NULL DEFAULT 1400;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name"))
                { /* La columna ya existe — se puede ignorar con seguridad */ }


                // Crear tabla AuditLog si no existe
                string createAuditLog = @"
                    CREATE TABLE IF NOT EXISTS AuditLog (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Tabla TEXT NOT NULL,
                        Accion TEXT NOT NULL,
                        UsuarioId INTEGER,
                        Fecha DATETIME NOT NULL,
                        Detalle TEXT
                    );";
                using (var cmd = new SQLiteCommand(createAuditLog, connection))
                    cmd.ExecuteNonQuery();

                // Crear tabla MovimientosInventario si no existe
                string createMovimientos = @"
                    CREATE TABLE IF NOT EXISTS MovimientosInventario (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductoId INTEGER NOT NULL,
                        Tipo TEXT NOT NULL,
                        Cantidad INTEGER NOT NULL,
                        Motivo TEXT NOT NULL,
                        UsuarioNombre TEXT NOT NULL,
                        Fecha DATETIME NOT NULL,
                        FOREIGN KEY(ProductoId) REFERENCES Productos(Id)
                    );";
                using (var cmd = new SQLiteCommand(createMovimientos, connection))
                    cmd.ExecuteNonQuery();

                // Migración: agregar campos de backup a ConfigEmpresa si no existen
                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE ConfigEmpresa ADD COLUMN BackupRuta TEXT NOT NULL DEFAULT '';", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name")) { }

                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE ConfigEmpresa ADD COLUMN BackupAuto INTEGER NOT NULL DEFAULT 0;", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name")) { }

                try
                {
                    using (var cmd = new SQLiteCommand("ALTER TABLE ConfigEmpresa ADD COLUMN BackupUltimaFecha TEXT NOT NULL DEFAULT '';", connection))
                        cmd.ExecuteNonQuery();
                }
                catch (SQLiteException ex) when (ex.Message.Contains("duplicate column name")) { }

                // Migración de seguridad: hashear contraseñas en texto plano
                MigrarContraseniasTextoPlano(connection);
            }
        }

        public static void EjecutarBackupAutomaticoSiCorresponde()
        {
            try
            {
                var gestor = new BobPartsStock.Models.GestorConfigEmpresa();
                var config = gestor.ObtenerConfig();
                if (config.BackupAuto && !string.IsNullOrWhiteSpace(config.BackupRuta))
                {
                    string hoy = DateTime.Today.ToString("yyyyMMdd");
                    if (config.BackupUltimaFecha != hoy)
                    {
                        if (!Directory.Exists(config.BackupRuta))
                        {
                            Directory.CreateDirectory(config.BackupRuta);
                        }

                        string archivoDestino = Path.Combine(config.BackupRuta, $"bobparts_backup_{hoy}.db");

                        SQLiteConnection.ClearAllPools();
                        using (var source = new SQLiteConnection(ConnectionString))
                        using (var destination = new SQLiteConnection($"Data Source={archivoDestino};Version=3;"))
                        {
                            source.Open();
                            destination.Open();
                            source.BackupDatabase(destination, "main", "main", -1, null, 0);
                        }

                        gestor.ActualizarFechaUltimoBackup(hoy);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en backup automático: " + ex.Message);
            }
        }

        /// <summary>
        /// Detecta usuarios cuya contraseña aún está en texto plano (sin el separador ':' del formato
        /// salt:hash) y las reemplaza por hashes seguros SHA-256 + salt.
        /// Se ejecuta en cada inicio; es idempotente: ignora las ya hasheadas.
        /// </summary>
        private static void MigrarContraseniasTextoPlano(SQLiteConnection connection)
        {
            // Leer todos los usuarios
            var usuarios = new System.Collections.Generic.List<(int Id, string Password)>();
            using (var cmd = new SQLiteCommand("SELECT Id, Password FROM Usuarios", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    usuarios.Add((
                        Convert.ToInt32(reader["Id"]),
                        reader["Password"].ToString()
                    ));
                }
            }

            foreach (var (id, password) in usuarios)
            {
                if (!PasswordHelper.IsHashed(password))
                {
                    // Contraseña en texto plano → hashear y actualizar
                    string hashed = PasswordHelper.HashPassword(password);
                    using (var cmd = new SQLiteCommand(
                        "UPDATE Usuarios SET Password = @Password WHERE Id = @Id", connection))
                    {
                        cmd.Parameters.AddWithValue("@Password", hashed);
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
