using Blog.Domain.Entidades;

namespace Blog.Application.Editor;

public interface IEditorDePosts
{
    Task<bool> TemaExisteAsync(int temaId, CancellationToken ct);
    Task<bool> SlugEmUsoAsync(string slug, CancellationToken ct);
    Task AdicionarAsync(Post post, CancellationToken ct);
    Task<IReadOnlyList<TemaDoEditorDto>> ListarTemasAsync(CancellationToken ct);
}
