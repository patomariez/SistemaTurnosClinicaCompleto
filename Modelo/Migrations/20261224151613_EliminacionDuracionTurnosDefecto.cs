using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class EliminacionDuracionTurnosDefecto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DuracionTurnoPorDefectoMinutos",
                table: "Configuraciones_Clinica");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DuracionTurnoPorDefectoMinutos",
                table: "Configuraciones_Clinica",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Configuraciones_Clinica",
                keyColumn: "ConfiguracionClinicaId",
                keyValue: 1,
                column: "DuracionTurnoPorDefectoMinutos",
                value: 15);
        }
    }
}
