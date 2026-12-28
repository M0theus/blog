using Blog.Application.Editor;
using Blog.Domain.Entidades;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class EditorDePosts(BlogDbContext db) : IEditorDePosts
{
    public Task<bool> TemaExisteAsync(int temaId, CancellationToken ct) =>
        db.Temas.AnyAsync(t => t.Id == temaId, ct);

    public Task<bool> SlugEmUsoAsync(string slug, int? ignorarPostId, CancellationToken ct) =>
        db.Posts.AnyAsync(p => p.Slug == slug && p.Id != ignorarPostId, ct);

    public async Task AdicionarAsync(Post post, CancellationToken ct)
    {
        db.Posts.Add(post);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<TemaDoEditorDto>> ListarTemasAsync(CancellationToken ct) =>
        await db.Temas
            .AsNoTracking()
            .OrderBy(t => t.Nome)
            .Select(t => new TemaDoEditorDto(t.Id, t.Nome, t.Slug))
            .ToListAsync(ct);

    public Task<Post?> ObterAsync(int id, CancellationToken ct) =>
        db.Posts
            .Include(p => p.Autor)
            .Include(p => p.Temas)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task SalvarAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task DestacarAsync(Post post, CancellationToken ct)
    {
        await using var transacao = await db.Database.BeginTransactionAsync(ct);

        await db.Posts
            .Where(p => p.Destaque && p.Id != post.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Destaque, false), ct);

        post.Destaque = true;
        post.AtualizadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        await transacao.CommitAsync(ct);
    }

    public async Task RemoverAsync(Post post, CancellationToken ct)
    {
        db.Posts.Remove(post);
        await db.SaveChangesAsync(ct);
    }
}
