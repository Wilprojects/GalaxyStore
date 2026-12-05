EscribirMensaje("Hola Alumnos de Galaxy Training!");
EscribirMensaje("=================================");

int stock = 10;
const decimal precio = 25m;
decimal total = 0m;
string? opcion;

List<int> ventas = new();

do{
    EscribirMensaje("1. Venta | 2. Resumen | 3. Historial | 4. Exportar | 5. Leer Reporte | 0. Salir");
    opcion = Console.ReadLine();

    switch(opcion)
    {
        case "1":
            EscribirMensaje("Cantidad: ", nuevaLinea: false);
            if(!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0 || cantidad > stock)
            {
                EscribirMensaje("Cantidad inválida o sin stock");
                break;
            }

            stock -= cantidad;
            total += cantidad * precio;
            ventas.Add(cantidad);
            EscribirMensaje("Venta registrada");
            break;
        case "2":
            EscribirMensaje($"Stock: {stock}");
            EscribirMensaje($"Total: S/ {total:F2}");
            break;
        case "3":
            foreach(var venta in ventas)
            {
                EscribirMensaje($"Venta: {venta} unidades");
            }
            EscribirMensaje($"Operaciones: {ventas.Count}");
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
            EscribirMensaje(string.Join(", ", grandes));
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

                EscribirMensaje("Reporte guardado");
            }
            catch (IOException)
            {
                EscribirMensaje($"Error E/S");
            }
            catch (UnauthorizedAccessException)
            {
                EscribirMensaje("Acceso denegado");
            }
            break;
        case "5":
            try
            {
                EscribirMensaje("==INICIO DEL ARCHIVO DE REPORTE==");
                EscribirMensaje(File.ReadAllText("ventas.txt"));
                EscribirMensaje("==FIN DEL ARCHIVO DE REPORTE==");
            }
            catch (FileNotFoundException)
            {
                EscribirMensaje("Primero exporta el reporte");
            }
            catch (UnauthorizedAccessException)
            {
                EscribirMensaje("Acceso denegado");
            }
            catch (IOException)
            {
                EscribirMensaje("Error de lectura");
            }
            break;
        case "0":
        case null:
            EscribirMensaje("Programa finalizado.");
            break;
        default:
            EscribirMensaje("Opcion inválida");
            break;
    }

}
while(opcion is not null && opcion != "0");


static void EscribirMensaje(string mensaje, bool nuevaLinea = true)
{
    ConsoleColor colorAnterior = Console.ForegroundColor;

    try
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        if (nuevaLinea)
            Console.WriteLine(mensaje);
        else
            Console.Write(mensaje);
    }
    finally
    {
        Console.ForegroundColor = colorAnterior;
    }
}