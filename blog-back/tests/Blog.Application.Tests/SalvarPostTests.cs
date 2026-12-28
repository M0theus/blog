using Blog.Application.Editor;
using Blog.Application.Painel;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class SalvarPostTests
{
    private static readonly UsuarioAtual Dono = new(7, PapelUsuario.Autor);

    private static (EditorFalso Editor, Post Post) EditorCom(StatusPost status)
    {
        var editor = new EditorFalso();
        var post = EditorFalso.Rascunho(10, autorId: 7);
        post.Status = status;
        if (status == StatusPost.Publicado)
            post.PublicadoEm = DateTime.UtcNow.AddDays(-1);
        editor.Posts.Add(post);
        return (editor, post);
    }

    private static NovoPostDto Pedido(string titulo, int tema = EditorFalso.OutroTemaValido) =>
        new(titulo, "Linha nova", tema, "texto novo");

    [Fact]
    public async Task Salva_os_campos_e_atualiza_a_data()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo antigo"), CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.True(editor.Salvou);
        Assert.Equal("Linha nova", post.LinhaFina);
        Assert.Equal("texto novo", post.Conteudo);
        Assert.True(post.AtualizadoEm > new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Assert.Equal(EditorFalso.OutroTemaValido, resultado.Valor!.TemaPrincipalId);
    }

    [Fact]
    public async Task Trocar_o_tema_deixa_um_so_tema_principal()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo antigo"), CancellationToken.None);

        var principal = Assert.Single(post.Temas, t => t.Principal);
        Assert.Equal(EditorFalso.OutroTemaValido, principal.TemaId);
        Assert.DoesNotContain(post.Temas, t => t.TemaId == EditorFalso.TemaValido);
    }

    [Fact]
    public async Task Tema_secundario_escolhido_vira_principal_sem_duplicar()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado);
        post.Temas.Add(new PostTema { PostId = 10, TemaId = EditorFalso.OutroTemaValido, Principal = false });

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo antigo"), CancellationToken.None);

        var tema = Assert.Single(post.Temas);
        Assert.Equal(EditorFalso.OutroTemaValido, tema.TemaId);
        Assert.True(tema.Principal);
    }

    [Fact]
    public async Task Rascunho_com_titulo_novo_ganha_slug_novo()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo novo"), CancellationToken.None);

        Assert.Equal("titulo-novo", post.Slug);
    }

    [Fact]
    public async Task Rascunho_com_titulo_de_outro_post_ganha_numero()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);
        editor.Posts.Add(EditorFalso.Rascunho(11, autorId: 7, titulo: "Titulo novo"));

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo novo"), CancellationToken.None);

        Assert.Equal("titulo-novo-2", post.Slug);
    }

    [Fact]
    public async Task Publicado_mantem_o_slug_mesmo_com_titulo_novo()
    {
        var (editor, post) = EditorCom(StatusPost.Publicado);

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo novo"), CancellationToken.None);

        Assert.Equal("Titulo novo", post.Titulo);
        Assert.Equal("titulo-antigo", post.Slug);
    }

    [Fact]
    public async Task Despublicado_mantem_o_slug_de_quando_foi_publicado()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);
        post.PublicadoEm = DateTime.UtcNow.AddDays(-3);

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo novo"), CancellationToken.None);

        Assert.Equal("Titulo novo", post.Titulo);
        Assert.Equal("titulo-antigo", post.Slug);
    }

    [Fact]
    public async Task Mesmo_titulo_mantem_o_mesmo_slug_sem_numero()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("  Titulo antigo  "), CancellationToken.None);

        Assert.Equal("titulo-antigo", post.Slug);
    }

    [Fact]
    public async Task Pontuacao_nova_no_titulo_nao_vira_numero()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("Titulo antigo?"), CancellationToken.None);

        Assert.Equal("titulo-antigo", post.Slug);
    }

    [Fact]
    public async Task Admin_salva_post_de_outra_pessoa()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new SalvarPost(editor)
            .ExecutarAsync(new UsuarioAtual(1, PapelUsuario.Admin), 10, Pedido("Revisado"), CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.Equal("Revisado", post.Titulo);
        Assert.Equal(7, post.AutorId);
    }

    [Fact]
    public async Task Autor_nao_salva_post_de_outra_pessoa()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new SalvarPost(editor)
            .ExecutarAsync(new UsuarioAtual(8, PapelUsuario.Autor), 10, Pedido("Invasão"), CancellationToken.None);

        Assert.True(resultado.NaoEncontrado);
        Assert.False(editor.Salvou);
        Assert.Equal("Titulo antigo", post.Titulo);
    }

    [Fact]
    public async Task Campos_invalidos_nao_salvam_nada()
    {
        var (editor, post) = EditorCom(StatusPost.Rascunho);

        var resultado = await new SalvarPost(editor).ExecutarAsync(Dono, 10, Pedido("", tema: 999), CancellationToken.None);

        Assert.True(resultado.Erros.ContainsKey("titulo"));
        Assert.True(resultado.Erros.ContainsKey("temaPrincipalId"));
        Assert.False(editor.Salvou);
        Assert.Equal("Titulo antigo", post.Titulo);
        Assert.Equal(EditorFalso.TemaValido, Assert.Single(post.Temas).TemaId);
    }
}
