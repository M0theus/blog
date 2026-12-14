namespace Blog.Application.Posts;

public static class TempoDeLeitura
{
    private const double PalavrasPorMinuto = 200;

    public static int EmMinutos(string texto)
    {
        var palavras = texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        return Math.Max(1, (int)Math.Round(palavras / PalavrasPorMinuto));
    }
}
