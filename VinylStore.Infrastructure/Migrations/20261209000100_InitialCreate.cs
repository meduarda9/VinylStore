using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VinylStore.Infrastructure.Data;

#nullable disable

namespace VinylStore.Infrastructure.Migrations;

[DbContext(typeof(VinylStoreDbContext))]
[Migration("20261209000100_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GenerosMusicais",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_GenerosMusicais", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Discos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Titulo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Artista = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Preco = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                QuantidadeEstoque = table.Column<int>(type: "integer", nullable: false),
                GeneroMusicalId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Discos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Discos_GenerosMusicais_GeneroMusicalId",
                    column: x => x.GeneroMusicalId,
                    principalTable: "GenerosMusicais",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "IX_Discos_GeneroMusicalId", table: "Discos", column: "GeneroMusicalId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Discos");
        migrationBuilder.DropTable(name: "GenerosMusicais");
    }
}
