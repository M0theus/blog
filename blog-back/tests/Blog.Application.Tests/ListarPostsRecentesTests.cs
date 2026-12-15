using Blog.Application.Posts;

namespace Blog.Application.Tests;

public class ListarPostsRecentesTests
{
    [Fact]
    public async Task Sem_limite_usa_10()
    {
        var listagem = new ListagemFalsa();

        await new ListarPostsRecentes(listagem).ExecutarAsync(null, CancellationToken.None);

        Assert.Equal(10, listagem.LimiteRecebido);
    }

    [Fact]
    public async Task Limite_acima_do_maximo_vira_50()
    {
        var listagem = new ListagemFalsa();

        await new ListarPostsRecentes(listagem).ExecutarAsync(1000, CancellationToken.None);

        Assert.Equal(50, listagem.LimiteRecebido);
    }

    [Fact]
    public async Task Limite_menor_que_1_vira_1()
    {
        var listagem = new ListagemFalsa();

        await new ListarPostsRecentes(listagem).ExecutarAsync(-3, CancellationToken.None);

        Assert.Equal(1, listagem.LimiteRecebido);
    }

    [Fact]
    public async Task Devolve_os_posts_da_listagem_na_mesma_ordem()
    {
        var listagem = new ListagemFalsa();

        var posts = await new ListarPostsRecentes(listagem).ExecutarAsync(5, CancellationToken.None);

        Assert.Equal(new[] { "post-novo", "post-antigo" }, posts.Select(p => p.Slug));
    }

    private class ListagemFalsa : IListagemDePosts
    {
        public int? LimiteRecebido { get; private set; }

        public Task<IReadOnlyList<PostResumoDto>> ListarPublicadosAsync(int limite, CancellationToken ct)
        {
            LimiteRecebido = limite;
            var tema = new TemaDto("DevOps", "devops");

            IReadOnlyList<PostResumoDto> posts =
            [
                new("Post novo", "post-novo", "Linha fina", 2, new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc), tema),
                new("Post antigo", "post-antigo", "Linha fina", 3, new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc), tema),
            ];

            return Task.FromResult(posts);
        }

        public Task<PostResumoDto?> ObterDestaqueAsync(CancellationToken ct) =>
            Task.FromResult<PostResumoDto?>(null);
    }
}
