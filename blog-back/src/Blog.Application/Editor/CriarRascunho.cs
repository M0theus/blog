using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Editor;

public class CriarRascunho(IEditorDePosts editor)
{
    public async Task<ResultadoDoEditor<PostCriadoDto>> ExecutarAsync(int autorId, NovoPostDto pedido, CancellationToken ct)
    {
        var (campos, erros) = await RegrasDoPost.ValidarAsync(pedido, editor, ct);
        if (erros.Count > 0)
            return ResultadoDoEditor<PostCriadoDto>.Falha(erros);

        var agora = DateTime.UtcNow;
        var post = new Post
        {
            AutorId = autorId,
            Titulo = campos.Titulo,
            Slug = await RegrasDoPost.GerarSlugLivreAsync(campos.Titulo, editor, null, ct),
            LinhaFina = campos.LinhaFina,
            Conteudo = campos.Conteudo,
            Status = StatusPost.Rascunho,
            Destaque = false,
            PublicadoEm = null,
            CriadoEm = agora,
            AtualizadoEm = agora,
        };
        RegrasDoPost.DefinirTemaPrincipal(post, campos.TemaPrincipalId);

        await editor.AdicionarAsync(post, ct);
        return ResultadoDoEditor<PostCriadoDto>.Sucesso(new PostCriadoDto(post.Id, post.Slug));
    }
}
