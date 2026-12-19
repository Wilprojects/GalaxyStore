using Tienda.Domain;

namespace Tienda.Tests;

public class DescuentoTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(1500.75)]
    public void SinDescuentoSiempreDevuelveCero(decimal totalCompra)
    {
        // Arrange
        IDescuento descuento = new SinDescuento();
        var descuentoEsperado = 0m;

        // Act
        var descuentoCalculado = descuento.Calcular(totalCompra);

        // Assert
        Assert.Equal(descuentoEsperado, descuentoCalculado);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 10)]
    [InlineData(1000, 100)]
    public void DescuentoDiezPorCientoCalculaElDiezPorCientoDelTotal(
        decimal totalCompra,
        decimal descuentoEsperado)
    {
        // Arrange
        IDescuento descuento = new DescuentoDiezPorCiento();

        // Act
        var descuentoCalculado = descuento.Calcular(totalCompra);

        // Assert
        Assert.Equal(descuentoEsperado, descuentoCalculado);
    }

    [Fact]
    public void DescuentoDiezPorCientoCalculaConPrecisionDecimal()
    {
        // Arrange
        IDescuento descuento = new DescuentoDiezPorCiento();
        var totalCompra = 250.50m;
        var descuentoEsperado = 25.05m;

        // Act
        var descuentoCalculado = descuento.Calcular(totalCompra);

        // Assert
        Assert.Equal(descuentoEsperado, descuentoCalculado);
    }
}
