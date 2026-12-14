using Blog.Application.Posts;
using Blog.Domain.Entidades;
using Blog.Domain.Enums;

namespace Blog.Application.Tests;

public class ObterPostPorSlugTests
{
    private const string Slug = "meu-post";

    [Fact]
    public async Task Post_publicado_e_devolvido_com_autor_e_temas()
    {
        var casoDeUso = new ObterPostPorSlug(new RepositorioFalso(CriarPost(StatusPost.Publicado)));

        var resultado = await casoDeUso.ExecutarAsync(Slug, CancellationToken.None);

        Assert.NotNull(resultado);
        Assert.Equal("Meu post", resultado.Titulo);
        Assert.Equal("Matheus Sales", resultado.Autor.Nome);
        Assert.Equal("devops", resultado.TemaPrincipal?.Slug);
        Assert.Equal(["desenvolvimento", "devops"], resultado.Temas.Select(t => t.Slug));
    }

    [Fact]
    public async Task Rascunho_nao_aparece()
    {
        var casoDeUso = new ObterPostPorSlug(new RepositorioFalso(CriarPost(StatusPost.Rascunho)));

        var resultado = await casoDeUso.ExecutarAsync(Slug, CancellationToken.None);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task Slug_inexistente_devolve_nulo()
    {
        var casoDeUso = new ObterPostPorSlug(new RepositorioFalso(CriarPost(StatusPost.Publicado)));

        var resultado = await casoDeUso.ExecutarAsync("outro-slug", CancellationToken.None);

        Assert.Null(resultado);
    }

    private static Post CriarPost(StatusPost status)
    {
        var devops = new Tema { Id = 1, Nome = "DevOps", Slug = "devops" };
        var desenvolvimento = new Tema { Id = 2, Nome = "Desenvolvimento", Slug = "desenvolvimento" };

        var post = new Post
        {
            Titulo = "Meu post",
            Slug = Slug,
            LinhaFina = "Linha fina",
            Conteudo = "Texto",
            Status = status,
            PublicadoEm = status == StatusPost.Publicado ? DateTime.UtcNow : null,
            Autor = new Usuario { Nome = "Matheus Sales" },
        };
        post.Temas.Add(new PostTema { Tema = devops, Principal = true });
        post.Temas.Add(new PostTema { Tema = desenvolvimento });

        return post;
    }

    private class RepositorioFalso(Post post) : IPostRepositorio
    {
        public Task<Post?> ObterPorSlugAsync(string slug, CancellationToken ct) =>
            Task.FromResult(post.Slug == slug ? post : null);
    }
}
