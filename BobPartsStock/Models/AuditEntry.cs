using System;

namespace BobPartsStock.Models
{
    public class AuditEntry
    {
        public int Id { get; set; }
        public string Tabla { get; set; }
        public string Accion { get; set; }
        public int? UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } // Nombre del usuario obtenido mediante un JOIN
        public DateTime Fecha { get; set; }
        public string Detalle { get; set; }
    }
}
