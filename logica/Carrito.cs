using System;
using System.Collections.Generic;

namespace Carro_De_Compras.logica
{
    public class Carrito
    {
        private List<Producto> listaProductos;

        public Carrito()
        {
            listaProductos = new List<Producto>();
        }

        public void AgregarProducto(Producto producto)
        {
            listaProductos.Add(producto);
        }

        public double CalcularTotal()
        {
            double total = 0;
            foreach (Producto p in listaProductos)
            {
                total += p.GetPrecio();
            }
            return total;
        }

        public void MostrarProductos()
        {
            Console.WriteLine("--- Productos en el Carrito ---");
            foreach (Producto p in listaProductos)
            {
                Console.WriteLine("- " + p.GetNombre() + ": Q" + p.GetPrecio());
            }
        }
    }
}