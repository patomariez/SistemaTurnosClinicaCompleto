using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "Estados_Turno",
                columns: table => new
                {
                    EstadoTurnoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados_Turno", x => x.EstadoTurnoId);
                });

            migrationBuilder.CreateTable(
                name: "Modulos",
                columns: table => new
                {
                    ModuloId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modulos", x => x.ModuloId);
                });

            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    EmpresaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.EmpresaId);
                    table.ForeignKey(
                        name: "FK_Empresas_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "EstadoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    EspecialidadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.EspecialidadId);
                    table.ForeignKey(
                        name: "FK_Especialidades_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "EstadoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Grupos",
                columns: table => new
                {
                    GrupoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupos", x => x.GrupoId);
                    table.ForeignKey(
                        name: "FK_Grupos_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "EstadoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tipos_Sangre",
                columns: table => new
                {
                    TipoSangreId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Grupo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Factor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tipos_Sangre", x => x.TipoSangreId);
                    table.ForeignKey(
                        name: "FK_Tipos_Sangre_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "EstadoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<int>(type: "int", nullable: false),
                    NombreUsuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contraseña = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.UsuarioId);
                    table.ForeignKey(
                        name: "FK_Usuarios_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "EstadoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Formularios",
                columns: table => new
                {
                    FormularioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModuloId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Formularios", x => x.FormularioId);
                    table.ForeignKey(
                        name: "FK_Formularios_Modulos_ModuloId",
                        column: x => x.ModuloId,
                        principalTable: "Modulos",
                        principalColumn: "ModuloId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Planes",
                columns: table => new
                {
                    PlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Descuento = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Planes", x => x.PlanId);
                    table.ForeignKey(
                        name: "FK_Planes_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Planes_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "EstadoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPOS_GRUPOS",
                columns: table => new
                {
                    GrupoId = table.Column<int>(type: "int", nullable: false),
                    SubgruposGrupoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOS_GRUPOS", x => new { x.GrupoId, x.SubgruposGrupoId });
                    table.ForeignKey(
                        name: "FK_GRUPOS_GRUPOS_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOS_GRUPOS_Grupos_SubgruposGrupoId",
                        column: x => x.SubgruposGrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId");
                });

            migrationBuilder.CreateTable(
                name: "USUARIOS_GRUPOS",
                columns: table => new
                {
                    GruposGrupoId = table.Column<int>(type: "int", nullable: false),
                    UsuariosUsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS_GRUPOS", x => new { x.GruposGrupoId, x.UsuariosUsuarioId });
                    table.ForeignKey(
                        name: "FK_USUARIOS_GRUPOS_Grupos_GruposGrupoId",
                        column: x => x.GruposGrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_USUARIOS_GRUPOS_Usuarios_UsuariosUsuarioId",
                        column: x => x.UsuariosUsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Acciones",
                columns: table => new
                {
                    AccionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormularioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acciones", x => x.AccionId);
                    table.ForeignKey(
                        name: "FK_Acciones_Formularios_FormularioId",
                        column: x => x.FormularioId,
                        principalTable: "Formularios",
                        principalColumn: "FormularioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Personas",
                columns: table => new
                {
                    PersonaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    TipoPersona = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    MedicoId = table.Column<int>(type: "int", nullable: true),
                    Matricula = table.Column<int>(type: "int", nullable: true),
                    PacienteId = table.Column<int>(type: "int", nullable: true),
                    DNI = table.Column<int>(type: "int", nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoSangreId = table.Column<int>(type: "int", nullable: true),
                    PlanObraSocialId = table.Column<int>(type: "int", nullable: true),
                    HistorialMedico = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personas", x => x.PersonaId);
                    table.ForeignKey(
                        name: "FK_Personas_Planes_PlanObraSocialId",
                        column: x => x.PlanObraSocialId,
                        principalTable: "Planes",
                        principalColumn: "PlanId");
                    table.ForeignKey(
                        name: "FK_Personas_Tipos_Sangre_TipoSangreId",
                        column: x => x.TipoSangreId,
                        principalTable: "Tipos_Sangre",
                        principalColumn: "TipoSangreId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Personas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPOS_ACCIONES",
                columns: table => new
                {
                    AccionesAccionId = table.Column<int>(type: "int", nullable: false),
                    GrupoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOS_ACCIONES", x => new { x.AccionesAccionId, x.GrupoId });
                    table.ForeignKey(
                        name: "FK_GRUPOS_ACCIONES_Acciones_AccionesAccionId",
                        column: x => x.AccionesAccionId,
                        principalTable: "Acciones",
                        principalColumn: "AccionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOS_ACCIONES_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "USUARIOS_ACCIONES",
                columns: table => new
                {
                    AccionesAccionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS_ACCIONES", x => new { x.AccionesAccionId, x.UsuarioId });
                    table.ForeignKey(
                        name: "FK_USUARIOS_ACCIONES_Acciones_AccionesAccionId",
                        column: x => x.AccionesAccionId,
                        principalTable: "Acciones",
                        principalColumn: "AccionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_USUARIOS_ACCIONES_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Horarios_Atencion",
                columns: table => new
                {
                    HorarioAtencionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicoId = table.Column<int>(type: "int", nullable: false),
                    Dia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios_Atencion", x => x.HorarioAtencionId);
                    table.ForeignKey(
                        name: "FK_Horarios_Atencion_Personas_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "Personas",
                        principalColumn: "PersonaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MEDICOS_ESPECIALIDADES",
                columns: table => new
                {
                    EspecialidadesEspecialidadId = table.Column<int>(type: "int", nullable: false),
                    MedicosPersonaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEDICOS_ESPECIALIDADES", x => new { x.EspecialidadesEspecialidadId, x.MedicosPersonaId });
                    table.ForeignKey(
                        name: "FK_MEDICOS_ESPECIALIDADES_Especialidades_EspecialidadesEspecialidadId",
                        column: x => x.EspecialidadesEspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "EspecialidadId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MEDICOS_ESPECIALIDADES_Personas_MedicosPersonaId",
                        column: x => x.MedicosPersonaId,
                        principalTable: "Personas",
                        principalColumn: "PersonaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Turnos",
                columns: table => new
                {
                    TurnoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    MedicoId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Hora = table.Column<TimeOnly>(type: "time", nullable: false),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false),
                    EstadoTurnoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turnos", x => x.TurnoId);
                    table.ForeignKey(
                        name: "FK_Turnos_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "EspecialidadId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Turnos_Personas_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "Personas",
                        principalColumn: "PersonaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Turnos_Personas_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Personas",
                        principalColumn: "PersonaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Estados",
                columns: new[] { "EstadoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Inactivo" }
                });

            migrationBuilder.InsertData(
                table: "Estados_Turno",
                columns: new[] { "EstadoTurnoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "Confirmado" },
                    { 3, "Atendido" },
                    { 4, "Ausente" },
                    { 5, "Cancelado" }
                });

            migrationBuilder.InsertData(
                table: "Modulos",
                columns: new[] { "ModuloId", "Nombre" },
                values: new object[] { 1, "Seguridad" });

            migrationBuilder.InsertData(
                table: "Formularios",
                columns: new[] { "FormularioId", "ModuloId", "Nombre" },
                values: new object[] { 1, 1, "FormPrincipal" });

            migrationBuilder.InsertData(
                table: "Grupos",
                columns: new[] { "GrupoId", "Descripcion", "EstadoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Acceso total al sistema", 1, "Administrador" },
                    { 2, "Perfil de atención médica", 1, "Medico" },
                    { 3, "Perfil de autogestión de turnos", 1, "Paciente" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "UsuarioId", "Apellido", "Contraseña", "EstadoId", "Mail", "Nombre", "NombreUsuario", "Telefono" },
                values: new object[] { 1, "General", "$2a$11$9fCZcdp7DZ1XiuRaJFYOI.GJpFObdFIYHRAAV5sSYOYc81Cy8w3hG", 1, "docturno562@gmail.com", "Admin", "admin", 11223344 });

            migrationBuilder.InsertData(
                table: "Acciones",
                columns: new[] { "AccionId", "Descripcion", "FormularioId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Permite ver el menú usuarios", 1, "Ver Usuarios" },
                    { 2, "Permite abrir alta de usuarios", 1, "agregarToolStripMenuItem" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Acciones_FormularioId",
                table: "Acciones",
                column: "FormularioId");

            migrationBuilder.CreateIndex(
                name: "IX_Empresas_EstadoId",
                table: "Empresas",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Especialidades_EstadoId",
                table: "Especialidades",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Formularios_ModuloId",
                table: "Formularios",
                column: "ModuloId");

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_EstadoId",
                table: "Grupos",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOS_ACCIONES_GrupoId",
                table: "GRUPOS_ACCIONES",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOS_GRUPOS_SubgruposGrupoId",
                table: "GRUPOS_GRUPOS",
                column: "SubgruposGrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_Atencion_MedicoId",
                table: "Horarios_Atencion",
                column: "MedicoId");

            migrationBuilder.CreateIndex(
                name: "IX_MEDICOS_ESPECIALIDADES_MedicosPersonaId",
                table: "MEDICOS_ESPECIALIDADES",
                column: "MedicosPersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_PlanObraSocialId",
                table: "Personas",
                column: "PlanObraSocialId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_TipoSangreId",
                table: "Personas",
                column: "TipoSangreId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_UsuarioId",
                table: "Personas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Planes_EmpresaId",
                table: "Planes",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Planes_EstadoId",
                table: "Planes",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tipos_Sangre_EstadoId",
                table: "Tipos_Sangre",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_EspecialidadId",
                table: "Turnos",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_MedicoId",
                table: "Turnos",
                column: "MedicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_PacienteId",
                table: "Turnos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_EstadoId",
                table: "Usuarios",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_ACCIONES_UsuarioId",
                table: "USUARIOS_ACCIONES",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_GRUPOS_UsuariosUsuarioId",
                table: "USUARIOS_GRUPOS",
                column: "UsuariosUsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estados_Turno");

            migrationBuilder.DropTable(
                name: "GRUPOS_ACCIONES");

            migrationBuilder.DropTable(
                name: "GRUPOS_GRUPOS");

            migrationBuilder.DropTable(
                name: "Horarios_Atencion");

            migrationBuilder.DropTable(
                name: "MEDICOS_ESPECIALIDADES");

            migrationBuilder.DropTable(
                name: "Turnos");

            migrationBuilder.DropTable(
                name: "USUARIOS_ACCIONES");

            migrationBuilder.DropTable(
                name: "USUARIOS_GRUPOS");

            migrationBuilder.DropTable(
                name: "Especialidades");

            migrationBuilder.DropTable(
                name: "Personas");

            migrationBuilder.DropTable(
                name: "Acciones");

            migrationBuilder.DropTable(
                name: "Grupos");

            migrationBuilder.DropTable(
                name: "Planes");

            migrationBuilder.DropTable(
                name: "Tipos_Sangre");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Formularios");

            migrationBuilder.DropTable(
                name: "Empresas");

            migrationBuilder.DropTable(
                name: "Modulos");

            migrationBuilder.DropTable(
                name: "Estados");
        }
    }
}
