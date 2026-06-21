using System;
using System.Collections.Generic;
using System.Data.SQLite;
using BobPartsStock.Utilities;

namespace BobPartsStock.Models
{
    public class GestorClientes
    {
        public List<Cliente> ObtenerTodos()
        {
            var lista = new List<Cliente>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Clientes", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Cliente
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString(),
                            NumeroIdentidad = reader["NumeroIdentidad"].ToString(),
                            Telefono = reader["Telefono"].ToString(),
                            Direccion = reader["Direccion"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public void AgregarCliente(Cliente cliente)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    INSERT INTO Clientes (Nombre, NumeroIdentidad, Telefono, Direccion) 
                    VALUES (@Nombre, @NumeroIdentidad, @Telefono, @Direccion);
                    SELECT last_insert_rowid();", conn);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@NumeroIdentidad", cliente.NumeroIdentidad);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono ?? "");
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? "");
                
                cliente.Id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            AuditHelper.RegistrarAuditoria("Clientes", "Crear", 
                $"Cliente creado: Id={cliente.Id}, Nombre='{cliente.Nombre}', Identidad='{cliente.NumeroIdentidad}'");
        }

        public void ActualizarCliente(Cliente cliente)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    UPDATE Clientes 
                    SET Nombre = @Nombre, NumeroIdentidad = @NumeroIdentidad, 
                        Telefono = @Telefono, Direccion = @Direccion 
                    WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@NumeroIdentidad", cliente.NumeroIdentidad);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono ?? "");
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? "");
                cmd.Parameters.AddWithValue("@Id", cliente.Id);
                cmd.ExecuteNonQuery();
            }

            AuditHelper.RegistrarAuditoria("Clientes", "Editar", 
                $"Cliente editado: Id={cliente.Id}, Nombre='{cliente.Nombre}', Identidad='{cliente.NumeroIdentidad}'");
        }

        public void EliminarCliente(int id)
        {
            string detalle = $"Cliente eliminado: Id={id}";
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    var cmdSel = new SQLiteCommand("SELECT Nombre, NumeroIdentidad FROM Clientes WHERE Id = @Id", conn);
                    cmdSel.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmdSel.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            detalle = $"Cliente eliminado: Id={id}, Nombre='{reader["Nombre"]}', Identidad='{reader["NumeroIdentidad"]}'";
                        }
                    }
                }
            }
            catch {}

            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM Clientes WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            AuditHelper.RegistrarAuditoria("Clientes", "Eliminar", detalle);
        }

        public List<Cliente> BuscarClientes(string query)
        {
            var lista = new List<Cliente>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Clientes WHERE Nombre LIKE @Query OR NumeroIdentidad LIKE @Query", conn);
                cmd.Parameters.AddWithValue("@Query", "%" + query + "%");
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Cliente
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString(),
                            NumeroIdentidad = reader["NumeroIdentidad"].ToString(),
                            Telefono = reader["Telefono"].ToString(),
                            Direccion = reader["Direccion"].ToString()
                        });
                    }
                }
            }
            return lista;
        }
    }
}
