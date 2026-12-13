using Blog.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Data.Configuracoes;

public class LeituraConfiguracao : IEntityTypeConfiguration<Leitura>
{
    public void Configure(EntityTypeBuilder<Leitura> builder)
    {
        builder.Property(l => l.LidoEm).HasDefaultValueSql("now()");

        builder.HasOne(l => l.Post)
            .WithMany(p => p.Leituras)
            .HasForeignKey(l => l.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
