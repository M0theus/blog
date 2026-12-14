namespace Blog.Application.Posts;

public class ListarPostsRecentes(IListagemDePosts listagem)
{
    public const int LimitePadrao = 10;
    public const int LimiteMaximo = 50;

    public Task<IReadOnlyList<PostResumoDto>> ExecutarAsync(int? limite, CancellationToken ct)
    {
        var limiteValido = Math.Clamp(limite ?? LimitePadrao, 1, LimiteMaximo);
        return listagem.ListarPublicadosAsync(limiteValido, ct);
    }
}
