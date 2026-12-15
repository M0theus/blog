namespace Blog.Application.Posts;

public interface IListagemDePosts
{
    Task<IReadOnlyList<PostResumoDto>> ListarPublicadosAsync(int limite, CancellationToken ct);

    Task<PostResumoDto?> ObterDestaqueAsync(CancellationToken ct);
}
