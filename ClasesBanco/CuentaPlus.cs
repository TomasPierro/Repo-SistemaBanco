using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesBanco
{
    public class CuentaPlus : CuentaMaster
    {
        public int Tcuenta = 2;

        public CuentaPlus(int nr_cuenta, string nombre, double saldo_cuenta) : base(nr_cuenta, nombre, saldo_cuenta)
        {
            this.Tcuenta = 2;
        }
        public void Retirar(double cantidad)
        {
            if (cantidad <= Saldo_Cuenta)
            {
                cantidad -= Saldo_Cuenta;
                Console.WriteLine($"Se retiro la cantidad de {cantidad},el nuevo saldo es de {Saldo_Cuenta}");
            }
            else
            {
                Console.WriteLine("El importe que quiere retirar exede su saldo.");
            }
        }
    }
}
