using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class RefactorizacionEstados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empresas_Estados_EstadoId",
                table: "Empresas");

            migrationBuilder.DropForeignKey(
                name: "FK_Especialidades_Estados_EstadoId",
                table: "Especialidades");

            migrationBuilder.DropForeignKey(
                name: "FK_Grupos_Estados_EstadoId",
                table: "Grupos");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Planes_PlanObraSocialId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Planes_Empresas_EmpresaId",
                table: "Planes");

            migrationBuilder.DropForeignKey(
                name: "FK_Planes_Estados_EstadoId",
                table: "Planes");

            migrationBuilder.DropForeignKey(
                name: "FK_Tipos_Sangre_Estados_EstadoId",
                table: "Tipos_Sangre");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Estados_EstadoId",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "Estados");

            migrationBuilder.DropIndex(
                name: "IX_Tipos_Sangre_EstadoId",
                table: "Tipos_Sangre");

            migrationBuilder.DropIndex(
                name: "IX_Planes_EstadoId",
                table: "Planes");

            migrationBuilder.DropIndex(
                name: "IX_Empresas_EstadoId",
                table: "Empresas");

            migrationBuilder.DropColumn(
                name: "EstadoId",
                table: "Tipos_Sangre");

            migrationBuilder.DropColumn(
                name: "EstadoId",
                table: "Planes");

            migrationBuilder.DropColumn(
                name: "EstadoId",
                table: "Empresas");

            migrationBuilder.RenameColumn(
                name: "EstadoId",
                table: "Usuarios",
                newName: "EstadoUsuarioId");

            migrationBuilder.RenameIndex(
                name: "IX_Usuarios_EstadoId",
                table: "Usuarios",
                newName: "IX_Usuarios_EstadoUsuarioId");

            migrationBuilder.RenameColumn(
                name: "EstadoId",
                table: "Grupos",
                newName: "EstadoGrupoId");

            migrationBuilder.RenameIndex(
                name: "IX_Grupos_EstadoId",
                table: "Grupos",
                newName: "IX_Grupos_EstadoGrupoId");

            migrationBuilder.RenameColumn(
                name: "EstadoId",
                table: "Especialidades",
                newName: "EstadoEspecialidadId");

            migrationBuilder.RenameIndex(
                name: "IX_Especialidades_EstadoId",
                table: "Especialidades",
                newName: "IX_Especialidades_EstadoEspecialidadId");

            migrationBuilder.AddColumn<int>(
                name: "PlanId",
                table: "Personas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Estados_Especialidad",
                columns: table => new
                {
                    EstadoEspecialidadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados_Especialidad", x => x.EstadoEspecialidadId);
                });

            migrationBuilder.CreateTable(
                name: "Estados_Grupo",
                columns: table => new
                {
                    EstadoGrupoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados_Grupo", x => x.EstadoGrupoId);
                });

            migrationBuilder.CreateTable(
                name: "Estados_Usuario",
                columns: table => new
                {
                    EstadoUsuarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados_Usuario", x => x.EstadoUsuarioId);
                });

            migrationBuilder.InsertData(
                table: "Estados_Especialidad",
                columns: new[] { "EstadoEspecialidadId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Inactivo" }
                });

            migrationBuilder.InsertData(
                table: "Estados_Grupo",
                columns: new[] { "EstadoGrupoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Inactivo" }
                });

            migrationBuilder.InsertData(
                table: "Estados_Usuario",
                columns: new[] { "EstadoUsuarioId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Inactivo" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PlanId",
                table: "Personas",
                column: "PlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Especialidades_Estados_Especialidad_EstadoEspecialidadId",
                table: "Especialidades",
                column: "EstadoEspecialidadId",
                principalTable: "Estados_Especialidad",
                principalColumn: "EstadoEspecialidadId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupos_Estados_Grupo_EstadoGrupoId",
                table: "Grupos",
                column: "EstadoGrupoId",
                principalTable: "Estados_Grupo",
                principalColumn: "EstadoGrupoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Planes_PlanId",
                table: "Personas",
                column: "PlanId",
                principalTable: "Planes",
                principalColumn: "PlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Planes_PlanObraSocialId",
                table: "Personas",
                column: "PlanObraSocialId",
                principalTable: "Planes",
                principalColumn: "PlanId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Planes_Empresas_EmpresaId",
                table: "Planes",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "EmpresaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Estados_Usuario_EstadoUsuarioId",
                table: "Usuarios",
                column: "EstadoUsuarioId",
                principalTable: "Estados_Usuario",
                principalColumn: "EstadoUsuarioId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Especialidades_Estados_Especialidad_EstadoEspecialidadId",
                table: "Especialidades");

            migrationBuilder.DropForeignKey(
                name: "FK_Grupos_Estados_Grupo_EstadoGrupoId",
                table: "Grupos");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Planes_PlanId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Planes_PlanObraSocialId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Planes_Empresas_EmpresaId",
                table: "Planes");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Estados_Usuario_EstadoUsuarioId",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "Estados_Especialidad");

            migrationBuilder.DropTable(
                name: "Estados_Grupo");

            migrationBuilder.DropTable(
                name: "Estados_Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Personas_PlanId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "Personas");

            migrationBuilder.RenameColumn(
                name: "EstadoUsuarioId",
                table: "Usuarios",
                newName: "EstadoId");

            migrationBuilder.RenameIndex(
                name: "IX_Usuarios_EstadoUsuarioId",
                table: "Usuarios",
                newName: "IX_Usuarios_EstadoId");

            migrationBuilder.RenameColumn(
                name: "EstadoGrupoId",
                table: "Grupos",
                newName: "EstadoId");

            migrationBuilder.RenameIndex(
                name: "IX_Grupos_EstadoGrupoId",
                table: "Grupos",
                newName: "IX_Grupos_EstadoId");

            migrationBuilder.RenameColumn(
                name: "EstadoEspecialidadId",
                table: "Especialidades",
                newName: "EstadoId");

            migrationBuilder.RenameIndex(
                name: "IX_Especialidades_EstadoEspecialidadId",
                table: "Especialidades",
                newName: "IX_Especialidades_EstadoId");

            migrationBuilder.AddColumn<int>(
                name: "EstadoId",
                table: "Tipos_Sangre",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstadoId",
                table: "Planes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstadoId",
                table: "Empresas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Estados",
                columns: table => new
                {
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados", x => x.EstadoId);
                });

            migrationBuilder.InsertData(
                table: "Estados",
                columns: new[] { "EstadoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Inactivo" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tipos_Sangre_EstadoId",
                table: "Tipos_Sangre",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Planes_EstadoId",
                table: "Planes",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Empresas_EstadoId",
                table: "Empresas",
                column: "EstadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Empresas_Estados_EstadoId",
                table: "Empresas",
                column: "EstadoId",
                principalTable: "Estados",
                principalColumn: "EstadoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Especialidades_Estados_EstadoId",
                table: "Especialidades",
                column: "EstadoId",
                principalTable: "Estados",
                principalColumn: "EstadoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupos_Estados_EstadoId",
                table: "Grupos",
                column: "EstadoId",
                principalTable: "Estados",
                principalColumn: "EstadoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Planes_PlanObraSocialId",
                table: "Personas",
                column: "PlanObraSocialId",
                principalTable: "Planes",
                principalColumn: "PlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Planes_Empresas_EmpresaId",
                table: "Planes",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "EmpresaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Planes_Estados_EstadoId",
                table: "Planes",
                column: "EstadoId",
                principalTable: "Estados",
                principalColumn: "EstadoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tipos_Sangre_Estados_EstadoId",
                table: "Tipos_Sangre",
                column: "EstadoId",
                principalTable: "Estados",
                principalColumn: "EstadoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Estados_EstadoId",
                table: "Usuarios",
                column: "EstadoId",
                principalTable: "Estados",
                principalColumn: "EstadoId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
