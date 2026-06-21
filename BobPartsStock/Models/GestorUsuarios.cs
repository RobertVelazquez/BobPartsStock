using System;
using System.Collections.Generic;
using System.Data.SQLite;
using BobPartsStock.Utilities;

namespace BobPartsStock.Models
{
    public class GestorUsuarios
    {
        public User ValidarLogin(string username, string password)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                // Buscamos por username; la verificación del password se hace en memoria con el hash.
                var cmd = new SQLiteCommand("SELECT * FROM Usuarios WHERE Username = @Username", conn);
                cmd.Parameters.AddWithValue("@Username", username);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedPassword = reader["Password"].ToString();
                        if (PasswordHelper.VerifyPassword(password, storedPassword))
                        {
                            return new User
                            {
                                Id       = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                Password = storedPassword,
                                Role     = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<User> ObtenerTodos()
        {
            var lista = new List<User>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Usuarios", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public void AgregarUsuario(User user)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    INSERT INTO Usuarios (Username, Password, Role) VALUES (@Username, @Password, @Role);
                    SELECT last_insert_rowid();", conn);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                // Hashear la contraseña antes de persistir
                cmd.Parameters.AddWithValue("@Password", PasswordHelper.HashPassword(user.Password));
                cmd.Parameters.AddWithValue("@Role", user.Role);

                user.Id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            AuditHelper.RegistrarAuditoria("Usuarios", "Crear",
                $"Usuario creado: Id={user.Id}, Username='{user.Username}', Rol='{user.Role}'");
        }

        public void ActualizarUsuario(User user)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                // Si user.Password está vacío el admin no quiso cambiarlo → conservar el hash actual.
                // Si no está vacío, asumir que es texto plano nuevo y hashearlo.
                string passwordAGuardar;
                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    // Recuperar el hash existente para no sobreescribirlo
                    var cmdSelect = new SQLiteCommand("SELECT Password FROM Usuarios WHERE Id = @Id", conn);
                    cmdSelect.Parameters.AddWithValue("@Id", user.Id);
                    passwordAGuardar = cmdSelect.ExecuteScalar()?.ToString() ?? "";
                }
                else
                {
                    passwordAGuardar = PasswordHelper.HashPassword(user.Password);
                }

                var cmd = new SQLiteCommand(
                    "UPDATE Usuarios SET Username = @Username, Password = @Password, Role = @Role WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", passwordAGuardar);
                cmd.Parameters.AddWithValue("@Role",     user.Role);
                cmd.Parameters.AddWithValue("@Id",       user.Id);
                cmd.ExecuteNonQuery();
            }

            AuditHelper.RegistrarAuditoria("Usuarios", "Editar",
                $"Usuario editado: Id={user.Id}, Username='{user.Username}', Rol='{user.Role}'");
        }

        public void EliminarUsuario(int id)
        {
            string detalle = $"Usuario eliminado: Id={id}";
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    var cmdSel = new SQLiteCommand("SELECT Username, Role FROM Usuarios WHERE Id = @Id", conn);
                    cmdSel.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmdSel.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            detalle = $"Usuario eliminado: Id={id}, Username='{reader["Username"]}', Rol='{reader["Role"]}'";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // La lectura previa es solo para el detalle del log de auditoría.
                // Si falla (ej. BD ocupada) continuamos con el detalle genérico.
                System.Diagnostics.Debug.WriteLine($"[EliminarUsuario] No se pudo obtener detalle del usuario Id={id}: {ex.Message}");
            }

            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Usuarios WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            AuditHelper.RegistrarAuditoria("Usuarios", "Eliminar", detalle);
        }
    }
}
