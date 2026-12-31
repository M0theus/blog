using Blog.Application.Arquivo;
using Blog.Application.Posts;

namespace Blog.Application.Tests;

public class MontarArquivoTests
{
    private static readonly TemaDto Tema = new("DevOps", "devops");

    private static PostResumoDto Post(string slug, DateTime publicadoEmUtc) =>
        new(slug, slug, "", 3, publicadoEmUtc, Tema);

    private static DateTime Utc(int ano, int mes, int dia, int hora = 12) =>
        new(ano, mes, dia, hora, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Agrupa_por_ano_do_mais_novo_para_o_mais_antigo()
    {
        var listagem = new ListagemFalsa(
            Post("c", Utc(2026, 12, 1)),
            Post("b", Utc(2026, 3, 1)),
            Post("a", Utc(2025, 11, 1)));

        var arquivo = await new MontarArquivo(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal(3, arquivo.Total);
        Assert.Equal(new[] { 2026, 2025 }, arquivo.Anos.Select(a => a.Ano));
        Assert.Equal(new[] { 2, 1 }, arquivo.Anos.Select(a => a.Total));
    }

    [Fact]
    public async Task Mantem_a_ordem_dos_posts_dentro_do_ano()
    {
        var listagem = new ListagemFalsa(
            Post("novo", Utc(2026, 12, 1)),
            Post("antigo", Utc(2026, 1, 1)));

        var arquivo = await new MontarArquivo(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal(new[] { "novo", "antigo" }, arquivo.Anos[0].Posts.Select(p => p.Slug));
    }

    [Fact]
    public async Task Post_da_noite_de_31_de_dezembro_fica_no_ano_certo()
    {
        var listagem = new ListagemFalsa(Post("reveillon", Utc(2027, 1, 1, hora: 1)));

        var arquivo = await new MontarArquivo(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal(2026, Assert.Single(arquivo.Anos).Ano);
    }

    [Fact]
    public async Task Sem_posts_devolve_arquivo_vazio()
    {
        var arquivo = await new MontarArquivo(new ListagemFalsa()).ExecutarAsync(CancellationToken.None);

        Assert.Equal(0, arquivo.Total);
        Assert.Empty(arquivo.Anos);
    }

    [Fact]
    public async Task Pede_no_maximo_500_posts()
    {
        var listagem = new ListagemFalsa();

        await new MontarArquivo(listagem).ExecutarAsync(CancellationToken.None);

        Assert.Equal(MontarArquivo.LimiteDePosts, listagem.LimiteRecebido);
    }

    private class ListagemFalsa(params PostResumoDto[] posts) : IListagemDePosts
    {
        public int? LimiteRecebido { get; private set; }

        public Task<IReadOnlyList<PostResumoDto>> ListarPublicadosAsync(int limite, CancellationToken ct)
        {
            LimiteRecebido = limite;
            return Task.FromResult<IReadOnlyList<PostResumoDto>>(posts);
        }

        public Task<PostResumoDto?> ObterDestaqueAsync(CancellationToken ct) =>
            Task.FromResult<PostResumoDto?>(null);
    }
}
