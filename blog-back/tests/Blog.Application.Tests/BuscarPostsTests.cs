using Blog.Application.Busca;
using Blog.Application.Posts;

namespace Blog.Application.Tests;

public class BuscarPostsTests
{
    [Fact]
    public async Task Palavras_chegam_sem_acento_em_minusculas_e_sem_repeticao()
    {
        var busca = new BuscaFalsa();

        await new BuscarPosts(busca).ExecutarAsync("  Publicação   DOCKER docker ", null, CancellationToken.None);

        Assert.Equal(new[] { "publicacao", "docker" }, busca.PalavrasRecebidas);
    }

    [Fact]
    public async Task Sem_texto_e_sem_tema_busca_os_mais_recentes()
    {
        var busca = new BuscaFalsa();

        await new BuscarPosts(busca).ExecutarAsync(null, null, CancellationToken.None);

        Assert.Empty(busca.PalavrasRecebidas!);
        Assert.Null(busca.TemaRecebido);
        Assert.Equal(BuscarPosts.LimiteDeResultados, busca.LimiteRecebido);
    }

    [Fact]
    public async Task Texto_enorme_e_cortado_e_usa_no_maximo_5_palavras()
    {
        var busca = new BuscaFalsa();
        var texto = string.Join(' ', Enumerable.Range(1, 40).Select(n => $"p{n}"));

        await new BuscarPosts(busca).ExecutarAsync(texto, null, CancellationToken.None);

        Assert.Equal(NormalizadorDeBusca.MaximoDePalavras, busca.PalavrasRecebidas!.Count);
    }

    [Fact]
    public async Task Tema_e_normalizado()
    {
        var busca = new BuscaFalsa();

        await new BuscarPosts(busca).ExecutarAsync("docker", "  DevOps ", CancellationToken.None);

        Assert.Equal("devops", busca.TemaRecebido);
    }

    [Theory]
    [InlineData("'; DROP TABLE posts; --")]
    [InlineData("dev ops")]
    [InlineData("../temas")]
    public async Task Tema_com_formato_invalido_nao_vai_ao_banco(string tema)
    {
        var busca = new BuscaFalsa();

        var resultado = await new BuscarPosts(busca).ExecutarAsync("docker", tema, CancellationToken.None);

        Assert.False(busca.FoiChamada);
        Assert.Equal(0, resultado.Total);
        Assert.Empty(resultado.Posts);
    }

    [Fact]
    public async Task Caracteres_especiais_chegam_como_texto_comum()
    {
        var busca = new BuscaFalsa();

        await new BuscarPosts(busca).ExecutarAsync("100% '; DROP", null, CancellationToken.None);

        Assert.Equal(new[] { "100%", "';", "drop" }, busca.PalavrasRecebidas);
    }

    private class BuscaFalsa : IBuscaDePosts
    {
        public bool FoiChamada { get; private set; }
        public IReadOnlyList<string>? PalavrasRecebidas { get; private set; }
        public string? TemaRecebido { get; private set; }
        public int LimiteRecebido { get; private set; }

        public Task<ResultadoDaBuscaDto> BuscarAsync(
            IReadOnlyList<string> palavras, string? tema, int limite, CancellationToken ct)
        {
            FoiChamada = true;
            PalavrasRecebidas = palavras;
            TemaRecebido = tema;
            LimiteRecebido = limite;
            return Task.FromResult(new ResultadoDaBuscaDto(0, Array.Empty<PostResumoDto>()));
        }
    }
}
