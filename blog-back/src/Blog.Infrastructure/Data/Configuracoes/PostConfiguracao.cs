using Blog.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Data.Configuracoes;

public class PostConfiguracao : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.Property(p => p.Titulo).HasMaxLength(200);
        builder.Property(p => p.Slug).HasMaxLength(200);
        builder.Property(p => p.LinhaFina).HasMaxLength(300);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.CriadoEm).HasDefaultValueSql("now()");

        builder.HasIndex(p => p.Slug).IsUnique();

        // Índice parcial: só olha as linhas com destaque = true, então no máximo uma pode existir.
        builder.HasIndex(p => p.Destaque).IsUnique().HasFilter("destaque");

        // Apagar um usuário não pode apagar os posts dele.
        builder.HasOne(p => p.Autor)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.AutorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
