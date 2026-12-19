using Tienda.Domain;

namespace Tienda.Tests;

public class ProductoTests
{
    [Fact]
    public void CrearProductoConDatosValidosInicializaSusPropiedadesTest()
    {
        // Arrange
        var nombre = "Producto 1";
        var precio = 12.50m;

        // Act
        var producto = new Producto(nombre, precio);

        // Assert
        Assert.Equal(nombre, producto.Nombre);
        Assert.Equal(precio, producto.Precio);
    }

    [Fact]
    public void CrearProductoNombreVacioLanzaArgumentExceptionTest()
    {
        // Arrange
        var nombreProducto = string.Empty;
        Action crearProducto = () => new Producto(nombreProducto, 12);

        // Act
        // Assert
        Assert.Throws<ArgumentException>(crearProducto);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CrearProductoSinNombreValidoLanzaArgumentExceptionTest(string nombre)
    {
        // Arrange
        Action crearProducto = () => new Producto(nombre, 12);

        // Act
        // Assert
        Assert.Throws<ArgumentException>(crearProducto);
    }

    [Fact]
    public void CrearProductoNombreNuloLanzaArgumentExceptionTest()
    {
        // Arrange
        string nombre = null!;
        Action crearProducto = () => new Producto(nombre, 12);

        // Act
        // Assert
        Assert.Throws<ArgumentException>(crearProducto);
    }

    [Fact]
    public void EstablecerCeroEnProductoLanzaArgumentExceptionTest()
    {
        // Arrange
        var precio = 0;
        var nombreProducto = "Producto 1";

        // Act
        var action = () => new Producto(nombreProducto, precio);

        // Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void EstablecerPrecioNoPositivoLanzaArgumentExceptionTest(decimal precio)
    {
        // Arrange
        var producto = new Producto("Producto 1", 12);

        // Act
        Action cambiarPrecio = () => producto.CambiarPrecio(precio);

        // Assert
        Assert.Throws<ArgumentException>(cambiarPrecio);
    }

    [Fact]
    public void CambiarPrecioConValorValidoActualizaElPrecioTest()
    {
        // Arrange
        var producto = new Producto("Producto 1", 12);
        var nuevoPrecio = 25.75m;

        // Act
        producto.CambiarPrecio(nuevoPrecio);

        // Assert
        Assert.Equal(nuevoPrecio, producto.Precio);
    }
}
