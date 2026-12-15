using Blog.Application.Posts;

namespace Blog.Application.Tests;

public class ObterDestaqueTests
{
    private static readonly TemaDto Tema = new("DevOps", "devops");

    private static PostResumoDto Resumo(string slug) =>
        new(slug, slug, "Linha fina", 2, new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc), Tema);

    [Fact]
    public async Task Devolve_o_post_marcado_como_destaque()
    {
        var listagem = new ListagemFalsa(destaque: Resumo("em-destaque"), recentes: [Resumo("mais-recente")]);

        var resultado = await new ObterDestaque(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal("em-destaque", resultado?.Slug);
    }

    [Fact]
    public async Task Sem_destaque_usa_o_post_mais_recente()
    {
        var listagem = new ListagemFalsa(destaque: null, recentes: [Resumo("mais-recente")]);

        var resultado = await new ObterDestaque(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal("mais-recente", resultado?.Slug);
    }

    [Fact]
    public async Task Sem_nenhum_post_publicado_devolve_nulo()
    {
        var listagem = new ListagemFalsa(destaque: null, recentes: []);

        var resultado = await new ObterDestaque(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Null(resultado);
    }

    private class ListagemFalsa(PostResumoDto? destaque, List<PostResumoDto> recentes) : IListagemDePosts
    {
        public Task<PostResumoDto?> ObterDestaqueAsync(CancellationToken ct) =>
            Task.FromResult(destaque);

        public Task<IReadOnlyList<PostResumoDto>> ListarPublicadosAsync(int limite, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<PostResumoDto>>(recentes.Take(limite).ToList());
    }
}
