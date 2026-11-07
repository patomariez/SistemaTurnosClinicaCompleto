using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    EmpresaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.EmpresaId);
                });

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
                name: "Tipos_Sangre",
                columns: table => new
                {
                    TipoSangreId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Grupo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Factor = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tipos_Sangre", x => x.TipoSangreId);
                });

            migrationBuilder.CreateTable(
                name: "Planes",
                columns: table => new
                {
                    PlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Descuento = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Planes", x => x.PlanId);
                    table.ForeignKey(
                        name: "FK_Planes_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    EspecialidadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoEspecialidadId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.EspecialidadId);
                    table.ForeignKey(
                        name: "FK_Especialidades_Estados_Especialidad_EstadoEspecialidadId",
                        column: x => x.EstadoEspecialidadId,
                        principalTable: "Estados_Especialidad",
                        principalColumn: "EstadoEspecialidadId",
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
                    EstadoGrupoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupos", x => x.GrupoId);
                    table.ForeignKey(
                        name: "FK_Grupos_Estados_Grupo_EstadoGrupoId",
                        column: x => x.EstadoGrupoId,
                        principalTable: "Estados_Grupo",
                        principalColumn: "EstadoGrupoId",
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
                    EstadoUsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.UsuarioId);
                    table.ForeignKey(
                        name: "FK_Usuarios_Estados_Usuario_EstadoUsuarioId",
                        column: x => x.EstadoUsuarioId,
                        principalTable: "Estados_Usuario",
                        principalColumn: "EstadoUsuarioId",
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
                name: "GRUPOS_GRUPOS",
                columns: table => new
                {
                    GrupoHijoId = table.Column<int>(type: "int", nullable: false),
                    GrupoPadreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOS_GRUPOS", x => new { x.GrupoHijoId, x.GrupoPadreId });
                    table.ForeignKey(
                        name: "FK_GRUPOS_GRUPOS_Grupos_GrupoHijoId",
                        column: x => x.GrupoHijoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GRUPOS_GRUPOS_Grupos_GrupoPadreId",
                        column: x => x.GrupoPadreId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bitacoras_Sesiones",
                columns: table => new
                {
                    BitacoraSesionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    FechaMovimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipoMovimiento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bitacoras_Sesiones", x => x.BitacoraSesionId);
                    table.ForeignKey(
                        name: "FK_Bitacoras_Sesiones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId",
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
                    Matricula = table.Column<int>(type: "int", nullable: true),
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
                        principalColumn: "PlanId",
                        onDelete: ReferentialAction.SetNull);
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
                name: "USUARIOS_GRUPOS",
                columns: table => new
                {
                    GrupoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS_GRUPOS", x => new { x.GrupoId, x.UsuarioId });
                    table.ForeignKey(
                        name: "FK_USUARIOS_GRUPOS_Grupos_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "Grupos",
                        principalColumn: "GrupoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_USUARIOS_GRUPOS_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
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
                    EspecialidadId = table.Column<int>(type: "int", nullable: false),
                    PersonaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEDICOS_ESPECIALIDADES", x => new { x.EspecialidadId, x.PersonaId });
                    table.ForeignKey(
                        name: "FK_MEDICOS_ESPECIALIDADES_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "EspecialidadId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MEDICOS_ESPECIALIDADES_Personas_PersonaId",
                        column: x => x.PersonaId,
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
                    EstadoTurnoId = table.Column<int>(type: "int", nullable: false),
                    EvolucionId = table.Column<int>(type: "int", nullable: true)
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
                        name: "FK_Turnos_Estados_Turno_EstadoTurnoId",
                        column: x => x.EstadoTurnoId,
                        principalTable: "Estados_Turno",
                        principalColumn: "EstadoTurnoId",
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

            migrationBuilder.CreateTable(
                name: "GRUPOS_ACCIONES",
                columns: table => new
                {
                    AccionId = table.Column<int>(type: "int", nullable: false),
                    GrupoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOS_ACCIONES", x => new { x.AccionId, x.GrupoId });
                    table.ForeignKey(
                        name: "FK_GRUPOS_ACCIONES_Acciones_AccionId",
                        column: x => x.AccionId,
                        principalTable: "Acciones",
                        principalColumn: "AccionId",
                        onDelete: ReferentialAction.Cascade);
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
                    AccionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS_ACCIONES", x => new { x.AccionId, x.UsuarioId });
                    table.ForeignKey(
                        name: "FK_USUARIOS_ACCIONES_Acciones_AccionId",
                        column: x => x.AccionId,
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
                name: "Auditorias_Turnos",
                columns: table => new
                {
                    AuditoriaTurnoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TurnoId = table.Column<int>(type: "int", nullable: false),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    MedicoId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Hora = table.Column<TimeOnly>(type: "time", nullable: false),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false),
                    EstadoTurnoId = table.Column<int>(type: "int", nullable: false),
                    EvolucionId = table.Column<int>(type: "int", nullable: true),
                    UsuarioAuditoriaId = table.Column<int>(type: "int", nullable: true),
                    FechaMovimientoAuditoria = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipoMovimientoAuditoria = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditorias_Turnos", x => x.AuditoriaTurnoId);
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "EspecialidadId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Estados_Turno_EstadoTurnoId",
                        column: x => x.EstadoTurnoId,
                        principalTable: "Estados_Turno",
                        principalColumn: "EstadoTurnoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Evoluciones_EvolucionId",
                        column: x => x.EvolucionId,
                        principalTable: "Evoluciones",
                        principalColumn: "EvolucionId");
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Personas_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "Personas",
                        principalColumn: "PersonaId");
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Personas_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Personas",
                        principalColumn: "PersonaId");
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Turnos_TurnoId",
                        column: x => x.TurnoId,
                        principalTable: "Turnos",
                        principalColumn: "TurnoId");
                    table.ForeignKey(
                        name: "FK_Auditorias_Turnos_Usuarios_UsuarioAuditoriaId",
                        column: x => x.UsuarioAuditoriaId,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId");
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
                table: "Estados_Usuario",
                columns: new[] { "EstadoUsuarioId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Inactivo" }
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
                columns: new[] { "GrupoId", "Descripcion", "EstadoGrupoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Acceso total al sistema", 1, "Administrador" },
                    { 2, "Perfil de atención médica", 1, "Medico" },
                    { 3, "Perfil de autogestión de turnos", 1, "Paciente" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "UsuarioId", "Apellido", "Contraseña", "EstadoUsuarioId", "Mail", "Nombre", "NombreUsuario", "Telefono" },
                values: new object[] { 1, "General", "$2a$11$fw9DlixrUcMSroIRNPstnOAZAFr1gdH2EVzf0C5Qao/E3O1IG0DHa", 1, "docturno562@gmail.com", "Admin", "admin", 11223344 });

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
                name: "IX_Auditorias_Turnos_EspecialidadId",
                table: "Auditorias_Turnos",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_EstadoTurnoId",
                table: "Auditorias_Turnos",
                column: "EstadoTurnoId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_EvolucionId",
                table: "Auditorias_Turnos",
                column: "EvolucionId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_MedicoId",
                table: "Auditorias_Turnos",
                column: "MedicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_PacienteId",
                table: "Auditorias_Turnos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_TurnoId",
                table: "Auditorias_Turnos",
                column: "TurnoId");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_Turnos_UsuarioAuditoriaId",
                table: "Auditorias_Turnos",
                column: "UsuarioAuditoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Bitacoras_Sesiones_UsuarioId",
                table: "Bitacoras_Sesiones",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Certificados_EvolucionId",
                table: "Certificados",
                column: "EvolucionId");

            migrationBuilder.CreateIndex(
                name: "IX_Especialidades_EstadoEspecialidadId",
                table: "Especialidades",
                column: "EstadoEspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Evoluciones_TurnoId",
                table: "Evoluciones",
                column: "TurnoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Formularios_ModuloId",
                table: "Formularios",
                column: "ModuloId");

            migrationBuilder.CreateIndex(
                name: "IX_Grupos_EstadoGrupoId",
                table: "Grupos",
                column: "EstadoGrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOS_ACCIONES_GrupoId",
                table: "GRUPOS_ACCIONES",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOS_GRUPOS_GrupoPadreId",
                table: "GRUPOS_GRUPOS",
                column: "GrupoPadreId");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_Atencion_MedicoId",
                table: "Horarios_Atencion",
                column: "MedicoId");

            migrationBuilder.CreateIndex(
                name: "IX_MEDICOS_ESPECIALIDADES_PersonaId",
                table: "MEDICOS_ESPECIALIDADES",
                column: "PersonaId");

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
                name: "IX_Recetas_EvolucionId",
                table: "Recetas",
                column: "EvolucionId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_EspecialidadId",
                table: "Turnos",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_EstadoTurnoId",
                table: "Turnos",
                column: "EstadoTurnoId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_MedicoId",
                table: "Turnos",
                column: "MedicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_PacienteId",
                table: "Turnos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_EstadoUsuarioId",
                table: "Usuarios",
                column: "EstadoUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_ACCIONES_UsuarioId",
                table: "USUARIOS_ACCIONES",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_GRUPOS_UsuarioId",
                table: "USUARIOS_GRUPOS",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Auditorias_Turnos");

            migrationBuilder.DropTable(
                name: "Bitacoras_Sesiones");

            migrationBuilder.DropTable(
                name: "Certificados");

            migrationBuilder.DropTable(
                name: "GRUPOS_ACCIONES");

            migrationBuilder.DropTable(
                name: "GRUPOS_GRUPOS");

            migrationBuilder.DropTable(
                name: "Horarios_Atencion");

            migrationBuilder.DropTable(
                name: "MEDICOS_ESPECIALIDADES");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropTable(
                name: "USUARIOS_ACCIONES");

            migrationBuilder.DropTable(
                name: "USUARIOS_GRUPOS");

            migrationBuilder.DropTable(
                name: "Evoluciones");

            migrationBuilder.DropTable(
                name: "Acciones");

            migrationBuilder.DropTable(
                name: "Grupos");

            migrationBuilder.DropTable(
                name: "Turnos");

            migrationBuilder.DropTable(
                name: "Formularios");

            migrationBuilder.DropTable(
                name: "Estados_Grupo");

            migrationBuilder.DropTable(
                name: "Especialidades");

            migrationBuilder.DropTable(
                name: "Estados_Turno");

            migrationBuilder.DropTable(
                name: "Personas");

            migrationBuilder.DropTable(
                name: "Modulos");

            migrationBuilder.DropTable(
                name: "Estados_Especialidad");

            migrationBuilder.DropTable(
                name: "Planes");

            migrationBuilder.DropTable(
                name: "Tipos_Sangre");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Empresas");

            migrationBuilder.DropTable(
                name: "Estados_Usuario");
        }
    }
}
