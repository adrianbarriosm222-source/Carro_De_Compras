using System;
using System.Diagnostics.Contracts;

namespace Carrito.logico
{
    public class Detalle
    {
        public Producto objproducto { get; set; }
        public int intCantidad { get; set; }

        // Constructor
        public Detalle(Producto objproducto, int intCantidad)
        {
            this.objproducto = objproducto;
            this.intCantidad = intCantidad;
        }

        public double calcularSubtotal()
        {
            if (objproducto == null)
            {
                return 0.0;
            }
            return objproducto.dbiPrecio * intCantidad; 
        }

        public void mostrarDetalle() 
        {
            double dbiSubtotal = calcularSubtotal();
            Console.WriteLine($"{objproducto.strNombre} - Cantidad: {intCantidad} - Subtotal: {dbiSubtotal}"); 
        }
    }
}