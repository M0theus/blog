using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Blog.Application.Busca;

public static partial class NormalizadorDeBusca
{
    public const int TamanhoMaximoDoTexto = 100;
    public const int MaximoDePalavras = 5;

    public static IReadOnlyList<string> Palavras(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return [];

        var limpo = texto.Trim();
        if (limpo.Length > TamanhoMaximoDoTexto)
            limpo = limpo[..TamanhoMaximoDoTexto];

        return SemAcento(limpo)
            .ToLowerInvariant()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Distinct()
            .Take(MaximoDePalavras)
            .ToList();
    }

    public static string? Tema(string? tema)
    {
        if (string.IsNullOrWhiteSpace(tema))
            return null;

        var limpo = tema.Trim().ToLowerInvariant();
        return FormatoDeSlug().IsMatch(limpo) && limpo.Length <= 60 ? limpo : null;
    }

    public static bool TemaInvalido(string? tema) =>
        !string.IsNullOrWhiteSpace(tema) && Tema(tema) is null;

    private static string SemAcento(string texto)
    {
        var decomposto = texto.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(decomposto.Length);

        foreach (var c in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                resultado.Append(c);
        }

        return resultado.ToString().Normalize(NormalizationForm.FormC);
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex FormatoDeSlug();
}
