using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Posts;

public class ObterPostPorSlug(IPostRepositorio repositorio)
{
    public async Task<PostDetalheDto?> ExecutarAsync(string slug, CancellationToken ct)
    {
        var post = await repositorio.ObterPorSlugAsync(slug, ct);

        if (post is null || post.Status != StatusPost.Publicado)
            return null;

        return ParaDto(post);
    }

    private static PostDetalheDto ParaDto(Post post)
    {
        var principal = post.Temas.SingleOrDefault(pt => pt.Principal)?.Tema;

        return new PostDetalheDto(
            post.Titulo,
            post.Slug,
            post.LinhaFina,
            post.Conteudo,
            TempoDeLeitura.EmMinutos(post.Conteudo),
            post.PublicadoEm ?? post.CriadoEm,
            new AutorResumoDto(post.Autor.Nome),
            principal is null ? null : ParaDto(principal),
            post.Temas
                .Select(pt => ParaDto(pt.Tema))
                .OrderBy(t => t.Nome)
                .ToList());
    }

    private static TemaDto ParaDto(Tema tema) => new(tema.Nome, tema.Slug);
}
