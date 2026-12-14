using Blog.Application.Posts;
using Blog.Domain.Enums;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class ListagemDePosts(BlogDbContext db) : IListagemDePosts
{
    public async Task<IReadOnlyList<PostResumoDto>> ListarPublicadosAsync(int limite, CancellationToken ct) =>
        await db.Posts
            .AsNoTracking()
            .Where(p => p.Status == StatusPost.Publicado)
            .OrderByDescending(p => p.PublicadoEm)
            .ThenByDescending(p => p.Id)
            .Take(limite)
            .Select(p => new PostResumoDto(
                p.Titulo,
                p.Slug,
                p.LinhaFina,
                p.TempoLeituraMin,
                p.PublicadoEm ?? p.CriadoEm,
                p.Temas
                    .Where(pt => pt.Principal)
                    .Select(pt => new TemaDto(pt.Tema.Nome, pt.Tema.Slug))
                    .FirstOrDefault()))
            .ToListAsync(ct);
}
