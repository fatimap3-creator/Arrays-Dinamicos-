using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eje5Minimarket
{
    public class DetalleVenta
    {
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }

        public DetalleVenta(Producto producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }

        public decimal SubTotal()
        {
            return Producto.Precio * Cantidad;
        }

        public override string ToString()
        {
            return Producto.Nombre +
                " - Cantidad: " + Cantidad +
                " - SubTotal: Q " + SubTotal().ToString("0.00");

        }
    }
}