using Blog.Application.Autenticacao;
using Blog.Domain.Entidades;
using Blog.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Repositorios;

public class UsuarioRepositorio(BlogDbContext db) : IUsuarioRepositorio
{
    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct) =>
        db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, ct);
}
