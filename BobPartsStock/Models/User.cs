using System;

namespace BobPartsStock.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Administrador", "Vendedor" o "Repositor"
    }
}
