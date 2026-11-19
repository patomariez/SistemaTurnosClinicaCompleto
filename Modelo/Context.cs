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

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Modulo> Modulos { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Formulario> Formularios { get; set; }
        public DbSet<EstadoUsuario> Estados_Usuario { get; set; }
        public DbSet<EstadoGrupo> Estados_Grupo { get; set; }
        public DbSet<EstadoEspecialidad> Estados_Especialidad { get; set; }
        public DbSet<Accion> Acciones { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Plan> Planes { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<TipoSangre> Tipos_Sangre { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<EstadoTurno> Estados_Turno { get; set; }
        public DbSet<HorarioAtencion> Horarios_Atencion { get; set; }
        public DbSet<Evolucion> Evoluciones { get; set; }
        public DbSet<Receta> Recetas { get; set; }
        public DbSet<Certificado> Certificados { get; set; }
        public DbSet<BitacoraSesion> Bitacoras_Sesiones { get; set; }
        public DbSet<AuditoriaTurno> Auditorias_Turnos { get; set; }
        public DbSet<TipoMovimiento> Tipos_Movimiento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // =========================================================================
            // 1. MAPEO DE TABLAS PUENTE
            // =========================================================================

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Grupos)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("USUARIOS_GRUPOS",
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoId"),   // Clave limpia de Grupo
                    j => j.HasOne<Usuario>().WithMany().HasForeignKey("UsuarioId") // Clave limpia de Usuario
                );

            // 2. Relación Usuario <-> Acción (Muchos a Muchos Unidireccional)
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Acciones)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("USUARIOS_ACCIONES",
                    j => j.HasOne<Accion>().WithMany().HasForeignKey("AccionId"),  // Clave limpia de Acción
                    j => j.HasOne<Usuario>().WithMany().HasForeignKey("UsuarioId") // Clave limpia de Usuario
                );

            // 3. Relación Grupo <-> Acción (Para tu patrón Composite)
            modelBuilder.Entity<Grupo>()
                .HasMany(g => g.Acciones)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("GRUPOS_ACCIONES",
                    j => j.HasOne<Accion>().WithMany().HasForeignKey("AccionId"),  // Clave limpia de Acción
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoId")     // Clave limpia de Grupo
                );

            modelBuilder.Entity<Medico>()
                .HasMany(m => m.Especialidades)
                .WithMany() // Escribí (e => e.Medicos) acá adentro si la relación es bidireccional en tus clases
                .UsingEntity<Dictionary<string, object>>("MEDICOS_ESPECIALIDADES",
                    j => j.HasOne<Especialidad>().WithMany().HasForeignKey("EspecialidadId"), // Clave del Destino
                    j => j.HasOne<Medico>().WithMany().HasForeignKey("PersonaId")              // Clave del Origen
                );

            // 5. Relación recursiva Grupo <-> Grupo (GRUPOS_GRUPOS)
            modelBuilder.Entity<Grupo>()
                .HasMany(g => g.Subgrupos)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>("GRUPOS_GRUPOS",
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoHijoId"),  // Clave del Destino (El subgrupo)
                    j => j.HasOne<Grupo>().WithMany().HasForeignKey("GrupoPadreId")  // Clave del Origen (El grupo que lo contiene)
                );

            // Médico <-> Especialidad (Muchos a Muchos)
            /*modelBuilder.Entity<Medico>()
                .HasMany(m => m.Especialidades)
                .WithMany()
                .UsingEntity(j => j.ToTable("MEDICOS_ESPECIALIDADES"));

            // Usuario <-> Grupo (T_USUARIO_GRUPO)
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Grupos)
                .WithMany()
                .UsingEntity(j => j.ToTable("USUARIOS_GRUPOS"));

            // Usuario <-> Accion (T_USUARIO_ACCION)
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Acciones)
                .WithMany()
                .UsingEntity(j => j.ToTable("USUARIOS_ACCIONES"));

            // Grupo <-> Accion (T_GRUPO_ACCION)
            modelBuilder.Entity<Grupo>()
                .HasMany(g => g.Acciones)
                .WithMany()
                .UsingEntity(j => j.ToTable("GRUPOS_ACCIONES"));

            // LA TABLA AMARILLA: Grupo <-> Grupo (Subgrupos auto-referenciados)
            // Esto mapea la relación recursiva de tu diagrama
            modelBuilder.Entity<Grupo>()
                .HasMany(g => g.Subgrupos)
                .WithMany()
                .UsingEntity(j => j.ToTable("GRUPOS_GRUPOS"));*/

            // =========================================================================
            // 2. CONFIGURACIÓN DE HERENCIA (Persona -> Medico / Paciente)
            // Usamos TPH (Table Per Hierarchy) que mete todo en una tabla limpia con discriminador
            // =========================================================================
            modelBuilder.Entity<Persona>()
                .HasDiscriminator<string>("TipoPersona")
                .HasValue<Medico>("Medico")
                .HasValue<Paciente>("Paciente");

            // =========================================================================
            // 3. HARDCODEO DE DATOS INICIALES (Seed Data)
            // =========================================================================

            // A. Estados Generales del Sistema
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

            // B. Estados específicos del ciclo de vida del Turno (Para el Patrón State)
            modelBuilder.Entity<EstadoTurno>().HasData(
                new EstadoTurno { EstadoTurnoId = 1, Nombre = "Pendiente" },
                new EstadoTurno { EstadoTurnoId = 2, Nombre = "Confirmado" },
                new EstadoTurno { EstadoTurnoId = 3, Nombre = "Atendido" },
                new EstadoTurno { EstadoTurnoId = 4, Nombre = "Ausente" },
                new EstadoTurno { EstadoTurnoId = 5, Nombre = "Cancelado" }
            );

            // C. Módulos y Formularios base para probar el MenuStrip
            modelBuilder.Entity<Modulo>().HasData(
                new Modulo { ModuloId = 1, Nombre = "Seguridad" }
            );

            modelBuilder.Entity<Formulario>().HasData(
                new Formulario { FormularioId = 1, Nombre = "FormPrincipal", ModuloId = 1 }
            );

            // D. Acciones iniciales que coincidan con los nombres de tus ToolStripMenuItems
            modelBuilder.Entity<Accion>().HasData(
                new Accion { AccionId = 1, Nombre = "Ver Usuarios", Descripcion = "Permite ver el menú usuarios", FormularioId = 1 },
                new Accion { AccionId = 2, Nombre = "agregarToolStripMenuItem", Descripcion = "Permite abrir alta de usuarios", FormularioId = 1 }
            );

            // E. Roles/Grupos Base
            modelBuilder.Entity<Grupo>().HasData(
                new Grupo { GrupoId = 1, Nombre = "Administrador", Descripcion = "Acceso total al sistema", EstadoGrupoId = 1 },
                new Grupo { GrupoId = 2, Nombre = "Medico", Descripcion = "Perfil de atención médica", EstadoGrupoId = 1 },
                new Grupo { GrupoId = 3, Nombre = "Paciente", Descripcion = "Perfil de autogestión de turnos", EstadoGrupoId = 1 }
            );

            // F. Usuario Administrador Inicial
            // NOTA: La contraseña está pre-hasheada con una estructura válida de BCrypt. 
            // Corresponde al texto plano: "Admin123$" (sin las comillas).
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    UsuarioId = 1,
                    Nombre = "Admin",
                    Apellido = "General",
                    NombreUsuario = "admin",
                    Mail = "docturno562@gmail.com",
                    Telefono = 11223344,
                    EstadoUsuarioId = 1,
                    Contraseña = "$2a$11$fw9DlixrUcMSroIRNPstnOAZAFr1gdH2EVzf0C5Qao/E3O1IG0DHa"
                }
            );

            modelBuilder.Entity<Turno>()
                .HasOne(t => t.EstadoTurno)
                .WithMany()
                .HasForeignKey(t => t.EstadoTurnoId)
                .OnDelete(DeleteBehavior.Restrict);

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Plan -> Empresa (RESTRINGIDO)
            modelBuilder.Entity<Plan>()
                .HasOne(p => p.Empresa)
                .WithMany(e => e.Planes)
                .HasForeignKey(p => p.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Paciente>()
                .HasOne(p => p.PlanObraSocial) // Usá el nombre exacto de tu propiedad de navegación
                .WithMany()
                .HasForeignKey(p => p.PlanObraSocialId) // Usá el nombre exacto de tu clave foránea (que debe ser int?)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Evolucion>()
                .HasOne(e => e.Turno)
                .WithOne(t => t.Evolucion)
                .HasForeignKey<Evolucion>(e => e.TurnoId) // EF ahora sabe que Evolucion tiene la FK
                .OnDelete(DeleteBehavior.Restrict);

            // B. Composición 1 a N: Evolucion -> Recetas
            // Sobreescribe el DeleteBehavior general para permitir que la Evolucion maneje su ciclo de vida
            modelBuilder.Entity<Evolucion>()
                .HasMany(e => e.Recetas) // Tu propiedad List<Receta> en la clase Evolucion
                .WithOne(r => r.Evolucion) // Tu propiedad Evolucion en la clase Receta
                .HasForeignKey(r => r.EvolucionId)
                .OnDelete(DeleteBehavior.Cascade);

            // C. Composición 1 a N: Evolucion -> Certificados
            modelBuilder.Entity<Evolucion>()
                .HasMany(e => e.Certificados) // Tu propiedad List<Certificado> en la clase Evolucion
                .WithOne(c => c.Evolucion) // Tu propiedad Evolucion en la clase Certificado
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
                .IsRequired(false) // Permite null para cuando el sistema IMAP modifica el turno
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

            modelBuilder.Entity<TipoMovimiento>().HasData(
                new TipoMovimiento { TipoMovimientoId = 1, Nombre = "ALTA" },
                new TipoMovimiento { TipoMovimientoId = 2, Nombre = "BAJA" },
                new TipoMovimiento { TipoMovimientoId = 3, Nombre = "MODIFICACION" },
                new TipoMovimiento { TipoMovimientoId = 4, Nombre = "LOGIN" },
                new TipoMovimiento { TipoMovimientoId = 5, Nombre = "LOGOUT" }
            );

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(conexion);

    }
}