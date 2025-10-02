using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContratacaoService.Infrastructure.Persistence.Migrations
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
                name: "propostas_contrataveis",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    proposta_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "ID da proposta aprovada disponível para contratação")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_propostas_contrataveis", x => x.id);
                    table.UniqueConstraint("AK_propostas_contrataveis_proposta_id", x => x.proposta_id);
                });

            migrationBuilder.CreateTable(
                name: "contratacoes",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    proposta_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "ID da proposta que foi contratada"),
                    data_contratacao = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false, comment: "Data e hora da contratação com timezone UTC")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contratacoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_contratacoes_propostas_contrataveis",
                        column: x => x.proposta_id,
                        principalSchema: "public",
                        principalTable: "propostas_contrataveis",
                        principalColumn: "proposta_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_contratacoes_data_contratacao",
                schema: "public",
                table: "contratacoes",
                column: "data_contratacao");

            migrationBuilder.CreateIndex(
                name: "ix_contratacoes_proposta_id_unique",
                schema: "public",
                table: "contratacoes",
                column: "proposta_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_propostas_contrataveis_proposta_id_unique",
                schema: "public",
                table: "propostas_contrataveis",
                column: "proposta_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contratacoes",
                schema: "public");

            migrationBuilder.DropTable(
                name: "propostas_contrataveis",
                schema: "public");
        }
    }
}
