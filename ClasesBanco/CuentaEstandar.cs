using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesBanco
{
    public class CuentaEstandar : CuentaMaster
    {
        public int Tcuenta = 1; // Tipo de cuenta: 1 para estándar

        public CuentaEstandar(int nr_cuenta, string nombre, double saldo_cuenta) : base(nr_cuenta, nombre, saldo_cuenta)
        {
           this.Tcuenta = 1; 
        }

        public void Retirar(double cantidad)
        {
            if (cantidad <= 50000)
            {
                Saldo_Cuenta -= cantidad;
                Console.WriteLine($"Se han retirado {cantidad} de la cuenta. Nuevo saldo: {Saldo_Cuenta}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para realizar el retiro.");
            }
        }
    }

}
