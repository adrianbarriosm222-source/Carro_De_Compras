namespace Carro_De_Compras.logica
{
    public class Producto
    {
        private string nombre;
        private double precio;

        public Producto(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }

        public string GetNombre() => nombre;
        public double GetPrecio() => precio;
    }
}