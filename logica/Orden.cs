using System;

namespace Carro_De_Compras.logica
{
    public class Orden
    {
        private string fecha;
        private Cliente cliente;
        private Pago pago;

        public Orden(string fecha, Cliente cliente, Pago pago)
        {
            this.fecha = fecha;
            this.cliente = cliente;
            this.pago = pago;
        }

        public string GetFecha() => fecha;
        public Cliente GetCliente() => cliente;
        public Pago GetPago() => pago;

        public void MostrarResumen()
        {
            Console.WriteLine("\n========== RESUMEN DE LA ORDEN ==========");
            Console.WriteLine("Fecha: " + fecha);
            Console.WriteLine("Cliente: " + cliente.GetNombre());
            Console.WriteLine("Direccion: " + cliente.GetDireccion());
            Console.WriteLine("Metodo de Pago: " + pago.GetMetodo());
            Console.WriteLine("Monto Pagado: Q" + pago.GetMonto());
            Console.WriteLine("=========================================");
        }
    }
}