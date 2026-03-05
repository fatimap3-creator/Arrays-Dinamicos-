using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eje5Minimarket
{
    public class Venta
    {
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }
        public Cliente Cliente { get; set; }
        public List<DetalleVenta> Detalles { get; set; }

        public Venta(int numero, Cliente cliente)
        {
            Numero = numero;
            Cliente = cliente;
            Fecha = DateTime.Now;
            Detalles = new List<DetalleVenta>();
        }

        public void AgregarDetalle(DetalleVenta detalle)
        {
            Detalles.Add(detalle);
        }

        public decimal Total()
        {
            return Detalles.Sum(d => d.SubTotal());
        }
    }
}
