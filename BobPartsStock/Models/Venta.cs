using System;
using System.Collections.Generic;

namespace BobPartsStock.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public List<DetalleVenta> Detalles { get; set; }
        public int? ClienteId { get; set; }
        public string ClienteNombre { get; set; }

        /// <summary>RUC o Cédula de Identidad del cliente. Vacío si es público general.</summary>
        public string ClienteRUC { get; set; }

        public string VendedorNombre { get; set; }

        /// <summary>Indica si se emitió factura formal (true) o ticket (false).</summary>
        public bool EsFactura { get; set; }

        /// <summary>Número de factura correlativo. Ej: "001-001-0000001".</summary>
        public string NumFactura { get; set; }

        public Venta()
        {
            Detalles = new List<DetalleVenta>();
            Fecha = DateTime.Now;
        }

        public decimal Total
        {
            get
            {
                decimal total = 0;
                foreach (var detalle in Detalles)
                {
                    total += detalle.Subtotal;
                }
                return total;
            }
        }
    }

    public class DetalleVenta
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal
        {
            get { return Cantidad * PrecioUnitario; }
        }
    }
}
