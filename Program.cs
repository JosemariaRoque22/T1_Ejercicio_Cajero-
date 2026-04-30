double saldoDisponible = 100;
int opcion = 0; 
while (opcion != 4)
{
Console.WriteLine("Que deseas hacer hoy?");
Console.WriteLine("1)Ver Saldo Disponible");
Console.WriteLine("2)Depositar dinero");
Console.WriteLine("3)Retitar Dinero");
Console.WriteLine("4)Salir");
opcion = int.Parse(Console.ReadLine());
Console.WriteLine();

if (opcion == 1)
    Console.WriteLine($"Tu saldo disponible es: {saldoDisponible:F2}");
else if (opcion == 2)
    {
    Console.WriteLine("Ingrese el monto que desea depositar: ");
    double montoDeposito = double.Parse(Console.ReadLine());
    saldoDisponible = saldoDisponible + montoDeposito;
    Console.WriteLine($"Tu saldo disponible es: {saldoDisponible:F2}");
    }
else if (opcion == 3)
    {
     Console.WriteLine("¿Cuanto deseas Retirar?");
    double montoRetiro = double.Parse(Console.ReadLine());
    saldoDisponible = saldoDisponible - montoRetiro;
    Console.WriteLine($"Tu saldo disponible es: {saldoDisponible:F2}");
    }
else if (opcion == 4)
    {
        Console.WriteLine("Muchas gracias por trabajar con Nosotros");
    }
    
else 
        Console.WriteLine("Opcion inexistente: Vuelva a intentar: ");
}