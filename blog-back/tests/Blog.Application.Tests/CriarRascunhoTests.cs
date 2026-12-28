using Blog.Application.Editor;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class CriarRascunhoTests
{
    private const int TemaValido = 1;

    private static NovoPostDto PedidoValido(string titulo = "Docker do zero") =>
        new(titulo, "Uma linha fina", TemaValido, "## Olá\n\nTexto do post.");

    [Fact]
    public async Task Cria_como_rascunho_com_o_autor_do_token()
    {
        var editor = new EditorFalso();

        var resultado = await new CriarRascunho(editor).ExecutarAsync(7, PedidoValido(), CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        var post = Assert.Single(editor.Adicionados);
        Assert.Equal(7, post.AutorId);
        Assert.Equal(StatusPost.Rascunho, post.Status);
        Assert.False(post.Destaque);
        Assert.Null(post.PublicadoEm);
        Assert.Equal("docker-do-zero", resultado.Valor!.Slug);
        Assert.Equal(42, resultado.Valor.Id);
    }

    [Fact]
    public async Task Liga_o_tema_escolhido_como_principal()
    {
        var editor = new EditorFalso();

        await new CriarRascunho(editor).ExecutarAsync(1, PedidoValido(), CancellationToken.None);

        var tema = Assert.Single(Assert.Single(editor.Adicionados).Temas);
        Assert.Equal(TemaValido, tema.TemaId);
        Assert.True(tema.Principal);
    }

    [Fact]
    public async Task Linha_fina_vazia_vira_texto_vazio()
    {
        var editor = new EditorFalso();
        var pedido = PedidoValido() with { LinhaFina = null };

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, pedido, CancellationToken.None);

        Assert.True(resultado.DeuCerto);
        Assert.Equal(string.Empty, Assert.Single(editor.Adicionados).LinhaFina);
    }

    [Fact]
    public async Task Titulo_vazio_devolve_erro_no_campo_titulo()
    {
        var editor = new EditorFalso();

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, PedidoValido("   "), CancellationToken.None);

        Assert.False(resultado.DeuCerto);
        Assert.True(resultado.Erros.ContainsKey("titulo"));
        Assert.Empty(editor.Adicionados);
    }

    [Fact]
    public async Task Campos_grandes_demais_devolvem_erro_em_cada_campo()
    {
        var editor = new EditorFalso();
        var pedido = new NovoPostDto(new string('t', 201), new string('l', 301), TemaValido, new string('c', 100_001));

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, pedido, CancellationToken.None);

        Assert.Equal(["conteudo", "linhaFina", "titulo"], resultado.Erros.Keys.Order());
        Assert.Empty(editor.Adicionados);
    }

    [Fact]
    public async Task Tema_inexistente_devolve_erro()
    {
        var editor = new EditorFalso();
        var pedido = PedidoValido() with { TemaPrincipalId = 999 };

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, pedido, CancellationToken.None);

        Assert.True(resultado.Erros.ContainsKey("temaPrincipalId"));
    }

    [Fact]
    public async Task Texto_vazio_devolve_erro()
    {
        var editor = new EditorFalso();
        var pedido = PedidoValido() with { Conteudo = "  \n " };

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, pedido, CancellationToken.None);

        Assert.True(resultado.Erros.ContainsKey("conteudo"));
    }

    [Fact]
    public async Task Slug_repetido_ganha_numero_no_fim()
    {
        var editor = new EditorFalso("docker-do-zero", "docker-do-zero-2");

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, PedidoValido(), CancellationToken.None);

        Assert.Equal("docker-do-zero-3", resultado.Valor!.Slug);
    }

    [Fact]
    public async Task Slug_reservado_destaque_nunca_e_usado()
    {
        var editor = new EditorFalso();

        var resultado = await new CriarRascunho(editor).ExecutarAsync(1, PedidoValido("Destaque"), CancellationToken.None);

        Assert.Equal("destaque-2", resultado.Valor!.Slug);
    }

    private class EditorFalso(params string[] slugsUsados) : IEditorDePosts
    {
        public List<Post> Adicionados { get; } = [];

        public Task<bool> TemaExisteAsync(int temaId, CancellationToken ct) =>
            Task.FromResult(temaId == TemaValido);

        public Task<bool> SlugEmUsoAsync(string slug, CancellationToken ct) =>
            Task.FromResult(slugsUsados.Contains(slug));

        public Task AdicionarAsync(Post post, CancellationToken ct)
        {
            post.Id = 42;
            Adicionados.Add(post);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<TemaDoEditorDto>> ListarTemasAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<TemaDoEditorDto>>([]);
    }
}
