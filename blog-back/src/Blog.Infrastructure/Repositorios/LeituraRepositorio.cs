using Blog.Application.Leituras;
using Blog.Domain.Entidades;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositorios;

public class LeituraRepositorio(BlogDbContext db) : ILeituraRepositorio
{
    public async Task AdicionarAsync(Leitura leitura, CancellationToken ct)
    {
        db.Leituras.Add(leitura);
        await db.SaveChangesAsync(ct);
    }
}
