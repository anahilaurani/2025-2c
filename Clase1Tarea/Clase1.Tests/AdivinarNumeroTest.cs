using Clase1.Logica;

namespace Clase1.Tests
{
    public class AdivinarNumeroTest
    {
        [Fact]
        public void ElegirNumero_NoSeaIgualACero()
        {   // Arrange
            var juego = new AdivinarNumero();
            // Act
            juego.ElegirNumero();
            int numero = juego.ObtenerNumero();
            // Assert
            Assert.NotEqual(0, numero);
        }

        [Theory]
        [InlineData("a")]
        [InlineData("!")]
        public void ElegirNumero_NoSeaUnCaracterValido(string caracter)
        {
            //Arrage 
            var juego = new AdivinarNumero();

            //Act
            bool esValido = juego.esCaracterValido(caracter, out int numeroDos);

            //Assert
            Assert.False(esValido);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void ElegirNumero_QueSeaUnCaracterValido(int caracter)
        {
            //Arrage 
            var juego = new AdivinarNumero();

            //Act
            bool esValido = juego.esNumeroNoValido(caracter);

            //Assert
            Assert.False(esValido);

        }

    }
}
