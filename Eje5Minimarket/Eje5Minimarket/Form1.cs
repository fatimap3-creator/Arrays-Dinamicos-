using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eje5Minimarket
{
    public partial class Form1 : Form
    {
        //Lista que almacena todos los clientes
        List<Cliente> listaClientes = new List<Cliente>();
        List<Venta> listaVentas = new List<Venta>();
        Venta ventaActual;
        int contadorVentas = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrearVenta_Click(object sender, EventArgs e)
        {
            //Obtener el id del cliente ingresado
            int idCliente = int.Parse(txtIdCliente.Text);
            Cliente cliente = listaClientes.FirstOrDefault(c => c.Id == idCliente);


            ventaActual = new Venta(listaVentas.Count + 1,cliente);

            MessageBox.Show("Venta creada de manera correcta");
        }
        
        //Agregar producto a la venta 
        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            //Obtener datos del producto 
            int idProducto = int.Parse(txtIdProducto.Text);
            string nombreProducto = txtNombreProducto.Text;
            decimal precio = decimal.Parse(txtPrecio.Text);
            int cantidad = int.Parse(txtCantidad.Text);

            Producto producto = new Producto(idProducto, nombreProducto, precio);

            DetalleVenta detalle = new DetalleVenta(producto, cantidad);

            ventaActual.AgregarDetalle(detalle);

            lstDetalles.Items.Add(detalle);

            lstDetalles.Items.Add(producto.Nombre + " - Cantidad: " + cantidad + " - Subtotal:" + detalle.SubTotal());

            lblTotal.Text = "Total: Q" + ventaActual.Total().ToString("0.00");

            MessageBox.Show("Producto agregado");

        }

        //Boton para guardar venta
        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            //Agregar la venta actual a la lista general
            listaVentas.Add(ventaActual);

            contadorVentas++;

            MessageBox.Show("Venta guardada correctamente");

            lstDetalles.Items.Clear();
            lblTotal.Text = "Total : 0";
        }

        private void txtIdCliente_TextChanged(object sender, EventArgs e)
        {

        }

        //Boton Finalizar venta 
        private void btnFinalizarVenta_Click(object sender, EventArgs e)
        {
            //Para verificar que exista una venta activa 
            if (ventaActual == null)
            {
                MessageBox.Show("No hay venta activa.");
                return;
            }

            listaVentas.Add(ventaActual);

            MessageBox.Show("Venta guardada correctamente.");

            //Reinicia la venta actual 
            ventaActual = null;

            lstDetalles.Items.Clear();
            lblTotal.Text = "Total: Q 0.00";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //Ver historial de ventas 
        private void btnVerHistorial_Click(object sender, EventArgs e)
        {
            lstHistorialVentas.Items.Clear();

            foreach (Venta v in listaVentas)
            {
                lstHistorialVentas.Items.Add(
                    "Venta #" + v.Numero +
                    " - Cliente: " + v.Cliente.Nombre +
                    " - Total: Q " + v.Total().ToString("0.00")
                );
            }
        }

        //Total vendido del dia 
        private void btnTotalDia_Click(object sender, EventArgs e)
        {
            decimal totalDia = listaVentas.Sum(v => v.Total());

            MessageBox.Show("Total vendido del día: Q " + totalDia.ToString("0.00"));
        }

        private void btnTicketPromedio_Click(object sender, EventArgs e)
        {
            if (listaVentas.Count == 0)
            {
                MessageBox.Show("No hay ventas.");
                return;
            }
            //Calcular promedio
            decimal promedio = listaVentas.Average(v => v.Total());

            MessageBox.Show("Ticket promedio: Q " + promedio.ToString("0.00"));
        }

        //Venta mayor y menor
        private void btnMayorMenor_Click(object sender, EventArgs e)
        {
            if (listaVentas.Count == 0)
            {
                MessageBox.Show("No hay ventas registradas.");
                return;
            }

            //Para ordenar Ventas 
            Venta mayor = listaVentas.OrderByDescending(v => v.Total()).First();
            Venta menor = listaVentas.OrderBy(v => v.Total()).First();

            MessageBox.Show(
                "Venta Mayor:\n" +
        "Venta #" + mayor.Numero +
        " - Total: Q " + mayor.Total().ToString("0.00") +
        "\n\nVenta Menor:\n" +
        "Venta #" + menor.Numero +
        " - Total: Q " + menor.Total().ToString("0.00")
                );
        }

        //Para el producto mas vendido
        private void btnProductoMasVendido_Click(object sender, EventArgs e)
        {
            if (listaVentas.Count == 0)
            {
                MessageBox.Show("No hay ventas registradas.");
                return;
            }

            // Unir todos los detalles de todas las ventas
            var todosDetalles = listaVentas.SelectMany(v => v.Detalles);

            // Producto más vendido por unidades
            var masUnidades = todosDetalles
                .GroupBy(d => d.Producto.Nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    CantidadTotal = g.Sum(d => d.Cantidad)
                })
                .OrderByDescending(x => x.CantidadTotal)
                .First();

            // Producto que más ingresos generó
            var masIngresos = todosDetalles
                .GroupBy(d => d.Producto.Nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    TotalIngresos = g.Sum(d => d.SubTotal())
                })
                .OrderByDescending(x => x.TotalIngresos)
                .First();

            MessageBox.Show(
                "Más vendido por unidades:\n" +
                masUnidades.Nombre +
                " - Cantidad: " + masUnidades.CantidadTotal +

                "\n\nMás vendido por ingresos:\n" +
                masIngresos.Nombre +
                " - Total: Q " + masIngresos.TotalIngresos.ToString("0.00")
            );
        }

        private void btnBuscarNumero_Click(object sender, EventArgs e)
        {
            if (listaVentas.Count == 0)
            {
                MessageBox.Show("No hay ventas registradas.");
                return;
            }

            // Unir todos los detalles de todas las ventas
            var todosDetalles = listaVentas.SelectMany(v => v.Detalles);

            // Producto más vendido por unidades
            var masUnidades = todosDetalles
                .GroupBy(d => d.Producto.Nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    CantidadTotal = g.Sum(d => d.Cantidad)
                })
                .OrderByDescending(x => x.CantidadTotal)
                .First();

            // Producto que más ingresos generó
            var masIngresos = todosDetalles
                .GroupBy(d => d.Producto.Nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    TotalIngresos = g.Sum(d => d.SubTotal())
                })
                .OrderByDescending(x => x.TotalIngresos)
                .First();

            MessageBox.Show(
                "Más vendido por unidades:\n" +
                masUnidades.Nombre +
                " - Cantidad: " + masUnidades.CantidadTotal +

                "\n\nMás vendido por ingresos:\n" +
                masIngresos.Nombre +
                " - Total: Q " + masIngresos.TotalIngresos.ToString("0.00")
            );
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscarCliente.Text.ToLower();
            //Uso de LINQ y Where para filtrar las ventas 
            var ventasCliente = listaVentas
                .Where(v => v.Cliente.Nombre.ToLower() == nombre)
                .ToList();

            if (ventasCliente.Count == 0)
            {
                MessageBox.Show("No se encontraron ventas para ese cliente.");
                return;
            }

            string mensaje = "Ventas encontradas:\n\n";

            foreach (Venta v in ventasCliente)
            {
                mensaje += "Venta #" + v.Numero +
                           " - Total: Q " + v.Total().ToString("0.00") + "\n";
            }

            MessageBox.Show(mensaje);
        }

        private void btnFiltrarCliente_Click(object sender, EventArgs e)
        {
            string nombre = txtFiltroCliente.Text.ToLower();

            //Se limpia el ListBox antes de mostrard nuevos resultados 
            lstHistorialVentas.Items.Clear();

            var ventasFiltradas = listaVentas
                .Where(v => v.Cliente.Nombre.ToLower().Contains(nombre))
                .ToList();

            if (ventasFiltradas.Count == 0)
            {
                MessageBox.Show("No se encontraron ventas.");
                return;
            }

            //Mostrando numero de venta, nombre del cliente y total 
            foreach (Venta v in ventasFiltradas)
            {
                lstHistorialVentas.Items.Add(
                    "Venta #" + v.Numero +
                    " - Cliente: " + v.Cliente.Nombre +
                    " - Total: Q " + v.Total().ToString("0.00")
                );
            }
        }
    }
}
