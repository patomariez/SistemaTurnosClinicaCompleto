using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class ABMTiposMovimiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoMovimiento",
                table: "Bitacoras_Sesiones");

            migrationBuilder.DropColumn(
                name: "TipoMovimientoAuditoria",
                table: "Auditorias_Turnos");

            migrationBuilder.AddColumn<int>(
                name: "TipoMovimientoId",
                table: "Bitacoras_Sesiones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TipoMovimientoId",
                table: "Auditorias_Turnos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Tipos_Movimiento",
                columns: table => new
                {
                    TipoMovimientoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tipos_Movimiento", x => x.TipoMovimientoId);
                });

            migrationBuilder.InsertData(
                table: "Tipos_Movimiento",
                columns: new[] { "TipoMovimientoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "ALTA" },
                    { 2, "BAJA" },
                    { 3, "MODIFICACION" },
                    { 4, "LOGIN" },
                    { 5, "LOGOUT" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bitacoras_Sesiones_TipoMovimientoId",
                table: "Bitacoras_Sesiones",
                column: "TipoMovimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_TipoMovimientoId",
                table: "Auditorias_Turnos",
                column: "TipoMovimientoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditorias_Turnos_Tipos_Movimiento_TipoMovimientoId",
                table: "Auditorias_Turnos",
                column: "TipoMovimientoId",
                principalTable: "Tipos_Movimiento",
                principalColumn: "TipoMovimientoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bitacoras_Sesiones_Tipos_Movimiento_TipoMovimientoId",
                table: "Bitacoras_Sesiones",
                column: "TipoMovimientoId",
                principalTable: "Tipos_Movimiento",
                principalColumn: "TipoMovimientoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditorias_Turnos_Tipos_Movimiento_TipoMovimientoId",
                table: "Auditorias_Turnos");

            migrationBuilder.DropForeignKey(
                name: "FK_Bitacoras_Sesiones_Tipos_Movimiento_TipoMovimientoId",
                table: "Bitacoras_Sesiones");

            migrationBuilder.DropTable(
                name: "Tipos_Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Bitacoras_Sesiones_TipoMovimientoId",
                table: "Bitacoras_Sesiones");

            migrationBuilder.DropIndex(
                name: "IX_Auditorias_Turnos_TipoMovimientoId",
                table: "Auditorias_Turnos");

            migrationBuilder.DropColumn(
                name: "TipoMovimientoId",
                table: "Bitacoras_Sesiones");

            migrationBuilder.DropColumn(
                name: "TipoMovimientoId",
                table: "Auditorias_Turnos");

            migrationBuilder.AddColumn<string>(
                name: "TipoMovimiento",
                table: "Bitacoras_Sesiones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoMovimientoAuditoria",
                table: "Auditorias_Turnos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
