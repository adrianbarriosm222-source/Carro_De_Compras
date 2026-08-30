namespace Carrito.logica
{
    public class Producto
    {
        public int intStock { get; set; }
        public double dbiPrecio { get; set; }
        public string strNombre { get; set; }
        public string strCodigo { get; set; }

        // Constructor
        public Producto(string strNombre, double dbiPrecio, string strCodigo, int intStock)
        {
            this.strNombre = strNombre;
            this.dbiPrecio = dbiPrecio;
            this.strCodigo = strCodigo;
            this.intStock = intStock;
        }

        // Método corregido con su nombre correcto y llave en línea aparte
        public bool verificarStock(int intCantidad)
        {
            return intCantidad > 0 && this.intStock >= intCantidad;
        }

        public void descontarStock(int intCantidad)
        {
            if (verificarStock(intCantidad))
            {
                this.intStock -= intCantidad;
            }
        }
    }
}