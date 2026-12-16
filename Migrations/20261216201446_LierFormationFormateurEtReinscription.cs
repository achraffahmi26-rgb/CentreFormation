using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentreFormation.Migrations
{
    /// <inheritdoc />
    public partial class LierFormationFormateurEtReinscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Inscriptions_StagiaireId_FormationId",
                table: "Inscriptions");

            migrationBuilder.AddColumn<int>(
                name: "FormateurId",
                table: "Formations",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_StagiaireId_FormationId",
                table: "Inscriptions",
                columns: new[] { "StagiaireId", "FormationId" },
                unique: true,
                filter: "\"Statut\" <> 'Annulée'");

            migrationBuilder.CreateIndex(
                name: "IX_Formations_FormateurId",
                table: "Formations",
                column: "FormateurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Formations_Personnes_FormateurId",
                table: "Formations",
                column: "FormateurId",
                principalTable: "Personnes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Formations_Personnes_FormateurId",
                table: "Formations");

            migrationBuilder.DropIndex(
                name: "IX_Inscriptions_StagiaireId_FormationId",
                table: "Inscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Formations_FormateurId",
                table: "Formations");

            migrationBuilder.DropColumn(
                name: "FormateurId",
                table: "Formations");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_StagiaireId_FormationId",
                table: "Inscriptions",
                columns: new[] { "StagiaireId", "FormationId" },
                unique: true);
        }
    }
}
