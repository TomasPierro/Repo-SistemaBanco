namespace ClasesBanco
{
    public abstract class CuentaMaster
    {
        public int Nr_cuenta { get; set; }
        public string Nombre { get; set; }
        public double Saldo_Cuenta { get; set; }

        public abstract void Retirar(double cantidad);

        public CuentaMaster(int nr_cuenta, string nombre, double saldo_cuenta)
        {
            this.Nr_cuenta = nr_cuenta;
            this.Nombre = nombre;
            this.Saldo_Cuenta = saldo_cuenta;
        }
       
    }
}
 