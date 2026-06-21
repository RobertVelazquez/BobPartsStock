using System;

namespace BobPartsStock.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }

        /// <summary>Precio de costo (compra). 0 si no fue ingresado.</summary>
        public decimal PrecioCosto { get; set; }

        public int Cantidad { get; set; }
        public string Categoria { get; set; }
        public DateTime FechaCreacion { get; set; }

        // ── Propiedades calculadas de rentabilidad ──────────────────────────

        /// <summary>
        /// Margen de ganancia porcentual sobre el precio de venta.
        /// Retorna 0 si Precio = 0 o PrecioCosto no fue definido.
        /// Fórmula: (Precio - PrecioCosto) / Precio * 100
        /// </summary>
        public decimal Margen =>
            Precio > 0 && PrecioCosto > 0
                ? Math.Round((Precio - PrecioCosto) / Precio * 100m, 1)
                : 0m;

        /// <summary>
        /// Ganancia potencial total para el stock actual:
        /// (Precio - PrecioCosto) × Cantidad
        /// </summary>
        public decimal GananciaPotencial =>
            PrecioCosto > 0
                ? (Precio - PrecioCosto) * Cantidad
                : 0m;

        public Producto()
        {
            FechaCreacion = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Nombre} ({Codigo}) - Cantidad: {Cantidad}";
        }
    }
}
