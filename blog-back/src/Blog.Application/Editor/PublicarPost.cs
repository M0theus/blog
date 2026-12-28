using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public class PublicarPost(IEditorDePosts editor)
{
    public async Task<ResultadoDoEditor<PostParaEditarDto>> ExecutarAsync(UsuarioAtual usuario, int id, CancellationToken ct)
    {
        var post = await editor.ObterAsync(id, ct);
        if (post is null || !RegrasDoPost.PodeMexer(usuario, post))
            return ResultadoDoEditor<PostParaEditarDto>.Inexistente();

        if (post.Status != StatusPost.Publicado)
        {
            var agora = DateTime.UtcNow;
            post.Status = StatusPost.Publicado;
            post.PublicadoEm ??= agora;
            post.AtualizadoEm = agora;
            await editor.SalvarAsync(ct);
        }

        return ResultadoDoEditor<PostParaEditarDto>.Sucesso(RegrasDoPost.ParaEditar(post));
    }
}
