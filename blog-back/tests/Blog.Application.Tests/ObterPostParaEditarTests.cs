using Blog.Application.Editor;
using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class ObterPostParaEditarTests
{
    private static EditorFalso EditorComUmPost()
    {
        var editor = new EditorFalso();
        editor.Posts.Add(EditorFalso.Rascunho(10, autorId: 7, titulo: "Rascunho"));
        return editor;
    }

    [Fact]
    public async Task Autor_abre_o_proprio_post()
    {
        var post = await new ObterPostParaEditar(EditorComUmPost())
            .ExecutarAsync(new UsuarioAtual(7, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.NotNull(post);
        Assert.Equal("Rascunho", post.Status);
        Assert.Equal("Autora", post.Autor);
        Assert.Equal(EditorFalso.TemaValido, post.TemaPrincipalId);
        Assert.Equal("texto antigo", post.Conteudo);
    }

    [Fact]
    public async Task Autor_nao_abre_post_de_outra_pessoa()
    {
        var post = await new ObterPostParaEditar(EditorComUmPost())
            .ExecutarAsync(new UsuarioAtual(8, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.Null(post);
    }

    [Fact]
    public async Task Admin_abre_post_de_qualquer_pessoa()
    {
        var post = await new ObterPostParaEditar(EditorComUmPost())
            .ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), 10, CancellationToken.None);

        Assert.NotNull(post);
    }

    [Fact]
    public async Task Id_que_nao_existe_devolve_null()
    {
        var post = await new ObterPostParaEditar(EditorComUmPost())
            .ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), 999, CancellationToken.None);

        Assert.Null(post);
    }
}
