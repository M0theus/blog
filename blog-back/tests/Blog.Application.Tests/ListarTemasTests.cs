using Blog.Application.Temas;

namespace Blog.Application.Tests;

public class ListarTemasTests
{
    [Fact]
    public async Task Temas_sem_posts_publicados_nao_aparecem()
    {
        var listagem = new ListagemFalsa(
            new TemaComContagemDto("DevOps", "devops", 2),
            new TemaComContagemDto("Carreira", "carreira", 0));

        var temas = await new ListarTemas(listagem).ExecutarAsync(CancellationToken.None);

        var tema = Assert.Single(temas);
        Assert.Equal("devops", tema.Slug);
    }

    [Fact]
    public async Task Ordena_pela_quantidade_e_depois_pelo_nome()
    {
        var listagem = new ListagemFalsa(
            new TemaComContagemDto("Front-end", "front", 1),
            new TemaComContagemDto("Dados", "dados", 1),
            new TemaComContagemDto("DevOps", "devops", 5));

        var temas = await new ListarTemas(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal(new[] { "devops", "dados", "front" }, temas.Select(t => t.Slug));
    }

    [Fact]
    public async Task Sem_temas_devolve_lista_vazia()
    {
        var temas = await new ListarTemas(new ListagemFalsa()).ExecutarAsync(CancellationToken.None);

        Assert.Empty(temas);
    }

    private class ListagemFalsa(params TemaComContagemDto[] temas) : IListagemDeTemas
    {
        public Task<IReadOnlyList<TemaComContagemDto>> ListarComContagemAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<TemaComContagemDto>>(temas);
    }
}
