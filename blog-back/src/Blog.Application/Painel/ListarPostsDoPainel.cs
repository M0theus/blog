using Blog.Domain.Enums;

namespace Blog.Application.Painel;

public class ListarPostsDoPainel(IListagemDoPainel listagem)
{
    public Task<IReadOnlyList<PostDoPainelDto>> ExecutarAsync(UsuarioAtual usuario, CancellationToken ct)
    {
        int? autorId = usuario.Papel == PapelUsuario.Admin ? null : usuario.Id;
        return listagem.ListarAsync(autorId, ct);
    }
}
