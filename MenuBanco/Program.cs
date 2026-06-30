using System;
using ClasesBanco;

List<CuentaMaster> ListaClientes = new List<CuentaMaster>();
int opcion = 0;
while (opcion != 5)
{
    Console.Clear();
    Console.WriteLine("=== MENÚ PRINCIPAL ===");
    Console.WriteLine("1. Crear Cuenta");
    Console.WriteLine("2. Realizar una operacion");
    Console.WriteLine("3. Mostrar informacion");
    Console.WriteLine("4. Mostrar Todos Los Vehiculos y Estadisticas");
    Console.Write("5.salir..... ");
    int entrada = int.Parse(Console.ReadLine());
    switch (entrada)
    {
        case 1:
            {
                if (entrada == 1)
                {
                    Console.WriteLine("ingrese nro cuenta:");
                    int Nro_C = int.Parse(Console.ReadLine());
                    foreach (var cuenta in ListaClientes)
                    {
                        if (cuenta.Nr_cuenta == Nro_C)
                        {
                            Console.WriteLine("El numero de cuenta ya existe. Intente con otro.");
                            return;
                        }
                    }
                    Console.WriteLine("ingrese nombre:");
                    string Nombre = Console.ReadLine();
                    Console.WriteLine("ingrese saldo:");
                    double Saldo = double.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese tipo de cuenta (1: Estandar, 2: Plus):");
                    int tipoCuenta = int.Parse(Console.ReadLine());
                    ListaClientes.Add(tipoCuenta == 1 ? new CuentaEstandar(Nro_C, Nombre, Saldo) : new CuentaPlus(Nro_C, Nombre, Saldo));

                }
            }
            break;
        case 2:
            {
                Console.WriteLine("ingrese nro cuenta:");
                int Nro_C = int.Parse(Console.ReadLine());
                CuentaMaster CuentaSelecionada = null;
                foreach (var cuenta in ListaClientes)
                {
                    if (cuenta.Nr_cuenta == Nro_C)
                    {
                        Console.WriteLine($"Cuenta encontrada: {cuenta.Nombre}, Saldo: {cuenta.Saldo_Cuenta}");
                    }
                    else 
                    {
                        Console.WriteLine("Cuenta no encontrada.");
                    }
                }
                Console.WriteLine("ingres el tipo de operacion que desea realizar (1: Retirar, 2: Depositar):");
                int Toperacion = int.Parse(Console.ReadLine());
                if (Toperacion == 1)
                { 
                    Console.WriteLine("Ingrese la cantidad a retirar:");
                    double cantidad = double.Parse(Console.ReadLine());
                    CuentaSelecionada.retirar(cantidad);
                   
                }

            }
            break;
    }
}

