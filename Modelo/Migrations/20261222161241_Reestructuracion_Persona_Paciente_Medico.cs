using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modelo.Migrations
{
    /// <inheritdoc />
    public partial class Reestructuracion_Persona_Paciente_Medico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. QUITAR FKs E ÍNDICES VIEJOS
            migrationBuilder.DropForeignKey(name: "FK_Auditorias_Turnos_Personas_MedicoId", table: "Auditorias_Turnos");
            migrationBuilder.DropForeignKey(name: "FK_Auditorias_Turnos_Personas_PacienteId", table: "Auditorias_Turnos");
            migrationBuilder.DropForeignKey(name: "FK_Horarios_Atencion_Personas_MedicoId", table: "Horarios_Atencion");
            migrationBuilder.DropForeignKey(name: "FK_Personas_Planes_PlanObraSocialId", table: "Personas");
            migrationBuilder.DropForeignKey(name: "FK_Personas_Tipos_Sangre_TipoSangreId", table: "Personas");
            migrationBuilder.DropForeignKey(name: "FK_Personas_Usuarios_UsuarioId", table: "Personas");
            migrationBuilder.DropForeignKey(name: "FK_Turnos_Personas_MedicoId", table: "Turnos");
            migrationBuilder.DropForeignKey(name: "FK_Turnos_Personas_PacienteId", table: "Turnos");

            migrationBuilder.DropIndex(name: "IX_Personas_PlanObraSocialId", table: "Personas");
            migrationBuilder.DropIndex(name: "IX_Personas_TipoSangreId", table: "Personas");
            migrationBuilder.DropIndex(name: "IX_Personas_UsuarioId", table: "Personas");

            // 2. PREPARAR COLUMNAS NUEVAS EN PERSONAS (TODAVÍA SIN BORRAR LAS VIEJAS)
            migrationBuilder.RenameColumn(name: "DNI", table: "Personas", newName: "Dni");
            migrationBuilder.RenameColumn(name: "PersonaId", table: "MEDICOS_ESPECIALIDADES", newName: "MedicoId");
            migrationBuilder.RenameIndex(name: "IX_MEDICOS_ESPECIALIDADES_PersonaId", table: "MEDICOS_ESPECIALIDADES", newName: "IX_MEDICOS_ESPECIALIDADES_MedicoId");

            migrationBuilder.AddColumn<int>(name: "DuracionMinutos", table: "Turnos", type: "int", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<int>(name: "DuracionMinutos", table: "Horarios_Atencion", type: "int", nullable: false, defaultValue: 0);

            migrationBuilder.AlterColumn<int>(name: "UsuarioId", table: "Personas", type: "int", nullable: true, oldClrType: typeof(int), oldType: "int");
            migrationBuilder.AddColumn<string>(name: "Apellido", table: "Personas", type: "nvarchar(max)", nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Nombre", table: "Personas", type: "nvarchar(max)", nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<long>(name: "Telefono", table: "Personas", type: "bigint", nullable: true);
            migrationBuilder.AddColumn<string>(name: "Mail", table: "Personas", type: "nvarchar(max)", nullable: true);

            // 3. CREAR TABLAS NUEVAS
            migrationBuilder.CreateTable(
                name: "Configuraciones_Clinica",
                columns: table => new
                {
                    ConfiguracionClinicaId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    NombreClinica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DireccionClinica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TelefonoClinica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HorasAnticipacionConfirmacion = table.Column<int>(type: "int", nullable: false),
                    HorasAnticipacionRecordatorio = table.Column<int>(type: "int", nullable: false),
                    CancelarNoConfirmadosAutomaticamente = table.Column<bool>(type: "bit", nullable: false),
                    DuracionTurnoPorDefectoMinutos = table.Column<int>(type: "int", nullable: false),
                    DiasHorizonteReserva = table.Column<int>(type: "int", nullable: false),
                    MinutosToleranciaAusencia = table.Column<int>(type: "int", nullable: false),
                    IntervaloTimerMinutos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table => { table.PrimaryKey("PK_Configuraciones_Clinica", x => x.ConfiguracionClinicaId); });

            migrationBuilder.CreateTable(
                name: "Estados_Medico",
                columns: table => new
                {
                    EstadoMedicoId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table => { table.PrimaryKey("PK_Estados_Medico", x => x.EstadoMedicoId); });

            migrationBuilder.CreateTable(
                name: "Estados_Paciente",
                columns: table => new
                {
                    EstadoPacienteId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table => { table.PrimaryKey("PK_Estados_Paciente", x => x.EstadoPacienteId); });

            migrationBuilder.CreateTable(
                name: "Medicos",
                columns: table => new
                {
                    MedicoId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<int>(type: "int", nullable: false),
                    Matricula = table.Column<int>(type: "int", nullable: false),
                    EstadoMedicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicos", x => x.MedicoId);
                    table.ForeignKey(name: "FK_Medicos_Estados_Medico_EstadoMedicoId", column: x => x.EstadoMedicoId, principalTable: "Estados_Medico", principalColumn: "EstadoMedicoId", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_Medicos_Personas_PersonaId", column: x => x.PersonaId, principalTable: "Personas", principalColumn: "PersonaId", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pacientes",
                columns: table => new
                {
                    PacienteId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<int>(type: "int", nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoSangreId = table.Column<int>(type: "int", nullable: true),
                    PlanObraSocialId = table.Column<int>(type: "int", nullable: true),
                    HistorialMedico = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstadoPacienteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pacientes", x => x.PacienteId);
                    table.ForeignKey(name: "FK_Pacientes_Estados_Paciente_EstadoPacienteId", column: x => x.EstadoPacienteId, principalTable: "Estados_Paciente", principalColumn: "EstadoPacienteId", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_Pacientes_Personas_PersonaId", column: x => x.PersonaId, principalTable: "Personas", principalColumn: "PersonaId", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_Pacientes_Planes_PlanObraSocialId", column: x => x.PlanObraSocialId, principalTable: "Planes", principalColumn: "PlanId", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(name: "FK_Pacientes_Tipos_Sangre_TipoSangreId", column: x => x.TipoSangreId, principalTable: "Tipos_Sangre", principalColumn: "TipoSangreId");
                });

            // 4. SCRIPT SQL DE TRASLADO DE DATOS Y REMAPEO DE IDs
            migrationBuilder.Sql(@"
        -- 4.1 Sembrar estados base para Médicos y Pacientes (si no existen)
        SET IDENTITY_INSERT Estados_Medico ON;
        IF NOT EXISTS (SELECT 1 FROM Estados_Medico WHERE EstadoMedicoId = 1)
            INSERT INTO Estados_Medico (EstadoMedicoId, Nombre) VALUES (1, 'Activo');
        IF NOT EXISTS (SELECT 1 FROM Estados_Medico WHERE EstadoMedicoId = 2)
            INSERT INTO Estados_Medico (EstadoMedicoId, Nombre) VALUES (2, 'Inactivo');
        SET IDENTITY_INSERT Estados_Medico OFF;

        SET IDENTITY_INSERT Estados_Paciente ON;
        IF NOT EXISTS (SELECT 1 FROM Estados_Paciente WHERE EstadoPacienteId = 1)
            INSERT INTO Estados_Paciente (EstadoPacienteId, Nombre) VALUES (1, 'Activo');
        IF NOT EXISTS (SELECT 1 FROM Estados_Paciente WHERE EstadoPacienteId = 2)
            INSERT INTO Estados_Paciente (EstadoPacienteId, Nombre) VALUES (2, 'Inactivo');
        SET IDENTITY_INSERT Estados_Paciente OFF;

        -- 4.2 Pasar Nombre, Apellido, Mail y Telefono de Usuarios a Personas existentes
        UPDATE p
        SET p.Nombre = u.Nombre,
            p.Apellido = u.Apellido,
            p.Mail = u.Mail,
            p.Telefono = u.Telefono
        FROM Personas p
        INNER JOIN Usuarios u ON p.UsuarioId = u.UsuarioId;

        -- 4.3 Crear fila en Personas para Usuarios que antes no tenían fila en Personas (incluyendo TipoPersona provisorio)
        INSERT INTO Personas (UsuarioId, Dni, Nombre, Apellido, Mail, Telefono, TipoPersona)
        SELECT
            u.UsuarioId,
            CASE WHEN u.UsuarioId = 1 THEN 11111111 ELSE 90000000 + u.UsuarioId END,
            u.Nombre,
            u.Apellido,
            u.Mail,
            u.Telefono,
            'Persona'
        FROM Usuarios u
        WHERE NOT EXISTS (SELECT 1 FROM Personas p WHERE p.UsuarioId = u.UsuarioId);

        -- 4.4 Si alguna Persona vieja tenía Dni NULL o 0, asignarle un Dni provisorio único para no romper el índice único
        UPDATE Personas
        SET Dni = 80000000 + PersonaId
        WHERE Dni IS NULL OR Dni = 0;

        -- 4.5 Poblar Medicos desde Personas donde TipoPersona = 'Medico'
        INSERT INTO Medicos (PersonaId, Matricula, EstadoMedicoId)
        SELECT
            p.PersonaId,
            ISNULL(NULLIF(p.Matricula, 0), 100000 + p.PersonaId),
            CASE WHEN u.EstadoUsuarioId = 1 THEN 1 ELSE 2 END
        FROM Personas p
        LEFT JOIN Usuarios u ON p.UsuarioId = u.UsuarioId
        WHERE p.TipoPersona = 'Medico';

        -- 4.6 Poblar Pacientes desde Personas donde TipoPersona = 'Paciente'
        INSERT INTO Pacientes (PersonaId, FechaNacimiento, Direccion, TipoSangreId, PlanObraSocialId, HistorialMedico, EstadoPacienteId)
        SELECT
            p.PersonaId,
            p.FechaNacimiento,
            p.Direccion,
            p.TipoSangreId,
            p.PlanObraSocialId,
            p.HistorialMedico,
            CASE WHEN u.EstadoUsuarioId = 1 THEN 1 ELSE 2 END
        FROM Personas p
        LEFT JOIN Usuarios u ON p.UsuarioId = u.UsuarioId
        WHERE p.TipoPersona = 'Paciente';

-- 4.6.5 Soltar cualquier FK vieja de MEDICOS_ESPECIALIDADES hacia Personas sea cual sea su nombre
     DECLARE @sqlDropFk NVARCHAR(MAX) = N'';
     SELECT @sqlDropFk += N'ALTER TABLE [MEDICOS_ESPECIALIDADES] DROP CONSTRAINT [' + fk.name + N'];'
     FROM sys.foreign_keys fk
     WHERE fk.parent_object_id = OBJECT_ID(N'MEDICOS_ESPECIALIDADES')
       AND fk.referenced_object_id = OBJECT_ID(N'Personas');
     EXEC sp_executesql @sqlDropFk;

        -- 4.7 Remapear FKs que antes apuntaban a Personas.PersonaId hacia los nuevos MedicoId y PacienteId
        UPDATE t
        SET t.MedicoId = m.MedicoId
        FROM Turnos t
        INNER JOIN Medicos m ON t.MedicoId = m.PersonaId;

        UPDATE t
        SET t.PacienteId = pac.PacienteId
        FROM Turnos t
        INNER JOIN Pacientes pac ON t.PacienteId = pac.PersonaId;

        UPDATE h
        SET h.MedicoId = m.MedicoId
        FROM Horarios_Atencion h
        INNER JOIN Medicos m ON h.MedicoId = m.PersonaId;

        UPDATE me
        SET me.MedicoId = m.MedicoId
        FROM MEDICOS_ESPECIALIDADES me
        INNER JOIN Medicos m ON me.MedicoId = m.PersonaId;

        UPDATE a
        SET a.MedicoId = m.MedicoId
        FROM Auditorias_Turnos a
        INNER JOIN Medicos m ON a.MedicoId = m.PersonaId
        WHERE a.MedicoId IS NOT NULL;

        UPDATE a
        SET a.PacienteId = pac.PacienteId
        FROM Auditorias_Turnos a
        INNER JOIN Pacientes pac ON a.PacienteId = pac.PersonaId
        WHERE a.PacienteId IS NOT NULL;
    ");

            // 5. BORRAR COLUMNAS VIEJAS DE USUARIOS Y PERSONAS (YA MIGRADAS)
            migrationBuilder.DropColumn(name: "Apellido", table: "Usuarios");
            migrationBuilder.DropColumn(name: "Mail", table: "Usuarios");
            migrationBuilder.DropColumn(name: "Nombre", table: "Usuarios");
            migrationBuilder.DropColumn(name: "Telefono", table: "Usuarios");

            migrationBuilder.DropColumn(name: "Direccion", table: "Personas");
            migrationBuilder.DropColumn(name: "FechaNacimiento", table: "Personas");
            migrationBuilder.DropColumn(name: "HistorialMedico", table: "Personas");
            migrationBuilder.DropColumn(name: "Matricula", table: "Personas");
            migrationBuilder.DropColumn(name: "PlanObraSocialId", table: "Personas");
            migrationBuilder.DropColumn(name: "TipoPersona", table: "Personas");
            migrationBuilder.DropColumn(name: "TipoSangreId", table: "Personas");

            migrationBuilder.AlterColumn<int>(
                name: "Dni",
                table: "Personas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "Configuraciones_Clinica",
                columns: new[] { "ConfiguracionClinicaId", "CancelarNoConfirmadosAutomaticamente", "DiasHorizonteReserva", "DireccionClinica", "DuracionTurnoPorDefectoMinutos", "HorasAnticipacionConfirmacion", "HorasAnticipacionRecordatorio", "IntervaloTimerMinutos", "MinutosToleranciaAusencia", "NombreClinica", "TelefonoClinica" },
                values: new object[] { 1, false, 90, "Av. Pellegrini 1620", 15, 24, 48, 5, 15, "DocTurno Clínica Central", "0341-4445555" });

            // 6. CREAR ÍNDICES Y FOREIGN KEYS DEFINITIVAS
            migrationBuilder.CreateIndex(name: "IX_Personas_Dni", table: "Personas", column: "Dni", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Personas_UsuarioId", table: "Personas", column: "UsuarioId", unique: true, filter: "[UsuarioId] IS NOT NULL");

            migrationBuilder.CreateIndex(name: "IX_Medicos_EstadoMedicoId", table: "Medicos", column: "EstadoMedicoId");
            migrationBuilder.CreateIndex(name: "IX_Medicos_Matricula", table: "Medicos", column: "Matricula", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Medicos_PersonaId", table: "Medicos", column: "PersonaId", unique: true);

            migrationBuilder.CreateIndex(name: "IX_Pacientes_EstadoPacienteId", table: "Pacientes", column: "EstadoPacienteId");
            migrationBuilder.CreateIndex(name: "IX_Pacientes_PersonaId", table: "Pacientes", column: "PersonaId", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Pacientes_PlanObraSocialId", table: "Pacientes", column: "PlanObraSocialId");
            migrationBuilder.CreateIndex(name: "IX_Pacientes_TipoSangreId", table: "Pacientes", column: "TipoSangreId");

            migrationBuilder.AddForeignKey(name: "FK_Auditorias_Turnos_Medicos_MedicoId", table: "Auditorias_Turnos", column: "MedicoId", principalTable: "Medicos", principalColumn: "MedicoId");
            migrationBuilder.AddForeignKey(name: "FK_Auditorias_Turnos_Pacientes_PacienteId", table: "Auditorias_Turnos", column: "PacienteId", principalTable: "Pacientes", principalColumn: "PacienteId");
            migrationBuilder.AddForeignKey(name: "FK_Horarios_Atencion_Medicos_MedicoId", table: "Horarios_Atencion", column: "MedicoId", principalTable: "Medicos", principalColumn: "MedicoId", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_MEDICOS_ESPECIALIDADES_Medicos_MedicoId", table: "MEDICOS_ESPECIALIDADES", column: "MedicoId", principalTable: "Medicos", principalColumn: "MedicoId", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Personas_Usuarios_UsuarioId", table: "Personas", column: "UsuarioId", principalTable: "Usuarios", principalColumn: "UsuarioId", onDelete: ReferentialAction.SetNull);
            migrationBuilder.AddForeignKey(name: "FK_Turnos_Medicos_MedicoId", table: "Turnos", column: "MedicoId", principalTable: "Medicos", principalColumn: "MedicoId", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Turnos_Pacientes_PacienteId", table: "Turnos", column: "PacienteId", principalTable: "Pacientes", principalColumn: "PacienteId", onDelete: ReferentialAction.Restrict);
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditorias_Turnos_Medicos_MedicoId",
                table: "Auditorias_Turnos");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditorias_Turnos_Pacientes_PacienteId",
                table: "Auditorias_Turnos");

            migrationBuilder.DropForeignKey(
                name: "FK_Horarios_Atencion_Medicos_MedicoId",
                table: "Horarios_Atencion");

            migrationBuilder.DropForeignKey(
                name: "FK_MEDICOS_ESPECIALIDADES_Medicos_MedicoId",
                table: "MEDICOS_ESPECIALIDADES");

            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Usuarios_UsuarioId",
                table: "Personas");

            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_Medicos_MedicoId",
                table: "Turnos");

            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_Pacientes_PacienteId",
                table: "Turnos");

            migrationBuilder.DropTable(
                name: "Configuraciones_Clinica");

            migrationBuilder.DropTable(
                name: "Medicos");

            migrationBuilder.DropTable(
                name: "Pacientes");

            migrationBuilder.DropTable(
                name: "Estados_Medico");

            migrationBuilder.DropTable(
                name: "Estados_Paciente");

            migrationBuilder.DropIndex(
                name: "IX_Personas_Dni",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_UsuarioId",
                table: "Personas");

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "PersonaId",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "DuracionMinutos",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "Apellido",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "DuracionMinutos",
                table: "Horarios_Atencion");

            migrationBuilder.RenameColumn(
                name: "Dni",
                table: "Personas",
                newName: "DNI");

            migrationBuilder.RenameColumn(
                name: "PacienteId",
                table: "Personas",
                newName: "TipoSangreId");

            migrationBuilder.RenameColumn(
                name: "MedicoId",
                table: "Personas",
                newName: "PlanObraSocialId");

            migrationBuilder.RenameColumn(
                name: "Mail",
                table: "Personas",
                newName: "HistorialMedico");

            migrationBuilder.RenameColumn(
                name: "MedicoId",
                table: "MEDICOS_ESPECIALIDADES",
                newName: "PersonaId");

            migrationBuilder.RenameIndex(
                name: "IX_MEDICOS_ESPECIALIDADES_MedicoId",
                table: "MEDICOS_ESPECIALIDADES",
                newName: "IX_MEDICOS_ESPECIALIDADES_PersonaId");

            migrationBuilder.AddColumn<string>(
                name: "Apellido",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Mail",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "Telefono",
                table: "Usuarios",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Personas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DNI",
                table: "Personas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Personas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaNacimiento",
                table: "Personas",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Matricula",
                table: "Personas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoPersona",
                table: "Personas",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                columns: new[] { "Apellido", "Mail", "Nombre", "Telefono" },
                values: new object[] { "General", "docturno562@gmail.com", "Admin", 11223344L });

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

            migrationBuilder.AddForeignKey(
                name: "FK_Auditorias_Turnos_Personas_MedicoId",
                table: "Auditorias_Turnos",
                column: "MedicoId",
                principalTable: "Personas",
                principalColumn: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditorias_Turnos_Personas_PacienteId",
                table: "Auditorias_Turnos",
                column: "PacienteId",
                principalTable: "Personas",
                principalColumn: "PersonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Horarios_Atencion_Personas_MedicoId",
                table: "Horarios_Atencion",
                column: "MedicoId",
                principalTable: "Personas",
                principalColumn: "PersonaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MEDICOS_ESPECIALIDADES_Personas_PersonaId",
                table: "MEDICOS_ESPECIALIDADES",
                column: "PersonaId",
                principalTable: "Personas",
                principalColumn: "PersonaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Planes_PlanObraSocialId",
                table: "Personas",
                column: "PlanObraSocialId",
                principalTable: "Planes",
                principalColumn: "PlanId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Tipos_Sangre_TipoSangreId",
                table: "Personas",
                column: "TipoSangreId",
                principalTable: "Tipos_Sangre",
                principalColumn: "TipoSangreId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Usuarios_UsuarioId",
                table: "Personas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "UsuarioId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_Personas_MedicoId",
                table: "Turnos",
                column: "MedicoId",
                principalTable: "Personas",
                principalColumn: "PersonaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_Personas_PacienteId",
                table: "Turnos",
                column: "PacienteId",
                principalTable: "Personas",
                principalColumn: "PersonaId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
