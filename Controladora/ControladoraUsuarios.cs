using Entidades.Seguridad;
using Modelo;
using System.Net;

namespace Controladora
{
    public class ControladoraUsuarios
    {
        private RepositorioUsuarios repositorioUsuarios = new RepositorioUsuarios();
        private RepositorioGrupos repositorioGrupos = new RepositorioGrupos();
        private RepositorioAcciones repositorioAcciones = new RepositorioAcciones();
        private RepositorioEstados repositorioEstados = new RepositorioEstados();

        private static ControladoraUsuarios instancia;

        public static ControladoraUsuarios Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraUsuarios();
                }

                return instancia;
            }
        }

        public void AgregarUsuario(string usuario, string nombre, string apellido, string mail, int telefono, string contraseña)
        {
            Usuario usuarioNuevo = new Usuario();
            usuarioNuevo.Nombre = nombre;
            usuarioNuevo.Apellido = apellido;
            usuarioNuevo.Mail = mail;
            usuarioNuevo.Telefono = telefono;
            usuarioNuevo.NombreUsuario = usuario;
            usuarioNuevo.Contraseña = contraseña;
            usuarioNuevo.EstadoId = 1;

            repositorioUsuarios.Agregar(usuarioNuevo);
        }

        public void ModificarUsuario(int usuarioId, string usuario, string nombre, string apellido, string mail, int telefono, int idEstado)
        {
            var usuarioExistente = repositorioUsuarios.BuscarUsuarioPorId(usuarioId);

            usuarioExistente.Nombre = nombre;
            usuarioExistente.Apellido = apellido;
            usuarioExistente.NombreUsuario = usuario;
            usuarioExistente.Mail = mail;
            usuarioExistente.Telefono = telefono;
            usuarioExistente.EstadoId = idEstado;

            repositorioUsuarios.Modificar(usuarioExistente);
        }

        public void EliminarUsuario(int idUsuario)
        {
            var usuario = repositorioUsuarios.BuscarUsuarioPorId(idUsuario);

            repositorioUsuarios.Eliminar(usuario);
        }

        public IReadOnlyCollection<Usuario> ListarUsuarios()
        {
            return repositorioUsuarios.Listar();
        }

        public void GuardarGruposUsuario(int idUsuario, List<int> idsGrupos)
        {
            var usuario = repositorioUsuarios.BuscarUsuarioPorId(idUsuario);

            if (usuario != null)
            {
                usuario.Grupos.Clear();

                foreach (var id in idsGrupos)
                {
                    var grupo = repositorioGrupos.BuscarGrupoPorId(id);

                    if (grupo != null)
                    {
                        usuario.Grupos.Add(grupo);
                    }
                }

                repositorioUsuarios.Modificar(usuario);
            }
        }

        public void GuardarAccionesUsuario(int idUsuario, List<int> idsAcciones)
        {
            var usuario = repositorioUsuarios.BuscarUsuarioPorId(idUsuario);

            if (usuario != null)
            {
                usuario.Acciones.Clear();

                foreach (var id in idsAcciones)
                {
                    var accion = repositorioAcciones.BuscarAccionPorId(id);

                    if (accion != null)
                    {
                        usuario.Acciones.Add(accion);
                    }
                }

                repositorioUsuarios.Modificar(usuario);
            }
        } 

        public bool ValidarGrupoEnUso(int idGrupo)
        {
            return repositorioUsuarios.GrupoTieneUsuarios(idGrupo);
        }

        public bool ValidarAccionEnUso(int idAccion)
        {
            return repositorioUsuarios.AccionTieneUsuarios(idAccion);
        }

        public Usuario BuscarUsuarioConPerfilYAcciones(string nombreUsuario)
        {
            return repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);
        }
    }
}
