double saldoDisponible = 0;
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


switch (opcion)
{
    case 1:
    Console.WriteLine($"Tu saldo disponible es: {saldoDisponible:F2}");
    Console.WriteLine();
    break;

    case 2:
    Console.WriteLine($"Actualmente tienes: {saldoDisponible:F2}");
    Console.WriteLine("Ingrese el monto que desea depositar ");
    double montoDeposito = double.Parse(Console.ReadLine());
    Console.WriteLine();
    
    if (montoDeposito > 0)
        {
       saldoDisponible = saldoDisponible + montoDeposito;
       Console.WriteLine($"Ahora tu saldo actual es: {saldoDisponible:F2}");
       Console.WriteLine();
        }
    else 
        {
        Console.WriteLine("Monto Invalido");
        Console.WriteLine("Intentelo Nuevamente");
        Console.WriteLine();
        }
    break;

    case 3:
    Console.WriteLine("Cuanto deseas Retirar?");
    double montoRetiro = double.Parse(Console.ReadLine());
    Console.WriteLine();

    if (montoRetiro > saldoDisponible)
        {
        Console.WriteLine("Saldo Insuficiente");
        Console.WriteLine("Intentelo Nuevamente");
        Console.WriteLine();
       
        }
    else if (montoRetiro <= 0)
        {
        Console.WriteLine("Monto Incorrecto");
        Console.WriteLine("Intentelo Nuevamente");
        Console.WriteLine();
        }
    else 
        {
        saldoDisponible = saldoDisponible - montoRetiro;
        Console.WriteLine($"Ahora tu saldo actual es: {saldoDisponible:F2}");
        Console.WriteLine();
        }
    break;

    case 4:
    Console.WriteLine("Gracias por Trabajar con Nosotros");
    Console.WriteLine();
    break;

    default:
    Console.WriteLine("ERROR:Opcion invalida");
    Console.WriteLine("Vuelvelo a intentar");
    Console.WriteLine();
    break;
}
}
