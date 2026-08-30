using System.Diagnostics.Contracts;

namespace Carrito.logico
{
    public class Detalle
    {
        public Producto objproducto { get; set; }
        public int intCantidad { get; set; }
        {
        //contructor
        public Detalle(Producto objproducto, int intCantidad)
            {
                this.objproducto = objproducto;
                this.intCantidad = intCantidad;
            }
        public double calcularSubtotal()
            {
                if(objproducto==null)
                {
                    return 0.0;
                }
                return objproducto.dbiPrecio * intCantidad; }
            public void mostrar Detalle () {
                double dbiSubtotal = calcular Subtotal ();
                Console.writeline ($ "{objproducto.strNombre} {dbiSubtotal}"); }} 