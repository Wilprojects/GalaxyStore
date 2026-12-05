Console.WriteLine("Hola Alumnos de Galaxy Training!");
Console.WriteLine("================================");

int stock = 10;
const decimal precio = 25m;
decimal total = 0m;
string? opcion;

List<int> ventas = new();

do{
    Console.WriteLine("1. Venta | 2. Resumen | 3. Historial | 4. Exportar | 5. Leer Reportes | 0. Salir");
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
            ventas.Add(cantidad);
            Console.WriteLine($"Venta realizada: {cantidad} unidades");
            break;
        case "2":
            Console.WriteLine($"Stock: {stock}");
            Console.WriteLine($"Total: S/. {total:F2}");
            break;
        case "3":
            foreach(var venta in ventas)
            {
                Console.WriteLine($"Venta: {venta} unidades");
            }
            Console.WriteLine($"Operaciones realizadas: {ventas.Count}");
            List<int> grandes = new();
            foreach(int venta in ventas)
            {
                if(venta >= 3)
                {
                    grandes.Add(venta);
                }
            }
            grandes.Sort();
            grandes.Reverse();
            Console.WriteLine(string.Join(", ", grandes));
            break;
        case "4":
            try
            {
                using (StreamWriter writer = new("ventas.txt", true))
                {
                    foreach(int venta in ventas)
                    {
                        writer.WriteLine($"Cantidad: {venta}" );
                    }
                    writer.WriteLine($"Total: S/. {total:F2}");
                }

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Reporte Guardado");
                Console.ForegroundColor = ConsoleColor.Gray;
            }
            catch (IOException)
            {
                Console.WriteLine($"Error E/S");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Acceso denegado");
            }
            break;
        case "5":
            try
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("==INICIO DEL ARCHIVO DE REPORTE==");
                Console.WriteLine(File.ReadAllText("ventas.txt"));
                Console.WriteLine("==FIN DEL ARCHIVO DE REPORTE==");
                Console.ResetColor();
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Archivo no encontrado");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Acceso denegado");
            }
            catch (IOException)
            {
                Console.WriteLine($"Error de Lectura");
            }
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