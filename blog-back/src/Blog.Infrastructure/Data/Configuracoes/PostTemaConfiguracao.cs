using Blog.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Data.Configuracoes;

public class PostTemaConfiguracao : IEntityTypeConfiguration<PostTema>
{
    public void Configure(EntityTypeBuilder<PostTema> builder)
    {
        builder.HasKey(pt => new { pt.PostId, pt.TemaId });

        // Índice parcial: cada post tem no máximo um tema principal.
        builder.HasIndex(pt => pt.PostId).IsUnique().HasFilter("principal");

        builder.HasOne(pt => pt.Post)
            .WithMany(p => p.Temas)
            .HasForeignKey(pt => pt.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um tema em uso não pode ser apagado.
        builder.HasOne(pt => pt.Tema)
            .WithMany(t => t.Posts)
            .HasForeignKey(pt => pt.TemaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
