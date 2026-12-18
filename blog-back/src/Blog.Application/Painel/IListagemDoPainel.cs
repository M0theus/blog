namespace Blog.Application.Painel;

public interface IListagemDoPainel
{
    Task<IReadOnlyList<PostDoPainelDto>> ListarAsync(int? autorId, CancellationToken ct);
}
