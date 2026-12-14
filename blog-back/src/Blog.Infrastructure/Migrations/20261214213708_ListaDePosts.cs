using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blog.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261214213708_ListaDePosts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "tempo_leitura_min",
            table: "posts",
            type: "integer",
            nullable: false,
            computedColumnSql: "greatest(1, round(array_length(regexp_split_to_array(btrim(conteudo, E' \\n\\r\\t'), '\\s+'), 1) / 200.0))::integer",
            stored: true);

        migrationBuilder.CreateIndex(
            name: "ix_posts_status_publicado_em",
            table: "posts",
            columns: new[] { "status", "publicado_em" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_posts_status_publicado_em",
            table: "posts");

        migrationBuilder.DropColumn(
            name: "tempo_leitura_min",
            table: "posts");
    }
}
