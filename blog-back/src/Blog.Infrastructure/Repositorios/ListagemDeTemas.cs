using Blog.Application.Temas;
using Blog.Domain.Enums;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class ListagemDeTemas(BlogDbContext db) : IListagemDeTemas
{
    public async Task<IReadOnlyList<TemaComContagemDto>> ListarComContagemAsync(CancellationToken ct) =>
        await db.Temas
            .AsNoTracking()
            .Select(t => new TemaComContagemDto(
                t.Nome,
                t.Slug,
                t.Posts.Count(pt => pt.Post.Status == StatusPost.Publicado)))
            .ToListAsync(ct);
}
