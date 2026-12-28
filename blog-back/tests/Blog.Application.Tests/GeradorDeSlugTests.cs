using Blog.Application.Editor;

namespace Blog.Application.Tests;

public class GeradorDeSlugTests
{
    [Theory]
    [InlineData("Como o Docker funciona?", "como-o-docker-funciona")]
    [InlineData("Índices no PostgreSQL: sem mistério", "indices-no-postgresql-sem-misterio")]
    [InlineData("  .NET   11 — o que mudou  ", "net-11-o-que-mudou")]
    [InlineData("Ação, Coração & Pão", "acao-coracao-pao")]
    public void Gera_slug_limpo(string titulo, string esperado)
    {
        Assert.Equal(esperado, GeradorDeSlug.Gerar(titulo));
    }

    [Fact]
    public void Titulo_so_com_simbolos_vira_post()
    {
        Assert.Equal("post", GeradorDeSlug.Gerar("???"));
    }

    [Fact]
    public void Titulo_enorme_e_cortado_sem_hifen_no_fim()
    {
        var slug = GeradorDeSlug.Gerar(string.Join(' ', Enumerable.Repeat("palavra", 60)));

        Assert.True(slug.Length <= GeradorDeSlug.TamanhoMaximo);
        Assert.False(slug.EndsWith('-'));
    }

    [Fact]
    public void Slug_maximo_com_sufixo_cabe_na_coluna()
    {
        var slug = GeradorDeSlug.Gerar(new string('a', 500));

        Assert.True($"{slug}-999".Length <= 200);
    }
}
