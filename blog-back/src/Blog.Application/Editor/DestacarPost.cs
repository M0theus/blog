using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public class DestacarPost(IEditorDePosts editor)
{
    public async Task<ResultadoDoEditor<PostParaEditarDto>> ExecutarAsync(UsuarioAtual usuario, int id, CancellationToken ct)
    {
        if (usuario.Papel != PapelUsuario.Admin)
            return ResultadoDoEditor<PostParaEditarDto>.SemPermissao();

        var post = await editor.ObterAsync(id, ct);
        if (post is null)
            return ResultadoDoEditor<PostParaEditarDto>.Inexistente();

        if (post.Status != StatusPost.Publicado)
            return ResultadoDoEditor<PostParaEditarDto>.Falha("status", "Publique o post antes de colocá-lo em destaque.");

        if (!post.Destaque)
            await editor.DestacarAsync(post, ct);

        return ResultadoDoEditor<PostParaEditarDto>.Sucesso(RegrasDoPost.ParaEditar(post));
    }
}
