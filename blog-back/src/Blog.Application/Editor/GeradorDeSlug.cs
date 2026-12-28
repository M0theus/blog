using System.Globalization;
using System.Text;

namespace Blog.Application.Editor;

public static class GeradorDeSlug
{
    public const int TamanhoMaximo = 190;

    public static string Gerar(string titulo)
    {
        var decomposto = titulo.Normalize(NormalizationForm.FormD);
        var slug = new StringBuilder(decomposto.Length);
        var ultimoFoiHifen = true;

        foreach (var c in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsAsciiLetterOrDigit(c))
            {
                slug.Append(char.ToLowerInvariant(c));
                ultimoFoiHifen = false;
            }
            else if (!ultimoFoiHifen)
            {
                slug.Append('-');
                ultimoFoiHifen = true;
            }
        }

        var resultado = slug.ToString().Trim('-');

        if (resultado.Length > TamanhoMaximo)
            resultado = resultado[..TamanhoMaximo].TrimEnd('-');

        return resultado.Length == 0 ? "post" : resultado;
    }
}
