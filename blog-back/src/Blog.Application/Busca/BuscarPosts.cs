namespace Blog.Application.Busca;

public class BuscarPosts(IBuscaDePosts busca)
{
    public const int LimiteDeResultados = 50;

    public Task<ResultadoDaBuscaDto> ExecutarAsync(string? texto, string? tema, CancellationToken ct)
    {
        if (NormalizadorDeBusca.TemaInvalido(tema))
            return Task.FromResult(new ResultadoDaBuscaDto(0, []));

        return busca.BuscarAsync(
            NormalizadorDeBusca.Palavras(texto),
            NormalizadorDeBusca.Tema(tema),
            LimiteDeResultados,
            ct);
    }
}
