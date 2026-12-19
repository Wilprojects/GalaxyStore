using Tienda.Domain;

namespace Tienda.Tests;

public class PedidoTests
{
    [Fact]
    public void NuevoPedidoIniciaSinLineas()
    {
        // Arrange & Act
        var pedido = new Pedido();

        // Assert
        Assert.Empty(pedido.Lineas);
    }

    [Fact]
    public void AgregarProductoSinCantidadAgregaUnaUnidadPorDefecto()
    {
        // Arrange
        var pedido = new Pedido();
        var producto = new Producto("Laptop", 3500m);

        // Act
        pedido.Agregar(producto);

        // Assert
        var linea = Assert.Single(pedido.Lineas);
        Assert.Equal("Laptop", linea.Nombre);
        Assert.Equal(3500m, linea.Precio);
        Assert.Equal(1, linea.Cantidad);
    }

    [Fact]
    public void AgregarProductoConCantidadValidaRegistraLaLineaConEsaCantidad()
    {
        // Arrange
        var pedido = new Pedido();
        var producto = new Producto("Audífonos", 120m);
        var cantidad = 3;

        // Act
        pedido.Agregar(producto, cantidad);

        // Assert
        var linea = Assert.Single(pedido.Lineas);
        Assert.Equal("Audífonos", linea.Nombre);
        Assert.Equal(120m, linea.Precio);
        Assert.Equal(cantidad, linea.Cantidad);
    }

    [Fact]
    public void AgregarVariosProductosAcumulaTodasLasLineasEnElPedido()
    {
        // Arrange
        var pedido = new Pedido();
        var teclado = new Producto("Teclado", 100m);
        var mouse = new Producto("Mouse", 50m);

        // Act
        pedido.Agregar(teclado, 2);
        pedido.Agregar(mouse);

        // Assert
        Assert.Equal(2, pedido.Lineas.Count);
        Assert.Equal(new LineaPedido("Teclado", 100m, 2), pedido.Lineas[0]);
        Assert.Equal(new LineaPedido("Mouse", 50m, 1), pedido.Lineas[1]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void AgregarProductoConCantidadNoPositivaLanzaArgumentException(int cantidadInvalida)
    {
        // Arrange
        var pedido = new Pedido();
        var producto = new Producto("Cable HDMI", 25m);

        // Act
        Action agregarConCantidadInvalida = () => pedido.Agregar(producto, cantidadInvalida);

        // Assert
        var excepcion = Assert.Throws<ArgumentException>(agregarConCantidadInvalida);
        Assert.Equal("La cantidad es inválida", excepcion.Message);
    }

    [Fact]
    public void CalcularTotalDePedidoVacioLanzaInvalidOperationException()
    {
        // Arrange
        var pedido = new Pedido();
        var descuento = new SinDescuento();

        // Act
        Action calcularTotal = () => pedido.Total(descuento);

        // Assert
        var excepcion = Assert.Throws<InvalidOperationException>(calcularTotal);
        Assert.Equal("El pedido no tiene líneas", excepcion.Message);
    }

    [Fact]
    public void CalcularTotalSinDescuentoDevuelveLaSumaDeTodosLosSubtotales()
    {
        // Arrange
        var pedido = new Pedido();
        pedido.Agregar(new Producto("Teclado", 100m), 2); // Subtotal: 200
        pedido.Agregar(new Producto("Mouse", 50m), 3);    // Subtotal: 150
        var descuento = new SinDescuento();
        var totalEsperado = 350m;

        // Act
        var totalCalculado = pedido.Total(descuento);

        // Assert
        Assert.Equal(totalEsperado, totalCalculado);
    }

    [Fact]
    public void CalcularTotalConDescuentoDiezPorCientoRestaElDescuentoAlSubtotal()
    {
        // Arrange
        var pedido = new Pedido();
        pedido.Agregar(new Producto("Monitor", 500m), 2); // Subtotal: 1000
        var descuento = new DescuentoDiezPorCiento();    // Descuento: 100
        var totalEsperado = 900m;

        // Act
        var totalCalculado = pedido.Total(descuento);

        // Assert
        Assert.Equal(totalEsperado, totalCalculado);
    }

    [Fact]
    public void CalcularTotalConDescuentoIgualAlSubtotalDevuelveCero()
    {
        // Arrange
        var pedido = new Pedido();
        pedido.Agregar(new Producto("Silla", 400m), 1);
        IDescuento descuentoTotal = new DescuentoFijoStub(400m);

        // Act
        var totalCalculado = pedido.Total(descuentoTotal);

        // Assert
        Assert.Equal(0m, totalCalculado);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(501)]
    public void CalcularTotalConDescuentoFueraDeRangoLanzaInvalidOperationException(decimal montoDescuentoInvalido)
    {
        // Arrange
        var pedido = new Pedido();
        pedido.Agregar(new Producto("Escritorio", 500m), 1);
        IDescuento descuentoInvalido = new DescuentoFijoStub(montoDescuentoInvalido);

        // Act
        Action calcularTotal = () => pedido.Total(descuentoInvalido);

        // Assert
        var excepcion = Assert.Throws<InvalidOperationException>(calcularTotal);
        Assert.Equal("El descuento es inválido", excepcion.Message);
    }

    private sealed class DescuentoFijoStub(decimal montoFijo) : IDescuento
    {
        public decimal Calcular(decimal total) => montoFijo;
    }
}
