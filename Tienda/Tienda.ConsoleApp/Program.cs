using Microsoft.EntityFrameworkCore;

using Tienda.Domain;
using Tienda.Models;


Console.WriteLine("Sesion 08 - Acceso a bases de datos");

await using var db = new TiendaDb();

// Preguntamos si la tabla clientes ya tiene registros
if (!await db.Clientes.AnyAsync())
{
    var ana = new Cliente { Nombre = "Ana"};
    ana.Pedidos.Add(new Tienda.Models.Pedido { TotalSoles = 9999 });
    ana.Pedidos.Add(new Tienda.Models.Pedido { TotalSoles = 10000 });

    var luis = new Cliente { Nombre = "Luis"};
    luis.Pedidos.Add(new Tienda.Models.Pedido { TotalSoles = 12500 });

    db.Clientes.AddRange(ana, luis);
    await db.SaveChangesAsync();
}

foreach (var cliente in db.Clientes)
{
    Console.WriteLine($"Nombre: {cliente.Nombre}");
}

Console.ReadLine();