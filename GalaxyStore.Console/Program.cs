Console.WriteLine("Hola Alumnos de Galaxy Training!");
Console.WriteLine("================================");

string producto = "Teclado";
int cantidad = 2;
decimal precio = 80.99m;
decimal total = cantidad * precio;

Console.WriteLine($"El precio del {producto} es un Total: S/{total:F2} ");

DateTime fechaActual = DateTime.Now;
Console.WriteLine($"La fecha de hoy es: {fechaActual:G}");
Console.WriteLine($"La fecha de hoy es: {fechaActual:dd/MM/yyyy}");


Console.WriteLine("================================");

int unidades = 2;
decimal unidadesDecimal = unidades;
int entero = (int)3.9m;
Console.WriteLine($"El entero es: {entero}");

entero = Convert.ToInt32(3.9m);
Console.WriteLine($"El valor nuevo de entero es: {entero}");

Console.Write("Ingrese un número entero: ");
string? entrada = Console.ReadLine();
bool esValido = int.TryParse(entrada, out entero);
if (esValido)
{
    Console.WriteLine($"El valor ingresado es: {entero}");
}
else
{
    Console.WriteLine("El valor ingresado no es un número válido.");
}
