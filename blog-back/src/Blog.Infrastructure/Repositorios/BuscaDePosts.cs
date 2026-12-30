using Blog.Application.Busca;
using Blog.Domain.Enums;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class BuscaDePosts(BlogDbContext db) : IBuscaDePosts
{
    public async Task<ResultadoDaBuscaDto> BuscarAsync(
        IReadOnlyList<string> palavras, string? tema, int limite, CancellationToken ct)
    {
        var consulta = db.Posts
            .AsNoTracking()
            .Where(p => p.Status == StatusPost.Publicado);

        foreach (var palavra in palavras)
        {
            var padrao = $"%{EscaparCuringas(palavra)}%";
            consulta = consulta.Where(p =>
                EF.Functions.ILike(BlogDbContext.SemAcento(p.Titulo), padrao, "\\"));
        }

        if (tema is not null)
        {
            consulta = consulta.Where(p => p.Temas.Any(pt => pt.Tema.Slug == tema));
        }

        var total = await consulta.CountAsync(ct);

        var posts = await consulta
            .OrderByDescending(p => p.PublicadoEm)
            .ThenByDescending(p => p.Id)
            .Take(limite)
            .Select(ListagemDePosts.ParaResumo)
            .ToListAsync(ct);

        return new ResultadoDaBuscaDto(total, posts);
    }

    private static string EscaparCuringas(string texto) =>
        texto.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
