using Blog.Domain.Entidades;

namespace Blog.Application.Editor;

public interface IEditorDePosts
{
    Task<bool> TemaExisteAsync(int temaId, CancellationToken ct);
    Task<bool> SlugEmUsoAsync(string slug, int? ignorarPostId, CancellationToken ct);
    Task AdicionarAsync(Post post, CancellationToken ct);
    Task<IReadOnlyList<TemaDoEditorDto>> ListarTemasAsync(CancellationToken ct);
    Task<Post?> ObterAsync(int id, CancellationToken ct);
    Task SalvarAsync(CancellationToken ct);
    Task DestacarAsync(Post post, CancellationToken ct);
    Task RemoverAsync(Post post, CancellationToken ct);
}
