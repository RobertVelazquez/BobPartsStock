using System;

namespace BobPartsStock.Models
{
    public class MovimientoInventario
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } // Nombre del producto para visualización
        public string Tipo { get; set; } // "Entrada" o "Salida"
        public int Cantidad { get; set; }
        public string Motivo { get; set; }
        public string UsuarioNombre { get; set; }
        public DateTime Fecha { get; set; }
    }
}
