namespace Blog.Application.Posts;

public class ObterDestaque(IListagemDePosts listagem)
{
    public async Task<PostResumoDto?> ExecutarAsync(CancellationToken ct)
    {
        var destaque = await listagem.ObterDestaqueAsync(ct);
        if (destaque is not null)
            return destaque;

        var recentes = await listagem.ListarPublicadosAsync(1, ct);
        return recentes.FirstOrDefault();
    }
}
