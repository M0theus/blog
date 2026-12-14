using Blog.Application.Leituras;
using Blog.Application.Posts;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class RegistrarLeituraTests
{
    private const string Slug = "meu-post";

    [Fact]
    public async Task Leitura_de_post_publicado_e_registrada()
    {
        var leituras = new LeiturasFalsas();
        var casoDeUso = new RegistrarLeitura(new PostsFalsos(CriarPost(StatusPost.Publicado)), leituras);

        var registrada = await casoDeUso.ExecutarAsync(Slug, CancellationToken.None);

        Assert.True(registrada);
        var leitura = Assert.Single(leituras.Adicionadas);
        Assert.Equal(42, leitura.PostId);
    }

    [Fact]
    public async Task Rascunho_nao_recebe_leitura()
    {
        var leituras = new LeiturasFalsas();
        var casoDeUso = new RegistrarLeitura(new PostsFalsos(CriarPost(StatusPost.Rascunho)), leituras);

        var registrada = await casoDeUso.ExecutarAsync(Slug, CancellationToken.None);

        Assert.False(registrada);
        Assert.Empty(leituras.Adicionadas);
    }

    [Fact]
    public async Task Slug_inexistente_nao_recebe_leitura()
    {
        var leituras = new LeiturasFalsas();
        var casoDeUso = new RegistrarLeitura(new PostsFalsos(CriarPost(StatusPost.Publicado)), leituras);

        var registrada = await casoDeUso.ExecutarAsync("outro-slug", CancellationToken.None);

        Assert.False(registrada);
        Assert.Empty(leituras.Adicionadas);
    }

    private static Post CriarPost(StatusPost status) => new()
    {
        Id = 42,
        Titulo = "Meu post",
        Slug = Slug,
        LinhaFina = "Linha fina",
        Conteudo = "Texto",
        Status = status,
    };

    private class PostsFalsos(Post post) : IPostRepositorio
    {
        public Task<Post?> ObterPorSlugAsync(string slug, CancellationToken ct) =>
            Task.FromResult(post.Slug == slug ? post : null);
    }

    private class LeiturasFalsas : ILeituraRepositorio
    {
        public List<Leitura> Adicionadas { get; } = [];

        public Task AdicionarAsync(Leitura leitura, CancellationToken ct)
        {
            Adicionadas.Add(leitura);
            return Task.CompletedTask;
        }
    }
}
