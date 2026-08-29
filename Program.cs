using System;
using Carro_De_Compras.logica;

namespace Carro_De_Compras
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Crear productos
            Producto p1 = new Producto("Manzana", 5.0);
            Producto p2 = new Producto("Leche", 12.50);

            // 2. Crear carrito y agregar productos
            Carrito miCarrito = new Carrito();
            miCarrito.AgregarProducto(p1);
            miCarrito.AgregarProducto(p2);

            // 3. Mostrar lista de productos y total
            miCarrito.MostrarProductos();
            Console.WriteLine("El total a pagar es: Q" + miCarrito.CalcularTotal());

            // 4. Crear cliente y procesar pago
            Cliente cliente = new Cliente("Carlos Lopez", "Ciudad", "12345678");
            Pago pago = new Pago("Efectivo", miCarrito.CalcularTotal());
            pago.ProcesarPago();

            // 5. Crear orden y mostrar resumen final
            Orden orden = new Orden("2026-08-28", cliente, pago);
            orden.MostrarResumen();
        }
    }
}