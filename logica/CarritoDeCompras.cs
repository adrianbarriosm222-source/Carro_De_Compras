namespace Carrito.logcar
{
    public class Carrito
    {
        // Lista de detalles del carrito (asumiendo que lstDetalle es de tipo List<Detalle>)
        public List<Detalle> lstDetalle { get; set; }

        // Constructor
        public Carrito()
        {
            lstDetalle = new List<Detalle>();
        }

        // Método para agregar un producto
        public bool agregarProducto(int intCantidad, Producto objProducto)
        {
            // Validaciones
            if (!objProducto.verificarStock(intCantidad))
            {
                Console.WriteLine("No hay stock");
                return false;
            }

            // De lo contrario
            lstDetalle.Add(new Detalle(intCantidad, objProducto));
            return true;
        }

        // Método para mostrar el carrito
        public void mostrarCarrito()
        {
            if (lstDetalle.Count == 0)
            {
                // Error / Vacío
                return;
            }

            foreach (var item in lstDetalle)
            {
                item.mostrarDetalle();
            }
        }
    }
}