using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blog.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261217033908_ContaDoAutor : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "email",
            table: "usuarios",
            type: "character varying(254)",
            maxLength: 254,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "senha_hash",
            table: "usuarios",
            type: "character varying(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_usuarios_email",
            table: "usuarios",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_usuarios_email",
            table: "usuarios");

        migrationBuilder.DropColumn(
            name: "email",
            table: "usuarios");

        migrationBuilder.DropColumn(
            name: "senha_hash",
            table: "usuarios");
    }
}
