using Entidades.Seguridad;
using Entidades.Servicios;
using Modelo;
using System.Net;

namespace Controladora
{
    public class ControladoraUsuarios
    {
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

        public async Task AgregarUsuario(string usuario, string nombre, string apellido, string mail, long telefono)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);

                string claveAleatoria = autenticador.GenerarContraseñaTemporal();

                Usuario usuarioNuevo = new Usuario();
                usuarioNuevo.Nombre = nombre;
                usuarioNuevo.Apellido = apellido;
                usuarioNuevo.Mail = mail;
                usuarioNuevo.Telefono = telefono;
                usuarioNuevo.NombreUsuario = usuario;
                usuarioNuevo.EstadoUsuarioId = 1;
                usuarioNuevo.Contraseña = autenticador.HashContraseña(claveAleatoria);

                bool usuarioRepetido = repositorioUsuarios.NombreUsuarioRepetido(usuarioNuevo);
                if (usuarioRepetido)
                {
                    throw new Exception("Ya existe un usuario registrado con ese nombre de usuario");
                }

                bool mailRepetido = repositorioUsuarios.MailRepetido(usuarioNuevo);
                if (mailRepetido)
                {
                    throw new Exception("Ya existe un usuario registrado con ese correo electrónico");
                }

                repositorioUsuarios.Agregar(usuarioNuevo);

                await servicioMail.EnviarClavePorEmail(mail, claveAleatoria);
            }

        }

        public void ModificarUsuario(int usuarioId, string usuario, string nombre, string apellido, string mail, long telefono, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);

                var usuarioExistente = repositorioUsuarios.BuscarUsuarioPorId(usuarioId);

                if (usuarioExistente == null)
                {
                    throw new Exception("No se encontró el usuario seleccionado");
                }

                usuarioExistente.Nombre = nombre;
                usuarioExistente.Apellido = apellido;
                usuarioExistente.NombreUsuario = usuario;
                usuarioExistente.Mail = mail;
                usuarioExistente.Telefono = telefono;
                usuarioExistente.EstadoUsuarioId = idEstado;

                bool usuarioRepetido = repositorioUsuarios.NombreUsuarioRepetido(usuarioExistente);
                if (usuarioRepetido)
                {
                    throw new Exception("Ya existe un usuario registrado con ese nombre de usuario");
                }

                bool mailRepetido = repositorioUsuarios.MailRepetido(usuarioExistente);
                if (mailRepetido)
                {
                    throw new Exception("Ya existe un usuario registrado con ese correo electrónico");
                }

                repositorioUsuarios.Modificar(usuarioExistente);
            }
        }

        public void EliminarUsuario(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);

                var usuario = repositorioUsuarios.BuscarUsuarioPorId(idUsuario);

                if (usuario == null)
                {
                    throw new Exception("No se encontró el usuario seleccionado");
                }

                repositorioUsuarios.Eliminar(usuario);
            }
        }

        public IReadOnlyCollection<Usuario> ListarUsuarios()
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                return repositorioUsuarios.Listar();
            }
        }

        public Usuario BuscarUsuarioPorId(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                return repositorioUsuarios.BuscarUsuarioPorId(idUsuario);
            }
        }

        public void GuardarGruposUsuario(int idUsuario, List<int> idsGrupos)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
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
                var repositorioUsuarios = new RepositorioUsuarios(context);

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
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                return repositorioUsuarios.GrupoTieneUsuarios(idGrupo);
            }
        }

        public bool ValidarAccionEnUso(int idAccion)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                return repositorioUsuarios.AccionTieneUsuarios(idAccion);
            }
        }

        /*public Usuario BuscarUsuarioConPerfilYAcciones(string nombreUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                return repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);
            }
        }*/

        public Usuario BuscarUsuarioConPerfilYAcciones(string nombreUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var usuario = repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);

                if (usuario != null)
                {
                    // 1. Limpiamos permisos viejos de la memoria
                    usuario.Permisos.Clear();

                    // 2. Agregamos las Hojas aisladas (Acciones directas de Fausto)
                    foreach (var accion in usuario.Acciones)
                    {
                        usuario.Permisos.Add(accion);
                    }

                    // 3. Agregamos las Ramas (Grupos) y disparamos la recursividad
                    foreach (var grupo in usuario.Grupos)
                    {
                        ArmarRamasComposite(grupo);
                        usuario.Permisos.Add(grupo);
                    }
                }
                return usuario;
            }

        }

        private void ArmarRamasComposite(Grupo grupo)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);

                grupo.Hijos.Clear();

                // 1. Agregar las acciones propias del grupo (Las Hojas)
                foreach (var accion in grupo.Acciones)
                {
                    grupo.AgregarHijo(accion);
                }

                // 2. Buscar a los Padres de este grupo en la BD (De quién hereda)
                var gruposPadres = repositorioGrupos.ObtenerPadresDeGrupo(grupo.GrupoId);

                // 3. Recursividad pura para armar el árbol hacia arriba
                foreach (var padre in gruposPadres)
                {
                    // Armamos el árbol del padre (por si tiene abuelos)
                    ArmarRamasComposite(padre);

                    // Agregamos el Grupo Padre como un "Hijo" del componente actual
                    grupo.AgregarHijo(padre);
                }
            }
        }

        public Usuario IniciarSesion(string nombreUsuario, string claveIngresada)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                Usuario usuarioLogueado = BuscarUsuarioConPerfilYAcciones(nombreUsuario);

                if (usuarioLogueado != null && BCrypt.Net.BCrypt.Verify(claveIngresada, usuarioLogueado.Contraseña))
                {
                    // usuarioLogueado.ConstruirComposite();
                    Sesion.Instancia.IniciarSesion(usuarioLogueado);

                    var login = new BitacoraSesion
                    {
                        UsuarioId = usuarioLogueado.UsuarioId,
                        FechaMovimiento = DateTime.Now,
                        TipoMovimientoId = 4
                    };

                    var repositorioBitacora = new RepositorioBitacoras(context);
                    repositorioBitacora.Agregar(login);

                    return usuarioLogueado;
                }

                return null;
            }
        }

        public void CambiarContraseña(int usuarioId, string contraseñaActual, string claveNueva)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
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

        public void RecuperarContraseña(string nombreUsuario, string mailUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var usuario = repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);

                if (usuario == null || !usuario.Mail.Equals(mailUsuario, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Los datos ingresados no coinciden con los registros");
                }

                string nuevaContraseña = autenticador.GenerarContraseñaTemporal();
                usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(nuevaContraseña);

                repositorioUsuarios.Modificar(usuario);
                servicioMail.EnviarEmailRecuperacion(usuario.Mail, nuevaContraseña);
            }
        }

        public void CerrarSesion()
        {
            if (Sesion.Instancia.UsuarioLogueado != null)
            {
                using (var context = new Context())
                {
                    var logout = new BitacoraSesion
                    {
                        UsuarioId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                        FechaMovimiento = DateTime.Now,
                        TipoMovimientoId = 5
                    };

                    var repositorioBitacora = new RepositorioBitacoras(context);
                    repositorioBitacora.Agregar(logout);
                }

                Sesion.Instancia.CerrarSesion();
            }
        }
    }
}
