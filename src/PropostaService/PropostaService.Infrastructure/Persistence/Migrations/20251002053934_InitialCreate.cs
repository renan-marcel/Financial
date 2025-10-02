using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropostaService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "propostas",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome_cliente = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, comment: "Nome completo do cliente da proposta"),
                    documento_cliente = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, comment: "Documento do cliente (CPF/CNPJ)"),
                    valor_seguro = table.Column<decimal>(type: "numeric(15,2)", precision: 15, scale: 2, nullable: false, comment: "Valor do seguro proposto"),
                    status = table.Column<int>(type: "integer", nullable: false, comment: "Status atual da proposta: 0=EmAnalise, 1=Aprovada, 2=Rejeitada"),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataCriacao = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_propostas", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_propostas_documento_cliente",
                schema: "public",
                table: "propostas",
                column: "documento_cliente");

            migrationBuilder.CreateIndex(
                name: "ix_propostas_documento_status",
                schema: "public",
                table: "propostas",
                columns: new[] { "documento_cliente", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_propostas_status",
                schema: "public",
                table: "propostas",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "propostas",
                schema: "public");
        }
    }
}
