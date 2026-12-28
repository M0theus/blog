using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public class ExcluirPost(IEditorDePosts editor)
{
    public async Task<ResultadoDoEditor<PostExcluidoDto>> ExecutarAsync(UsuarioAtual usuario, int id, CancellationToken ct)
    {
        var post = await editor.ObterAsync(id, ct);
        if (post is null || !RegrasDoPost.PodeMexer(usuario, post))
            return ResultadoDoEditor<PostExcluidoDto>.Inexistente();

        var excluido = new PostExcluidoDto(post.Id, post.Slug, post.Status == StatusPost.Publicado);

        await editor.RemoverAsync(post, ct);
        return ResultadoDoEditor<PostExcluidoDto>.Sucesso(excluido);
    }
}
