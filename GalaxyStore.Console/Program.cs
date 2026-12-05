Console.WriteLine("Hola Alumnos de Galaxy Training!");
Console.WriteLine("================================");

int stock = 10;
const decimal precio = 25m;
decimal total = 0m;
string? opcion;

do{
    Console.WriteLine("1. Venta | 2. Resumen | 0. Salir");
    opcion = Console.ReadLine();

    switch(opcion)
    {
        case "1":
            Console.Write("Catidad: ");
            if(!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0 || cantidad > stock)
            {
                Console.WriteLine("Cantidad inválida o sin Stock");
                break;
            }

            stock -= cantidad;
            total += cantidad * precio;
            Console.WriteLine($"Venta realizada: {cantidad} unidades");
            break;
        case "2":
            Console.WriteLine($"Stock: {stock}");
            Console.WriteLine($"Total: s/. {total:F2}");
            break;
        case "0":
        case null:
            Console.WriteLine("Programa Finalizado!");
            break;
        default:
            Console.WriteLine("Opción no válida");
            break;
    }

}
while(opcion is not null && opcion != "0");