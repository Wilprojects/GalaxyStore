using Tienda.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("api/pedidos", () =>
{
    var pedido = new Pedido();
    pedido.Agregar(new Producto("Teclado", 120m), 1);
    pedido.Agregar(new Producto("Mouse", 80m), 4);
    pedido.Agregar(new Producto("Monitor", 180m), 2);

    //Console.WriteLine($"Total sin descuento: {pedido.Total(new SinDescuento())}");
    //Console.WriteLine($"Total con descuento del 10%: {pedido.Total(new DescuentoDiezPorCiento())}");

    var listaNueva = new List<LineaPedido>();

    Func<LineaPedido, decimal> calcular = linea => linea.Subtotal;
    Func<LineaPedido, bool> filtro = linea => linea.Cantidad >= 2;
    Action<string, LineaPedido> mostrar = (mensaje, p) =>
    {
        Console.WriteLine(mensaje);
        listaNueva.Add(p);

    };

    pedido.Lineas.ForEach(linea =>
    {
        if (filtro(linea))
        {
            mostrar($"Subtotal de la línea: {calcular(linea)}", linea);
        }
    });

    //return pedido.Lineas;
    return listaNueva;
});

app.MapGet("api/pedidosmaster", async() =>
{
    var pedido = new Pedido();
    pedido.Agregar(new Producto("Teclado", 120m), 1);
    pedido.Agregar(new Producto("Mouse", 80m), 4);
    pedido.Agregar(new Producto("Monitor", 180m), 2);

    var filas = pedido.Lineas
        .OrderBy(linea => linea.Nombre)
        .Select(linea => linea.Nombre)
        .ToList();

    await GuardarAsync("archivo.log", filas);

    
    return pedido.Lineas;
});

static async Task GuardarAsync(string ruta, IEnumerable<string> filas, CancellationToken cancellationToken = default)
{
    await File.WriteAllLinesAsync(ruta, filas, cancellationToken);
}

app.Run();


