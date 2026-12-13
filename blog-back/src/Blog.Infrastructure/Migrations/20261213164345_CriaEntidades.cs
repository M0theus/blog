using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Blog.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261213164345_CriaEntidades : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "temas",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                nome = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                slug = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_temas", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "usuarios",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                papel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_usuarios", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "posts",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                linha_fina = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                conteudo = table.Column<string>(type: "text", nullable: false),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                destaque = table.Column<bool>(type: "boolean", nullable: false),
                criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                publicado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                autor_id = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_posts", x => x.id);
                table.ForeignKey(
                    name: "fk_posts_usuarios_autor_id",
                    column: x => x.autor_id,
                    principalTable: "usuarios",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "leituras",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                lido_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                post_id = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_leituras", x => x.id);
                table.ForeignKey(
                    name: "fk_leituras_posts_post_id",
                    column: x => x.post_id,
                    principalTable: "posts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "post_temas",
            columns: table => new
            {
                post_id = table.Column<int>(type: "integer", nullable: false),
                tema_id = table.Column<int>(type: "integer", nullable: false),
                principal = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_post_temas", x => new { x.post_id, x.tema_id });
                table.ForeignKey(
                    name: "fk_post_temas_posts_post_id",
                    column: x => x.post_id,
                    principalTable: "posts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_post_temas_temas_tema_id",
                    column: x => x.tema_id,
                    principalTable: "temas",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_leituras_post_id",
            table: "leituras",
            column: "post_id");

        migrationBuilder.CreateIndex(
            name: "ix_post_temas_post_id",
            table: "post_temas",
            column: "post_id",
            unique: true,
            filter: "principal");

        migrationBuilder.CreateIndex(
            name: "ix_post_temas_tema_id",
            table: "post_temas",
            column: "tema_id");

        migrationBuilder.CreateIndex(
            name: "ix_posts_autor_id",
            table: "posts",
            column: "autor_id");

        migrationBuilder.CreateIndex(
            name: "ix_posts_destaque",
            table: "posts",
            column: "destaque",
            unique: true,
            filter: "destaque");

        migrationBuilder.CreateIndex(
            name: "ix_posts_slug",
            table: "posts",
            column: "slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_temas_slug",
            table: "temas",
            column: "slug",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "leituras");

        migrationBuilder.DropTable(
            name: "post_temas");

        migrationBuilder.DropTable(
            name: "posts");

        migrationBuilder.DropTable(
            name: "temas");

        migrationBuilder.DropTable(
            name: "usuarios");
    }
}
