namespace Blog.Application.Temas;

public interface IListagemDeTemas
{
    Task<IReadOnlyList<TemaComContagemDto>> ListarComContagemAsync(CancellationToken ct);
}
