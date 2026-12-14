using Blog.Application.Posts;
using Blog.Domain.Entidades;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class PostRepositorio(BlogDbContext db) : IPostRepositorio
{
    public Task<Post?> ObterPorSlugAsync(string slug, CancellationToken ct) =>
        db.Posts
            .AsNoTracking()
            .Include(p => p.Autor)
            .Include(p => p.Temas).ThenInclude(pt => pt.Tema)
            .FirstOrDefaultAsync(p => p.Slug == slug, ct);
}
