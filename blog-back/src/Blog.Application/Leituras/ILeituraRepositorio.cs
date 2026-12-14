using Blog.Domain.Entidades;

namespace Blog.Application.Leituras;

public interface ILeituraRepositorio
{
    Task AdicionarAsync(Leitura leitura, CancellationToken ct);
}
