using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tienda.Domain;
using Xunit;

namespace Tienda.Tests
{
    public class EnvioTests
    {
        [Fact]
        public void EnElLimiteElEnvioEsGratis()
        {
            // Arrange
            var monto = 10000;
            var expected = 0;


            // Act
            var actual = Envio.Calcular(monto);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0, 1200)]
        [InlineData(999, 1200)]
        [InlineData(9999, 1200)]
        [InlineData(10000, 0)]
        [InlineData(10001, 0)]
        [InlineData(int.MaxValue, 0)]
        public void CalcularTarifa(int monto, int expected)
        {
            var costo = Envio.Calcular(monto);
            Assert.Equal(expected, costo);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void CalcularTarifaMenorACeroLanzaArgumentOutOfRangeException(int monto)
        {
            // Arrange
            // Act
            Action calcular = () => Envio.Calcular(monto);

            // Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(calcular);
            Assert.Equal("monto", exception.ParamName);
        }
    }
}