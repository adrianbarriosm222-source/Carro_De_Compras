namespace Carro_De_Compras.logica
{
    public class Cliente
    {
        private string nombre;
        private string direccion;
        private string telefono;

        public Cliente(string nombre, string direccion, string telefono)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
        }

        public string GetNombre() => nombre;
        public string GetDireccion() => direccion;
        public string GetTelefono() => telefono;
    }
}