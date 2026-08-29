using System;

namespace Carro_De_Compras.logica
{
    public class Pago
    {
        private string metodo;
        private double monto;

        public Pago(string metodo, double monto)
        {
            this.metodo = metodo;
            this.monto = monto;
        }

        public string GetMetodo() => metodo;
        public double GetMonto() => monto;

        public void ProcesarPago()
        {
            if (metodo.Equals("Efectivo", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Pago recibido en efectivo por: Q" + monto);
            }
            else if (metodo.Equals("Tarjeta", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Pago procesado con tarjeta por: Q" + monto);
            }
            else if (metodo.Equals("Transferencia", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Pago realizado por transferencia bancaria por: Q" + monto);
            }
            else
            {
                Console.WriteLine("Metodo de pago no valido.");
            }
        }
    }
}