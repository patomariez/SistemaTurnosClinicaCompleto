using Entidades.Core;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Modelo
{
    public class RepositorioUsuarios
    {
        private Context context;

        public RepositorioUsuarios(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Usuario usuario)
        {
            context.Usuarios.Add(usuario);
            context.SaveChanges();
        }

        public void Modificar(Usuario usuario)
        {
            context.Usuarios.Update(usuario);
            context.SaveChanges();
        }

        public void Eliminar(Usuario usuario)
        {
            context.Usuarios.Remove(usuario);
            context.SaveChanges();
        }

        public Usuario BuscarUsuarioPorId(int id)
        {
            return context.Usuarios
                .Include(u => u.Grupos)
                    .ThenInclude(g => g.Acciones)
                        .ThenInclude(a => a.Formulario)
                .Include(u => u.Acciones)
                    .ThenInclude(a => a.Formulario)
                .FirstOrDefault(u => u.UsuarioId == id);
        }

        public IReadOnlyCollection<Usuario> Listar()
        {
            return context.Usuarios
                .Include(u => u.Grupos)
                .Include(u => u.Acciones)
                .Include(u => u.EstadoUsuario)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Usuario> ListarActivos()
        {
            return context.Usuarios
                .Include(u => u.Grupos)
                .Include(u => u.Acciones)
                .Include(u => u.EstadoUsuario)
                .Where(u => u.EstadoUsuarioId == 1)
                .ToList()
                .AsReadOnly();
        }

        public bool NombreUsuarioRepetido(Usuario usuarioAValidar)
        {
            return context.Usuarios.Any(u => u.NombreUsuario.Trim().ToLower() == usuarioAValidar.NombreUsuario.Trim().ToLower() && u.UsuarioId != usuarioAValidar.UsuarioId);
        }

        public bool MailRepetido(Usuario usuarioAValidar)
        {
            return context.Usuarios.Any(u => u.Mail.Trim().ToLower() == usuarioAValidar.Mail.Trim().ToLower() && u.UsuarioId != usuarioAValidar.UsuarioId);
        }

        public bool GrupoTieneUsuarios(int idGrupo)
        {
            return context.Usuarios.Any(u => u.Grupos.Any(g => g.GrupoId == idGrupo));
        }

        public bool AccionTieneUsuarios(int idAccion)
        {
            return context.Usuarios.Any(u => u.Acciones.Any(a => a.AccionId == idAccion));
        }

        public bool EstadoUsuarioEnUso(int idEstadoUsuario)
        {
            return context.Usuarios.Any(u => u.EstadoUsuarioId == idEstadoUsuario);
        }

        public Usuario BuscarUsuarioConPerfilYAcciones(string nombreUsuario)
        {
            return context.Usuarios
                .AsNoTracking()
                .Include(u => u.Acciones)
                    .ThenInclude(a => a.Formulario)
                .Include(u => u.Grupos)
                    .ThenInclude(g => g.Acciones)
                        .ThenInclude(a => a.Formulario)
                            .ThenInclude(f => f.Modulo)
                .FirstOrDefault(u => u.NombreUsuario.Trim().ToLower() == nombreUsuario.Trim().ToLower());
        }
    }
}
