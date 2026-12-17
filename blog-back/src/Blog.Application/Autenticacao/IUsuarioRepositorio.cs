using Blog.Domain.Entidades;

namespace Blog.Application.Autenticacao;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
}
