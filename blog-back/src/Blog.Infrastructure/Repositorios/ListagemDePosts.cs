using System.Linq.Expressions;
using Blog.Application.Posts;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class ListagemDePosts(BlogDbContext db) : IListagemDePosts
{
    internal static readonly Expression<Func<Post, PostResumoDto>> ParaResumo = p => new PostResumoDto(
        p.Titulo,
        p.Slug,
        p.LinhaFina,
        p.TempoLeituraMin,
        p.PublicadoEm ?? p.CriadoEm,
        p.Temas
            .Where(pt => pt.Principal)
            .Select(pt => new TemaDto(pt.Tema.Nome, pt.Tema.Slug))
            .FirstOrDefault());

    public async Task<IReadOnlyList<PostResumoDto>> ListarPublicadosAsync(int limite, CancellationToken ct) =>
        await db.Posts
            .AsNoTracking()
            .Where(p => p.Status == StatusPost.Publicado)
            .OrderByDescending(p => p.PublicadoEm)
            .ThenByDescending(p => p.Id)
            .Take(limite)
            .Select(ParaResumo)
            .ToListAsync(ct);

    public Task<PostResumoDto?> ObterDestaqueAsync(CancellationToken ct) =>
        db.Posts
            .AsNoTracking()
            .Where(p => p.Status == StatusPost.Publicado && p.Destaque)
            .Select(ParaResumo)
            .FirstOrDefaultAsync(ct);
}
