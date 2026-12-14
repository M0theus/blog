using Blog.Domain.Entidades;

namespace Blog.Application.Posts;

public interface IPostRepositorio
{
    Task<Post?> ObterPorSlugAsync(string slug, CancellationToken ct);
}
