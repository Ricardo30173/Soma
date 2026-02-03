namespace SomaTest
{
    public class SomaTests
    {
        [Fact(DisplayName = "Dados numeros validos, quando ha somam, retorna resultado")]
        //GWT: Given When Then
        // Dado um cenario especifico, Quando uma ação é realizada Então um resultado esperado deve ocorrer
        public static void DadosNumerosValidos_QuandoSoma_RetornaResultado()
        {
            //Arrange
            int primeiroNumero = 10;
            int segundoNumero = 10;
            int resultadoEsperado = 20;

            //Act
            int resultadoAtual= Soma.Soma.Calculo(primeiroNumero, segundoNumero);

            //Assert
            Assert.Equal(resultadoEsperado, resultadoAtual);
        }
    }
}
