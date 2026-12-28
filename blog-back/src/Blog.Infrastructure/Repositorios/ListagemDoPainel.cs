using Blog.Application.Painel;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class ListagemDoPainel(BlogDbContext db) : IListagemDoPainel
{
    public async Task<IReadOnlyList<PostDoPainelDto>> ListarAsync(int? autorId, CancellationToken ct)
    {
        var consulta = db.Posts.AsNoTracking();

        if (autorId is not null)
            consulta = consulta.Where(p => p.AutorId == autorId);

        return await consulta
            .OrderByDescending(p => p.CriadoEm)
            .ThenByDescending(p => p.Id)
            .Select(p => new PostDoPainelDto(
                p.Id,
                p.Titulo,
                p.Slug,
                p.Status.ToString(),
                p.Destaque,
                p.Autor.Nome,
                p.CriadoEm,
                p.PublicadoEm,
                p.AtualizadoEm))
            .ToListAsync(ct);
    }
}
