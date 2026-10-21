using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class ModuloAtencionClinica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evoluciones",
                columns: table => new
                {
                    EvolucionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sintomas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Diagnostico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TurnoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evoluciones", x => x.EvolucionId);
                    table.ForeignKey(
                        name: "FK_Evoluciones_Turnos_TurnoId",
                        column: x => x.TurnoId,
                        principalTable: "Turnos",
                        principalColumn: "TurnoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Certificados",
                columns: table => new
                {
                    CertificadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiasReposo = table.Column<int>(type: "int", nullable: false),
                    Diagnostico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EvolucionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certificados", x => x.CertificadoId);
                    table.ForeignKey(
                        name: "FK_Certificados_Evoluciones_EvolucionId",
                        column: x => x.EvolucionId,
                        principalTable: "Evoluciones",
                        principalColumn: "EvolucionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    RecetaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Prescripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EvolucionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetas", x => x.RecetaId);
                    table.ForeignKey(
                        name: "FK_Recetas_Evoluciones_EvolucionId",
                        column: x => x.EvolucionId,
                        principalTable: "Evoluciones",
                        principalColumn: "EvolucionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Certificados_EvolucionId",
                table: "Certificados",
                column: "EvolucionId");

            migrationBuilder.CreateIndex(
                name: "IX_Evoluciones_TurnoId",
                table: "Evoluciones",
                column: "TurnoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_EvolucionId",
                table: "Recetas",
                column: "EvolucionId");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GRUPOS_ACCIONES_Acciones_AccionId",
                table: "GRUPOS_ACCIONES");

            migrationBuilder.DropForeignKey(
                name: "FK_GRUPOS_GRUPOS_Grupos_GrupoHijoId",
                table: "GRUPOS_GRUPOS");

            migrationBuilder.DropForeignKey(
                name: "FK_GRUPOS_GRUPOS_Grupos_GrupoPadreId",
                table: "GRUPOS_GRUPOS");

            migrationBuilder.DropForeignKey(
                name: "FK_MEDICOS_ESPECIALIDADES_Especialidades_EspecialidadId",
                table: "MEDICOS_ESPECIALIDADES");

            migrationBuilder.DropForeignKey(
                name: "FK_MEDICOS_ESPECIALIDADES_Personas_PersonaId",
                table: "MEDICOS_ESPECIALIDADES");

            migrationBuilder.DropForeignKey(
                name: "FK_USUARIOS_ACCIONES_Acciones_AccionId",
                table: "USUARIOS_ACCIONES");

            migrationBuilder.DropForeignKey(
                name: "FK_USUARIOS_GRUPOS_Grupos_GrupoId",
                table: "USUARIOS_GRUPOS");

            migrationBuilder.DropForeignKey(
                name: "FK_USUARIOS_GRUPOS_Usuarios_UsuarioId",
                table: "USUARIOS_GRUPOS");

            migrationBuilder.DropTable(
                name: "Certificados");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropTable(
                name: "Evoluciones");

            migrationBuilder.RenameColumn(
                name: "UsuarioId",
                table: "USUARIOS_GRUPOS",
                newName: "UsuariosUsuarioId");

            migrationBuilder.RenameColumn(
                name: "GrupoId",
                table: "USUARIOS_GRUPOS",
                newName: "GruposGrupoId");

            migrationBuilder.RenameIndex(
                name: "IX_USUARIOS_GRUPOS_UsuarioId",
                table: "USUARIOS_GRUPOS",
                newName: "IX_USUARIOS_GRUPOS_UsuariosUsuarioId");

            migrationBuilder.RenameColumn(
                name: "AccionId",
                table: "USUARIOS_ACCIONES",
                newName: "AccionesAccionId");

            migrationBuilder.RenameColumn(
                name: "PersonaId",
                table: "MEDICOS_ESPECIALIDADES",
                newName: "MedicosPersonaId");

            migrationBuilder.RenameColumn(
                name: "EspecialidadId",
                table: "MEDICOS_ESPECIALIDADES",
                newName: "EspecialidadesEspecialidadId");

            migrationBuilder.RenameIndex(
                name: "IX_MEDICOS_ESPECIALIDADES_PersonaId",
                table: "MEDICOS_ESPECIALIDADES",
                newName: "IX_MEDICOS_ESPECIALIDADES_MedicosPersonaId");

            migrationBuilder.RenameColumn(
                name: "GrupoPadreId",
                table: "GRUPOS_GRUPOS",
                newName: "SubgruposGrupoId");

            migrationBuilder.RenameColumn(
                name: "GrupoHijoId",
                table: "GRUPOS_GRUPOS",
                newName: "GrupoId");

            migrationBuilder.RenameIndex(
                name: "IX_GRUPOS_GRUPOS_GrupoPadreId",
                table: "GRUPOS_GRUPOS",
                newName: "IX_GRUPOS_GRUPOS_SubgruposGrupoId");

            migrationBuilder.RenameColumn(
                name: "AccionId",
                table: "GRUPOS_ACCIONES",
                newName: "AccionesAccionId");

            migrationBuilder.AddForeignKey(
                name: "FK_GRUPOS_ACCIONES_Acciones_AccionesAccionId",
                table: "GRUPOS_ACCIONES",
                column: "AccionesAccionId",
                principalTable: "Acciones",
                principalColumn: "AccionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GRUPOS_GRUPOS_Grupos_GrupoId",
                table: "GRUPOS_GRUPOS",
                column: "GrupoId",
                principalTable: "Grupos",
                principalColumn: "GrupoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GRUPOS_GRUPOS_Grupos_SubgruposGrupoId",
                table: "GRUPOS_GRUPOS",
                column: "SubgruposGrupoId",
                principalTable: "Grupos",
                principalColumn: "GrupoId");

            migrationBuilder.AddForeignKey(
                name: "FK_MEDICOS_ESPECIALIDADES_Especialidades_EspecialidadesEspecialidadId",
                table: "MEDICOS_ESPECIALIDADES",
                column: "EspecialidadesEspecialidadId",
                principalTable: "Especialidades",
                principalColumn: "EspecialidadId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MEDICOS_ESPECIALIDADES_Personas_MedicosPersonaId",
                table: "MEDICOS_ESPECIALIDADES",
                column: "MedicosPersonaId",
                principalTable: "Personas",
                principalColumn: "PersonaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIOS_ACCIONES_Acciones_AccionesAccionId",
                table: "USUARIOS_ACCIONES",
                column: "AccionesAccionId",
                principalTable: "Acciones",
                principalColumn: "AccionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIOS_GRUPOS_Grupos_GruposGrupoId",
                table: "USUARIOS_GRUPOS",
                column: "GruposGrupoId",
                principalTable: "Grupos",
                principalColumn: "GrupoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIOS_GRUPOS_Usuarios_UsuariosUsuarioId",
                table: "USUARIOS_GRUPOS",
                column: "UsuariosUsuarioId",
                principalTable: "Usuarios",
                principalColumn: "UsuarioId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
