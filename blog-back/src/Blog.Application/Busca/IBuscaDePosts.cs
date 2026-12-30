namespace Blog.Application.Busca;

public interface IBuscaDePosts
{
    Task<ResultadoDaBuscaDto> BuscarAsync(
        IReadOnlyList<string> palavras, string? tema, int limite, CancellationToken ct);
}
