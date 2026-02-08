using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GerenciadorDeVendas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImplementedCategoriaEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CATEGORIA",
                table: "PRODUTO",
                newName: "CATEGORIA_ID");

            migrationBuilder.AlterColumn<string>(
                name: "NOME",
                table: "PRODUTO",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "CATEGORIA",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NOME = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CATEGORIA", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PRODUTO_CATEGORIA_ID",
                table: "PRODUTO",
                column: "CATEGORIA_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_PRODUTO_CATEGORIA_CATEGORIA_ID",
                table: "PRODUTO",
                column: "CATEGORIA_ID",
                principalTable: "CATEGORIA",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PRODUTO_CATEGORIA_CATEGORIA_ID",
                table: "PRODUTO");

            migrationBuilder.DropTable(
                name: "CATEGORIA");

            migrationBuilder.DropIndex(
                name: "IX_PRODUTO_CATEGORIA_ID",
                table: "PRODUTO");

            migrationBuilder.RenameColumn(
                name: "CATEGORIA_ID",
                table: "PRODUTO",
                newName: "CATEGORIA");

            migrationBuilder.AlterColumn<string>(
                name: "NOME",
                table: "PRODUTO",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }
    }
}
