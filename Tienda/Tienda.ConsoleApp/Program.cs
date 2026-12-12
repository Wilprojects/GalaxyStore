using Tienda.Domain;

Console.WriteLine("Programación Orientada a Objetos");
Console.WriteLine(new string('=', 100));

var pedido = new Pedido();
pedido.Agregar(new Producto("Teclado", 120m));
pedido.Agregar(new Producto("Mouse", 80m), 2);

Console.WriteLine($"Total sin descuento: {pedido.Total(new SinDescuento())}");
Console.WriteLine($"Total con descuento del 10%: {pedido.Total(new DescuentoDiezPorCiento())}");
