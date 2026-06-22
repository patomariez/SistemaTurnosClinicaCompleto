using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class VincularEstadoTurno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "Contraseña",
                value: "$2a$11$fw9DlixrUcMSroIRNPstnOAZAFr1gdH2EVzf0C5Qao/E3O1IG0DHa");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_EstadoTurnoId",
                table: "Turnos",
                column: "EstadoTurnoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_Estados_Turno_EstadoTurnoId",
                table: "Turnos",
                column: "EstadoTurnoId",
                principalTable: "Estados_Turno",
                principalColumn: "EstadoTurnoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_Estados_Turno_EstadoTurnoId",
                table: "Turnos");

            migrationBuilder.DropIndex(
                name: "IX_Turnos_EstadoTurnoId",
                table: "Turnos");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "Contraseña",
                value: "$2a$11$9fCZcdp7DZ1XiuRaJFYOI.GJpFObdFIYHRAAV5sSYOYc81Cy8w3hG");
        }
    }
}
