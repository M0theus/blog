using Blog.Application.Posts;

namespace Blog.Application.Tests;

public class TempoDeLeituraTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(50, 1)]
    [InlineData(400, 2)]
    [InlineData(1600, 8)]
    public void Calcula_200_palavras_por_minuto_com_minimo_de_1(int palavras, int minutos)
    {
        var texto = string.Join(' ', Enumerable.Repeat("palavra", palavras));

        Assert.Equal(minutos, TempoDeLeitura.EmMinutos(texto));
    }
}
