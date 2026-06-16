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
        private string conexion = "";

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Modulo> Modulos { get; set; }
        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Formulario> Formularios { get; set; }
        public DbSet<Estado> Estados { get; set; }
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

        /*protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //ItemVenta -> Venta (CASCADA)
            modelBuilder.Entity<ItemVenta>()
                .HasOne(iv => iv.Venta)
                .WithMany(v => v.Items)
                .HasForeignKey(iv => iv.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            //Venta -> Cliente (RESTRINGIDO)
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            //Venta -> Sucursal (RESTRINGIDO)
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Sucursal)
                .WithMany()
                .HasForeignKey(v => v.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            //Venta -> Vendedor (RESTRINGIDO)
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Vendedor)
                .WithMany(vd => vd.Ventas)
                .HasForeignKey(v => v.VendedorId)
                .OnDelete(DeleteBehavior.Restrict);

            //Producto -> Sucursal (RESTRINGIDO)
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Sucursal)
                .WithMany(s => s.Productos)
                .HasForeignKey(p => p.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            //Producto -> Categoria (RESTRINGIDO)
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            //Vendedor -> Sucursal (RESTRINGIDO)
            modelBuilder.Entity<Vendedor>()
                .HasOne(v => v.Sucursal)
                .WithMany(s => s.Vendedores)
                .HasForeignKey(v => v.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            //Herencia Cliente
            modelBuilder.Entity<Cliente>()
                .HasDiscriminator<string>("TipoCliente")
                .HasValue<ClienteMinorista>("Minorista")
                .HasValue<ClienteMayorista>("Mayorista");

            base.OnModelCreating(modelBuilder);
        }*/

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(conexion);

    }
}