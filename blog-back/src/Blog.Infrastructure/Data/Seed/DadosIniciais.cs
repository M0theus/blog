using Blog.Domain.Entidades;
using Blog.Domain.Enums;
using Blog.Infrastructure.Seguranca;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Data.Seed;

public static class DadosIniciais
{
    private const int TamanhoMinimoDaSenha = 12;

    public static void Aplicar(DbContext contexto, ContaDoAutor conta) =>
        AplicarAsync(contexto, conta, CancellationToken.None).GetAwaiter().GetResult();

    public static async Task AplicarAsync(DbContext contexto, ContaDoAutor conta, CancellationToken ct)
    {
        var db = (BlogDbContext)contexto;

        await SemearTemasAsync(db, ct);
        var autor = await SemearAutorAsync(db, ct);
        await AtualizarContaDoAutorAsync(db, autor, conta, ct);
        await SemearPrimeiroPostAsync(db, autor, ct);
    }

    private static async Task AtualizarContaDoAutorAsync(BlogDbContext db, Usuario autor, ContaDoAutor conta, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(conta.Email) || string.IsNullOrWhiteSpace(conta.Senha))
            return;

        if (conta.Senha.Length < TamanhoMinimoDaSenha)
            throw new InvalidOperationException(
                $"A senha do autor (Autor:Senha) precisa ter pelo menos {TamanhoMinimoDaSenha} caracteres.");

        var hasher = new HasherDeSenha();
        var email = conta.Email.Trim().ToLowerInvariant();
        var mudou = false;

        if (autor.Email != email)
        {
            autor.Email = email;
            mudou = true;
        }

        if (autor.SenhaHash is null || !hasher.Verificar(autor.SenhaHash, conta.Senha))
        {
            autor.SenhaHash = hasher.Gerar(conta.Senha);
            mudou = true;
        }

        if (mudou)
            await db.SaveChangesAsync(ct);
    }

    private static async Task SemearTemasAsync(BlogDbContext db, CancellationToken ct)
    {
        var temas = new[]
        {
            new Tema { Nome = "DevOps", Slug = "devops" },
            new Tema { Nome = "Desenvolvimento", Slug = "desenvolvimento" },
            new Tema { Nome = "Dados", Slug = "dados" },
            new Tema { Nome = "Tech", Slug = "tech" },
            new Tema { Nome = "Segurança", Slug = "seguranca" },
        };

        foreach (var tema in temas)
        {
            if (!await db.Temas.AnyAsync(t => t.Slug == tema.Slug, ct))
                db.Temas.Add(tema);
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task<Usuario> SemearAutorAsync(BlogDbContext db, CancellationToken ct)
    {
        var autor = await db.Usuarios
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync(u => u.Papel == PapelUsuario.Admin, ct);

        if (autor is not null)
            return autor;

        autor = new Usuario { Nome = "Matheus Sales", Papel = PapelUsuario.Admin };

        db.Usuarios.Add(autor);
        await db.SaveChangesAsync(ct);
        return autor;
    }

    private static async Task SemearPrimeiroPostAsync(BlogDbContext db, Usuario autor, CancellationToken ct)
    {
    
        if (await db.Posts.AnyAsync(ct))
            return;

        var temas = await db.Temas
            .Where(t => t.Slug == "devops" || t.Slug == "desenvolvimento")
            .ToListAsync(ct);

        var post = new Post
        {
            Autor = autor,
            Titulo = "Como o DQL Tech vai ao ar sozinho a cada merge",
            Slug = "como-o-dql-tech-vai-ao-ar-sozinho",
            LinhaFina = "Vercel, Render, Neon e GitHub Actions: a fundação gratuita deste blog",
            Conteudo = PrimeiroPost.Conteudo,
            Status = StatusPost.Publicado,
            Destaque = true,
            PublicadoEm = DateTime.UtcNow,
        };

        foreach (var tema in temas)
            post.Temas.Add(new PostTema { Tema = tema, Principal = tema.Slug == "devops" });

        db.Posts.Add(post);
        await db.SaveChangesAsync(ct);
    }
}
