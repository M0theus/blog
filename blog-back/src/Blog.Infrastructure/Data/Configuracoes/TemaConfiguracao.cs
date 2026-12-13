using Blog.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Data.Configuracoes;

public class TemaConfiguracao : IEntityTypeConfiguration<Tema>
{
    public void Configure(EntityTypeBuilder<Tema> builder)
    {
        builder.Property(t => t.Nome).HasMaxLength(50);
        builder.Property(t => t.Slug).HasMaxLength(50);

        builder.HasIndex(t => t.Slug).IsUnique();
    }
}
