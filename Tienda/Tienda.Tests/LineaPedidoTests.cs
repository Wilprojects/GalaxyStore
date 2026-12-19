using Tienda.Domain;

namespace Tienda.Tests;

public class LineaPedidoTests
{
    [Fact]
    public void CrearLineaPedidoConDatosValidosInicializaSusPropiedades()
    {
        // Arrange
        var nombreProducto = "Teclado Mecánico";
        var precioUnitario = 150.50m;
        var cantidad = 2;

        // Act
        var linea = new LineaPedido(nombreProducto, precioUnitario, cantidad);

        // Assert
        Assert.Equal(nombreProducto, linea.Nombre);
        Assert.Equal(precioUnitario, linea.Precio);
        Assert.Equal(cantidad, linea.Cantidad);
    }

    [Theory]
    [InlineData(100, 1, 100)]
    [InlineData(25.50, 3, 76.50)]
    [InlineData(19.99, 0, 0)]
    public void CalcularSubtotalMultiplicaPrecioPorCantidad(
        decimal precioUnitario,
        int cantidad,
        decimal subtotalEsperado)
    {
        // Arrange
        var linea = new LineaPedido("Mouse Gamer", precioUnitario, cantidad);

        // Act
        var subtotalActual = linea.Subtotal;

        // Assert
        Assert.Equal(subtotalEsperado, subtotalActual);
    }

    [Fact]
    public void DosLineasConLosMismosDatosSonIguales()
    {
        // Arrange
        var primeraLinea = new LineaPedido("Monitor", 800m, 1);
        var segundaLinea = new LineaPedido("Monitor", 800m, 1);

        // Act
        var sonIguales = primeraLinea == segundaLinea;

        // Assert
        Assert.True(sonIguales);
    }

    [Fact]
    public void DosLineasConDatosDistintosNoSonIguales()
    {
        // Arrange
        var primeraLinea = new LineaPedido("Monitor", 800m, 1);
        var segundaLinea = new LineaPedido("Monitor", 800m, 2);

        // Act
        var sonIguales = primeraLinea == segundaLinea;

        // Assert
        Assert.False(sonIguales);
    }
}
