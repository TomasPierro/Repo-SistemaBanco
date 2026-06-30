using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesBanco
{
    public class CuentaEstandar : CuentaMaster
    {
        public int Tcuenta = 1; 

        public CuentaEstandar(int nr_cuenta, string nombre, double saldo_cuenta) : base(nr_cuenta, nombre, saldo_cuenta)
        {
           this.Tcuenta = 1; 
        }

        public override void Retirar(double cantidad)
        {
            double comision = cantidad * 0.05;
                
            if (cantidad <= Saldo_Cuenta)
            {
                Saldo_Cuenta -= cantidad;
                Saldo_Cuenta -= comision;
                Console.WriteLine($"Se han retirado {cantidad} de la cuenta. Nuevo saldo: {Saldo_Cuenta}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para realizar el retiro.");
            }
        }
    }

}
