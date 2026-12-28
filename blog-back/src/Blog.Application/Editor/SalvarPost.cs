using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public class SalvarPost(IEditorDePosts editor)
{
    public async Task<ResultadoDoEditor<PostParaEditarDto>> ExecutarAsync(
        UsuarioAtual usuario, int id, NovoPostDto pedido, CancellationToken ct)
    {
        var post = await editor.ObterAsync(id, ct);
        if (post is null || !RegrasDoPost.PodeMexer(usuario, post))
            return ResultadoDoEditor<PostParaEditarDto>.Inexistente();

        var (campos, erros) = await RegrasDoPost.ValidarAsync(pedido, editor, ct);
        if (erros.Count > 0)
            return ResultadoDoEditor<PostParaEditarDto>.Falha(erros);

        if (post.Status == StatusPost.Rascunho && campos.Titulo != post.Titulo)
            post.Slug = await RegrasDoPost.GerarSlugLivreAsync(campos.Titulo, editor, post.Id, ct);

        post.Titulo = campos.Titulo;
        post.LinhaFina = campos.LinhaFina;
        post.Conteudo = campos.Conteudo;
        post.AtualizadoEm = DateTime.UtcNow;
        RegrasDoPost.DefinirTemaPrincipal(post, campos.TemaPrincipalId);

        await editor.SalvarAsync(ct);
        return ResultadoDoEditor<PostParaEditarDto>.Sucesso(RegrasDoPost.ParaEditar(post));
    }
}
