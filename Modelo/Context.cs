using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Entidades.Core;
using Entidades.Parámetros;
using Entidades.Seguridad;
using Entidades.Personas;

namespace Modelo
{
    public class Context : DbContext
    {
        private string conexion = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ClinicaTurnosDB;Integrated Security=True;Persist Security Info=False;Pooling=False;Encrypt=False;";

        // Seguridad
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Modulo> Modulos { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Formulario> Formularios { get; set; }
        public DbSet<EstadoUsuario> Estados_Usuario { get; set; }
        public DbSet<EstadoGrupo> Estados_Grupo { get; set; }
        public DbSet<EstadoEspecialidad> Estados_Especialidad { get; set; }
        public DbSet<Accion> Acciones { get; set; }

        // Personas
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<EstadoMedico> Estados_Medico { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<EstadoPaciente> Estados_Paciente { get; set; }

        // Parámetros
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Plan> Planes { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<TipoSangre> Tipos_Sangre { get; set; }
        public DbSet<ConfiguracionClinica> Configuraciones_Clinica { get; set; }


        // Core
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<EstadoTurno> Estados_Turno { get; set; }
        public DbSet<HorarioAtencion> Horarios_Atencion { get; set; }
        public DbSet<Evolucion> Evoluciones { get; set; }
        public DbSet<Receta> Recetas { get; set; }
        public DbSet<Certificado> Certificados { get; set; }

        // Auditoria
        public DbSet<BitacoraSesion> Bitacoras_Sesiones { get; set; }
        public DbSet<AuditoriaTurno> Auditorias_Turnos { get; set; }
        public DbSet<TipoMovimiento> Tipos_Movimiento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Tablas puente

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Grupos)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("USUARIOS_GRUPOS",
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoId"),
                    j => j.HasOne<Usuario>().WithMany().HasForeignKey("UsuarioId")
                );

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Acciones)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("USUARIOS_ACCIONES",
                    j => j.HasOne<Accion>().WithMany().HasForeignKey("AccionId"),
                    j => j.HasOne<Usuario>().WithMany().HasForeignKey("UsuarioId") 
                );

            modelBuilder.Entity<Grupo>()
                .HasMany(g => g.Acciones)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("GRUPOS_ACCIONES",
                    j => j.HasOne<Accion>().WithMany().HasForeignKey("AccionId"),
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoId")     
                );

            modelBuilder.Entity<Medico>()
                .HasMany(m => m.Especialidades)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("MEDICOS_ESPECIALIDADES",
                    j => j.HasOne<Especialidad>().WithMany().HasForeignKey("EspecialidadId"), 
                    j => j.HasOne<Medico>().WithMany().HasForeignKey("MedicoId")              
                );

            modelBuilder.Entity<Grupo>()
                .HasMany(g => g.Subgrupos)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("GRUPOS_GRUPOS",
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoHijoId"),  
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoPadreId")  
                );

            // Composición Persona <-> Paciente/Medico

            modelBuilder.Entity<Persona>(entity =>
            {
                entity.HasIndex(p => p.Dni).IsUnique();
                entity.HasIndex(p => p.UsuarioId).IsUnique().HasFilter("[UsuarioId] IS NOT NULL");

                // Unidireccional: Persona conoce a Usuario, Usuario no conoce a Persona
                entity.HasOne(p => p.Usuario)
                    .WithOne()
                    .HasForeignKey<Persona>(p => p.UsuarioId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Paciente>(entity =>
            {
                entity.HasIndex(p => p.PersonaId).IsUnique();

                // Bidireccional dentro de Entidades.Personas
                entity.HasOne(p => p.Persona)
                    .WithOne(per => per.Paciente)
                    .HasForeignKey<Paciente>(p => p.PersonaId)
                    .IsRequired(true)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.EstadoPaciente)
                    .WithMany()
                    .HasForeignKey(p => p.EstadoPacienteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Medico>(entity =>
            {
                entity.HasIndex(m => m.PersonaId).IsUnique();
                entity.HasIndex(m => m.Matricula).IsUnique();

                // Bidireccional dentro de Entidades.Personas
                entity.HasOne(m => m.Persona)
                    .WithOne(per => per.Medico)
                    .HasForeignKey<Medico>(m => m.PersonaId)
                    .IsRequired(true)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.EstadoMedico)
                    .WithMany()
                    .HasForeignKey(m => m.EstadoMedicoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Datos iniciales

            modelBuilder.Entity<EstadoUsuario>().HasData(
                new EstadoUsuario { EstadoUsuarioId = 1, Nombre = "Activo" },
                new EstadoUsuario { EstadoUsuarioId = 2, Nombre = "Inactivo" }
            );

            modelBuilder.Entity<EstadoGrupo>().HasData(
                new EstadoGrupo { EstadoGrupoId = 1, Nombre = "Activo" },
                new EstadoGrupo { EstadoGrupoId = 2, Nombre = "Inactivo" }
            );

            modelBuilder.Entity<EstadoEspecialidad>().HasData(
                new EstadoEspecialidad { EstadoEspecialidadId = 1, Nombre = "Activo" },
                new EstadoEspecialidad { EstadoEspecialidadId = 2, Nombre = "Inactivo" }
            );

            modelBuilder.Entity<EstadoTurno>().HasData(
                new EstadoTurno { EstadoTurnoId = 1, Nombre = "Pendiente" },
                new EstadoTurno { EstadoTurnoId = 2, Nombre = "Confirmado" },
                new EstadoTurno { EstadoTurnoId = 3, Nombre = "Atendido" },
                new EstadoTurno { EstadoTurnoId = 4, Nombre = "Ausente" },
                new EstadoTurno { EstadoTurnoId = 5, Nombre = "Cancelado" }
            );

            modelBuilder.Entity<TipoMovimiento>().HasData(
                new TipoMovimiento { TipoMovimientoId = 1, Nombre = "ALTA" },
                new TipoMovimiento { TipoMovimientoId = 2, Nombre = "BAJA" },
                new TipoMovimiento { TipoMovimientoId = 3, Nombre = "MODIFICACION" },
                new TipoMovimiento { TipoMovimientoId = 4, Nombre = "LOGIN" },
                new TipoMovimiento { TipoMovimientoId = 5, Nombre = "LOGOUT" }
            );

            modelBuilder.Entity<Modulo>().HasData(
                new Modulo { ModuloId = 1, Nombre = "Seguridad" }
            );

            modelBuilder.Entity<Formulario>().HasData(
                new Formulario { FormularioId = 1, Nombre = "FormPrincipal", ModuloId = 1 }
            );

            modelBuilder.Entity<Accion>().HasData(
                new Accion { AccionId = 1, Nombre = "Ver Usuarios", Descripcion = "Permite ver el menú usuarios", FormularioId = 1 },
                new Accion { AccionId = 2, Nombre = "agregarToolStripMenuItem", Descripcion = "Permite abrir alta de usuarios", FormularioId = 1 }
            );

            modelBuilder.Entity<Grupo>().HasData(
                new Grupo { GrupoId = 1, Nombre = "Administrador", Descripcion = "Acceso total al sistema", EstadoGrupoId = 1 },
                new Grupo { GrupoId = 2, Nombre = "Medico", Descripcion = "Perfil de atención médica", EstadoGrupoId = 1 },
                new Grupo { GrupoId = 3, Nombre = "Paciente", Descripcion = "Perfil de autogestión de turnos", EstadoGrupoId = 1 }
            );

            modelBuilder.Entity<ConfiguracionClinica>().HasData(
                new ConfiguracionClinica
                {
                    ConfiguracionClinicaId = 1,
                    NombreClinica = "DocTurno Clínica Central",
                    DireccionClinica = "Av. Pellegrini 1620",
                    TelefonoClinica = "0341-4445555",
                    HorasAnticipacionConfirmacion = 24,
                    HorasAnticipacionRecordatorio = 48,
                    CancelarNoConfirmadosAutomaticamente = false,
                    DuracionTurnoPorDefectoMinutos = 15,
                    DiasHorizonteReserva = 90,
                    MinutosToleranciaAusencia = 15,
                    IntervaloTimerMinutos = 5
                }
            );

            // La contraseña es: "Admin123$".
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    UsuarioId = 1,
                    NombreUsuario = "admin",
                    EstadoUsuarioId = 1,
                    Contraseña = "$2a$11$fw9DlixrUcMSroIRNPstnOAZAFr1gdH2EVzf0C5Qao/E3O1IG0DHa"
                }
            );

            modelBuilder.Entity<Persona>().HasData(
                new Persona
                {
                    PersonaId = 1,
                    Dni = 11111111,
                    Nombre = "Admin",
                    Apellido = "General",
                    Telefono = 11223344,
                    Mail = "docturno562@gmail.com",
                    UsuarioId = 1
                }
            );

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<Paciente>()
                .HasOne(p => p.PlanObraSocial) 
                .WithMany()
                .HasForeignKey(p => p.PlanObraSocialId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Evolucion>()
                .HasOne(e => e.Turno)
                .WithOne(t => t.Evolucion)
                .HasForeignKey<Evolucion>(e => e.TurnoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Permite eliminar recetas de evolución en cascada
            modelBuilder.Entity<Evolucion>()
                .HasMany(e => e.Recetas)
                .WithOne(r => r.Evolucion)
                .HasForeignKey(r => r.EvolucionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Permite eliminar certificados de evolución en cascada
            modelBuilder.Entity<Evolucion>()
                .HasMany(e => e.Certificados) 
                .WithOne(c => c.Evolucion)
                .HasForeignKey(c => c.EvolucionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AuditoriaTurno>()
                .HasOne(a => a.Turno)
                .WithMany()
                .HasForeignKey(a => a.TurnoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AuditoriaTurno>()
                .HasOne(a => a.UsuarioAuditoria)
                .WithMany()
                .HasForeignKey(a => a.UsuarioAuditoriaId)
                .IsRequired(false) // Permite null para cuando el sistema modifica el turno
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AuditoriaTurno>()
                .HasOne(a => a.Paciente)
                .WithMany()
                .HasForeignKey(a => a.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AuditoriaTurno>()
                .HasOne(a => a.Medico)
                .WithMany()
                .HasForeignKey(a => a.MedicoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AuditoriaTurno>()
                .HasOne(a => a.Evolucion)
                .WithMany()
                .HasForeignKey(a => a.EvolucionId)
                .IsRequired(false) // Permite null al dar de alta el turno sin evolución
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AuditoriaTurno>()
                .HasOne(a => a.TipoMovimiento)
                .WithMany()
                .HasForeignKey(a => a.TipoMovimientoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BitacoraSesion>()
                .HasOne(b => b.TipoMovimiento)
                .WithMany()
                .HasForeignKey(b => b.TipoMovimientoId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(conexion);

    }
}