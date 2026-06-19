using Entidades.Seguridad;
using Entidades.Servicios;
using Modelo;
using System.Net;

namespace Controladora
{
    public class ControladoraUsuarios
    {
        private RepositorioUsuarios repositorioUsuarios = new RepositorioUsuarios();
        private RepositorioEstados repositorioEstados = new RepositorioEstados();
        private ServicioEmail servicioMail = new ServicioEmail();
        private Autenticador autenticador = new Autenticador();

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

        public async Task AgregarUsuario(string usuario, string nombre, string apellido, string mail, int telefono)
        {
            string claveAleatoria = autenticador.GenerarContraseñaTemporal();

            Usuario usuarioNuevo = new Usuario();
            usuarioNuevo.Nombre = nombre;
            usuarioNuevo.Apellido = apellido;
            usuarioNuevo.Mail = mail;
            usuarioNuevo.Telefono = telefono;
            usuarioNuevo.NombreUsuario = usuario;
            usuarioNuevo.EstadoId = 1;
            usuarioNuevo.Contraseña = autenticador.HashContraseña(claveAleatoria);

            repositorioUsuarios.Agregar(usuarioNuevo);

            await servicioMail.EnviarClavePorEmail(mail, claveAleatoria);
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
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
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

        }

        public void GuardarAccionesUsuario(int idUsuario, List<int> idsAcciones)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);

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

        public Usuario IniciarSesion(string nombreUsuario, string claveIngresada)
        {
            Usuario usuarioLogueado = repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);

            if (usuarioLogueado != null && BCrypt.Net.BCrypt.Verify(claveIngresada, usuarioLogueado.Contraseña))
            {
                usuarioLogueado.ConstruirComposite();
                return usuarioLogueado;
            }

            return null;
        }

        public void CambiarContraseña(int usuarioId, string contraseñaActual, string claveNueva)
        {
            var usuario = repositorioUsuarios.BuscarUsuarioPorId(usuarioId);

            if (!autenticador.VerificarContraseña(contraseñaActual, usuario.Contraseña))
            {
                throw new Exception("La contraseña actual ingresada es incorrecta");
            }

            string hashNuevo = autenticador.HashContraseña(claveNueva);

            usuario.Contraseña = hashNuevo;
            repositorioUsuarios.Modificar(usuario);

            Sesion.Instancia.UsuarioLogueado.Contraseña = hashNuevo;
        }
    }
}
