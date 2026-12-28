using Blog.Application.Editor;
using Blog.Application.Painel;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class PublicacaoTests
{
    private static readonly UsuarioAtual Dono = new(7, PapelUsuario.Autor);
    private static readonly UsuarioAtual Admin = new(1, PapelUsuario.Admin);
    private static readonly DateTime DataAntiga = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private static (EditorFalso Editor, Post Post) EditorCom(StatusPost status, DateTime? publicadoEm = null, bool destaque = false)
    {
        var editor = new EditorFalso();
        var post = EditorFalso.Rascunho(10, autorId: 7);
        post.Status = status;
        post.PublicadoEm = publicadoEm;
        post.Destaque = destaque;
        editor.Posts.Add(post);
        return (editor, post);
    }

    [Fact]
    public async Task Publicar_rascunho_grava_status_e_data()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new PublicarPost(editor).ExecutarAsync(Dono, 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.Equal(StatusPost.Publicado, post.Status);
        Assert.NotNull(post.PublicadoEm);
        Assert.Equal(post.PublicadoEm, post.AtualizadoEm);
        Assert.True(editor.Salvou);
        Assert.Equal("Publicado", resultado.Valor!.Status);
    }

    [Fact]
    public async Task Republicar_mantem_a_data_original()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho, DataAntiga);

        await new PublicarPost(editor).ExecutarAsync(Dono, 10, CancellationToken.None);

        Assert.Equal(StatusPost.Publicado, post.Status);
        Assert.Equal(DataAntiga, post.PublicadoEm);
    }

    [Fact]
    public async Task Publicar_o_que_ja_esta_publicado_nao_muda_nada()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado, DataAntiga);

        var resultado = await new PublicarPost(editor).ExecutarAsync(Dono, 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.False(editor.Salvou);
        Assert.Equal(DataAntiga, post.PublicadoEm);
    }

    [Fact]
    public async Task Autor_nao_publica_post_de_outra_pessoa()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new PublicarPost(editor)
            .ExecutarAsync(new UsuarioAtual(8, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.True(resultado.NaoEncontrado);
        Assert.Equal(StatusPost.Rascunho, post.Status);
        Assert.False(editor.Salvou);
    }

    [Fact]
    public async Task Admin_publica_post_de_outra_pessoa()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new PublicarPost(editor).ExecutarAsync(Admin, 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.Equal(StatusPost.Publicado, post.Status);
    }

    [Fact]
    public async Task Despublicar_volta_a_rascunho_e_guarda_a_data()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado, DataAntiga);

        await new DespublicarPost(editor).ExecutarAsync(Dono, 10, CancellationToken.None);

        Assert.Equal(StatusPost.Rascunho, post.Status);
        Assert.Equal(DataAntiga, post.PublicadoEm);
        Assert.True(editor.Salvou);
    }

    [Fact]
    public async Task Despublicar_tira_o_destaque()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado, DataAntiga, destaque: true);

        await new DespublicarPost(editor).ExecutarAsync(Dono, 10, CancellationToken.None);

        Assert.False(post.Destaque);
    }

    [Fact]
    public async Task Autor_nao_despublica_post_de_outra_pessoa()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado, DataAntiga);

        var resultado = await new DespublicarPost(editor)
            .ExecutarAsync(new UsuarioAtual(8, PapelUsuario.Autor), 10, CancellationToken.None);

        Assert.True(resultado.NaoEncontrado);
        Assert.Equal(StatusPost.Publicado, post.Status);
    }

    [Fact]
    public async Task Admin_destaca_post_publicado_e_tira_o_anterior()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado, DataAntiga);
        var antigo = EditorFalso.Rascunho(11, autorId: 1, titulo: "Antigo");
        antigo.Status = StatusPost.Publicado;
        antigo.Destaque = true;
        editor.Posts.Add(antigo);

        var resultado = await new DestacarPost(editor).ExecutarAsync(Admin, 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.True(post.Destaque);
        Assert.False(antigo.Destaque);
        Assert.True(resultado.Valor!.Destaque);
    }

    [Fact]
    public async Task Destacar_quem_ja_e_destaque_nao_mexe_no_banco()
    {
        var (editor, _) = EditorCom(StatusPost.Publicado, DataAntiga, destaque: true);

        var resultado = await new DestacarPost(editor).ExecutarAsync(Admin, 10, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.False(editor.Destacou);
    }

    [Fact]
    public async Task Autor_nao_pode_destacar_nem_o_proprio_post()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado, DataAntiga);

        var resultado = await new DestacarPost(editor).ExecutarAsync(Dono, 10, CancellationToken.None);

        Assert.True(resultado.Proibido);
        Assert.False(resultado.DeuCerto);
        Assert.False(post.Destaque);
    }

    [Fact]
    public async Task Rascunho_nao_pode_ser_destaque()
    {
        var (editor, _) = EditorCom(StatusPost.Rascunho);

        var resultado = await new DestacarPost(editor).ExecutarAsync(Admin, 10, CancellationToken.None);

        Assert.True(resultado.Erros.ContainsKey("status"));
        Assert.False(editor.Destacou);
    }

    [Fact]
    public async Task Destacar_post_inexistente_da_nao_encontrado()
    {
        var (editor, _) = EditorCom(StatusPost.Publicado, DataAntiga);

        var resultado = await new DestacarPost(editor).ExecutarAsync(Admin, 999, CancellationToken.None);

        Assert.True(resultado.NaoEncontrado);
    }
}
