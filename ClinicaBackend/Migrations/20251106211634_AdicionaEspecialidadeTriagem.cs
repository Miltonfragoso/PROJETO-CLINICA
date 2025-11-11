using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicaBackend.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaEspecialidadeTriagem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Triagens_PacienteId",
                table: "Triagens",
                column: "PacienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Triagens_Pacientes_PacienteId",
                table: "Triagens",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Triagens_Pacientes_PacienteId",
                table: "Triagens");

            migrationBuilder.DropIndex(
                name: "IX_Triagens_PacienteId",
                table: "Triagens");
        }
    }
}
