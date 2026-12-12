using Tienda.Domain;

Console.WriteLine("Programación Orientada a Objetos");
Console.WriteLine(new string('=', 100));

var pedido = new Pedido();
pedido.Agregar(new Producto("Teclado", 120m), 2);
pedido.Agregar(new Producto("Mouse", 80m), 4);

Console.WriteLine($"Total sin descuento: {pedido.Total(new SinDescuento())}");
Console.WriteLine($"Total con descuento del 10%: {pedido.Total(new DescuentoDiezPorCiento())}");


//Programación funcional
Func<LineaPedido, decimal> calcular = linea => linea.Subtotal;
Func<LineaPedido, bool> filtro = linea => linea.Cantidad >= 2;
Action<string> mostrar = mensaje => Console.WriteLine(mensaje);

//Calcular el subtotal de la primera línea del pedido si cumple con el filtro
// var linea = pedido.Lineas.First();
// if(filtro(linea))
// {
//     mostrar($"Subtotal de la línea: {calcular(linea)}");
// }


//Calcular el subtotal de todas las líneas del pedido que cumplan con el filtro
pedido.Lineas.ForEach(linea =>
{
    if(filtro(linea))
    {
        mostrar($"Subtotal de la línea: {calcular(linea)}");
    }
});
