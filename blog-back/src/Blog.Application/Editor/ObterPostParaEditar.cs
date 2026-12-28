using Blog.Application.Painel;

namespace Blog.Application.Editor;

public class ObterPostParaEditar(IEditorDePosts editor)
{
    public async Task<PostParaEditarDto?> ExecutarAsync(UsuarioAtual usuario, int id, CancellationToken ct)
    {
        var post = await editor.ObterAsync(id, ct);

        if (post is null || !RegrasDoPost.PodeMexer(usuario, post))
            return null;

        return RegrasDoPost.ParaEditar(post);
    }
}
