namespace Blog.Application.Temas;

public class ListarTemas(IListagemDeTemas listagem)
{
    public async Task<IReadOnlyList<TemaComContagemDto>> ExecutarAsync(CancellationToken ct)
    {
        var temas = await listagem.ListarComContagemAsync(ct);

        return temas
            .Where(t => t.Posts > 0)
            .OrderByDescending(t => t.Posts)
            .ThenBy(t => t.Nome, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
