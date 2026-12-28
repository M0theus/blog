using Blog.Application.Editor;
using Blog.Domain.Entidades;

namespace Blog.Application.Tests;

public class EditorFalso : IEditorDePosts
{
    public const int TemaValido = 1;
    public const int OutroTemaValido = 2;

    public List<Post> Posts { get; } = [];
    public List<string> SlugsUsados { get; } = [];
    public bool Salvou { get; private set; }
    public bool Destacou { get; private set; }
    public bool Removeu { get; private set; }

    public EditorFalso(params string[] slugsUsados) => SlugsUsados.AddRange(slugsUsados);

    public Task<bool> TemaExisteAsync(int temaId, CancellationToken ct) =>
        Task.FromResult(temaId is TemaValido or OutroTemaValido);

    public Task<bool> SlugEmUsoAsync(string slug, int? ignorarPostId, CancellationToken ct) =>
        Task.FromResult(
            SlugsUsados.Contains(slug) ||
            Posts.Any(p => p.Slug == slug && p.Id != ignorarPostId));

    public Task AdicionarAsync(Post post, CancellationToken ct)
    {
        post.Id = Posts.Count + 42;
        Posts.Add(post);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TemaDoEditorDto>> ListarTemasAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<TemaDoEditorDto>>([]);

    public Task<Post?> ObterAsync(int id, CancellationToken ct) =>
        Task.FromResult(Posts.FirstOrDefault(p => p.Id == id));

    public Task SalvarAsync(CancellationToken ct)
    {
        Salvou = true;
        return Task.CompletedTask;
    }

    public Task DestacarAsync(Post post, CancellationToken ct)
    {
        foreach (var outro in Posts)
            outro.Destaque = false;

        post.Destaque = true;
        Destacou = true;
        return Task.CompletedTask;
    }

    public Task RemoverAsync(Post post, CancellationToken ct)
    {
        Posts.Remove(post);
        Removeu = true;
        return Task.CompletedTask;
    }

    public static Post Rascunho(int id, int autorId, string titulo = "Titulo antigo")
    {
        var post = new Post
        {
            Id = id,
            AutorId = autorId,
            Autor = new Usuario { Id = autorId, Nome = "Autora" },
            Titulo = titulo,
            Slug = GeradorDeSlug.Gerar(titulo),
            LinhaFina = "Linha antiga",
            Conteudo = "texto antigo",
            AtualizadoEm = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        };
        post.Temas.Add(new PostTema { PostId = id, TemaId = TemaValido, Principal = true });
        return post;
    }
}
