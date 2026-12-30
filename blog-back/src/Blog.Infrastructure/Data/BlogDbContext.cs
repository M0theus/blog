using Blog.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Data;

public class BlogDbContext(DbContextOptions<BlogDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Tema> Temas => Set<Tema>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<PostTema> PostTemas => Set<PostTema>();
    public DbSet<Leitura> Leituras => Set<Leitura>();

    public static string SemAcento(string texto) =>
        throw new NotSupportedException("Use apenas dentro de consultas do EF Core.");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("unaccent");

        modelBuilder.HasDbFunction(typeof(BlogDbContext).GetMethod(nameof(SemAcento))!)
            .HasName("unaccent")
            .HasSchema("public");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BlogDbContext).Assembly);
    }
}
