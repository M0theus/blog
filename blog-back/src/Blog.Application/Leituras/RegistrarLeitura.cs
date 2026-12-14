using Blog.Application.Posts;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Leituras;

public class RegistrarLeitura(IPostRepositorio posts, ILeituraRepositorio leituras)
{
    public async Task<bool> ExecutarAsync(string slug, CancellationToken ct)
    {
        var post = await posts.ObterPorSlugAsync(slug, ct);

        if (post is null || post.Status != StatusPost.Publicado)
            return false;

        await leituras.AdicionarAsync(new Leitura { PostId = post.Id }, ct);
        return true;
    }
}
