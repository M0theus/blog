using Blog.Application.Editor;
using Blog.Application.Painel;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class ExcluirPostTests
{
    private static EditorFalso EditorComUmPost(StatusPost status = StatusPost.Publicado)
    {
        var editor = new EditorFalso();
        var post = EditorFalso.Rascunho(10, autorId: 7, titulo: "Post de teste");
        post.Status = status;
        post.Destaque = status == StatusPost.Publicado;
        editor.Posts.Add(post);
        return editor;
    }

    [Fact]
    public async Task Dono_exclui_e_recebe_o_slug()
    {
        var editor = EditorComUmPost();

        var resultado = await new ExcluirPost(editor)
            .ExecutarAsync(new UsuarioAtual(7, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.Equal(10, resultado.Valor!.Id);
        Assert.Equal("post-de-teste", resultado.Valor.Slug);
        Assert.True(resultado.Valor.EstavaPublicado);
        Assert.Empty(editor.Posts);
    }

    [Fact]
    public async Task Rascunho_excluido_avisa_que_nao_estava_publicado()
    {
        var editor = EditorComUmPost(StatusPost.Rascunho);

        var resultado = await new ExcluirPost(editor)
            .ExecutarAsync(new UsuarioAtual(7, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.False(resultado.Valor!.EstavaPublicado);
    }

    [Fact]
    public async Task Admin_exclui_post_de_outra_pessoa()
    {
        var editor = EditorComUmPost();

        var resultado = await new ExcluirPost(editor)
            .ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.True(editor.Removeu);
    }

    [Fact]
    public async Task Autor_nao_exclui_post_de_outra_pessoa()
    {
        var editor = EditorComUmPost();

        var resultado = await new ExcluirPost(editor)
            .ExecutarAsync(new UsuarioAtual(8, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.True(resultado.NaoEncontrado);
        Assert.False(editor.Removeu);
        Assert.Single(editor.Posts);
    }

    [Fact]
    public async Task Post_inexistente_da_nao_encontrado()
    {
        var editor = EditorComUmPost();

        var resultado = await new ExcluirPost(editor)
            .ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), 999, CancellationToken.None);

        Assert.True(resultado.NaoEncontrado);
        Assert.False(editor.Removeu);
    }
}
