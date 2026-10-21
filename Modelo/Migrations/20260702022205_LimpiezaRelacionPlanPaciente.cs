using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class LimpiezaRelacionPlanPaciente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Planes_PlanId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PlanId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "Personas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlanId",
                table: "Personas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PlanId",
                table: "Personas",
                column: "PlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Planes_PlanId",
                table: "Personas",
                column: "PlanId",
                principalTable: "Planes",
                principalColumn: "PlanId");
        }
    }
}
