using Entidades.Personas;
using Entidades.Seguridad;
using Entidades.Servicios;
using Modelo;
using System.Net;
using System.Net.WebSockets;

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

        public async Task AgregarUsuario(string usuario, int dni, string nombre, string apellido, string mail, long telefono)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioPersonas = new RepositorioPersonas(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                string claveAleatoria = autenticador.GenerarContraseñaTemporal();

                Usuario usuarioNuevo = new Usuario();
                usuarioNuevo.NombreUsuario = usuario;
                usuarioNuevo.EstadoUsuarioId = 1;
                usuarioNuevo.Contraseña = autenticador.HashContraseña(claveAleatoria);

                bool usuarioRepetido = repositorioUsuarios.NombreUsuarioRepetido(usuarioNuevo);
                if (usuarioRepetido)
                {
                    throw new Exception("Ya existe un usuario registrado con ese nombre de usuario");
                }

                var personaExistente = repositorioPersonas.BuscarPersonaPorDni(dni);

                if (personaExistente != null && personaExistente.UsuarioId != null)
                {
                    throw new Exception($"Ya existe un usuario asociado al DNI {dni}");
                }

                Persona personaAValidar = personaExistente ?? new Persona();
                personaAValidar.Dni = dni;
                personaAValidar.Nombre = nombre.Trim();
                personaAValidar.Apellido = apellido.Trim();
                personaAValidar.Mail = mail.Trim();
                personaAValidar.Telefono = telefono;

                bool mailRepetido = repositorioPersonas.MailRepetido(personaAValidar);
                if (mailRepetido)
                {
                    throw new Exception("Ya existe otra persona registrada con ese correo electrónico");
                }

                repositorioUsuarios.Agregar(usuarioNuevo);

                personaAValidar.UsuarioId = usuarioNuevo.UsuarioId;

                if (personaExistente == null)
                {
                    repositorioPersonas.Agregar(personaAValidar);
                }
                else
                {
                    repositorioPersonas.Modificar(personaAValidar);
                }

                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();

                await servicioMail.EnviarClavePorEmail(mail.Trim(), claveAleatoria, configuracion.NombreClinica);
            }

        }

        public void ModificarUsuario(int usuarioId, string usuario, int dni, string nombre, string apellido, string mail, long telefono, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioPersonas = new RepositorioPersonas(context);

                var usuarioExistente = repositorioUsuarios.BuscarUsuarioPorId(usuarioId);

                if (usuarioExistente == null)
                {
                    throw new Exception("No se encontró el usuario seleccionado");
                }

                if (idEstado == 2)
                {
                    var repositorioMedicos = new RepositorioMedicos(context);
                    var repositorioPacientes = new RepositorioPacientes(context);
                    var repositorioTurnos = new RepositorioTurnos(context);

                    if (Sesion.Instancia.UsuarioLogueado != null && Sesion.Instancia.UsuarioLogueado.UsuarioId == usuarioId)
                    {
                        throw new Exception("No puede pasar su propio usuario a estado Inactivo mientras tiene la sesión activa");
                    }

                    var medico = repositorioMedicos.BuscarMedicoPorIdUsuario(usuarioId);

                    if (medico != null && repositorioTurnos.MedicoTieneTurnosActivos(medico.MedicoId))
                    {
                        throw new Exception("No se puede pasar el usuario a Inactivo porque el médico tiene turnos pendientes o confirmados en su agenda");
                    }

                    var paciente = repositorioPacientes.BuscarPacientePorIdUsuario(usuarioId);

                    if (paciente != null && repositorioTurnos.PacienteTieneTurnosActivos(paciente.PacienteId))
                    {
                        throw new Exception("No se puede pasar el usuario a Inactivo porque el paciente tiene turnos pendientes o confirmados");
                    }
                }

                usuarioExistente.NombreUsuario = usuario;
                usuarioExistente.EstadoUsuarioId = idEstado;

                bool usuarioRepetido = repositorioUsuarios.NombreUsuarioRepetido(usuarioExistente);
                if (usuarioRepetido)
                {
                    throw new Exception("Ya existe un usuario registrado con ese nombre de usuario");
                }

                var personaExistente = repositorioPersonas.BuscarPersonaPorUsuarioId(usuarioId);

                if (personaExistente != null)
                {
                    personaExistente.Dni = dni;
                    personaExistente.Nombre = nombre.Trim();
                    personaExistente.Apellido = apellido.Trim();
                    personaExistente.Mail = mail.Trim();
                    personaExistente.Telefono = telefono;

                    if (repositorioPersonas.DniRepetido(personaExistente))
                    {
                        throw new Exception($"Ya existe otra persona registrada con el DNI {dni}");
                    }

                    if (repositorioPersonas.MailRepetido(personaExistente))
                    {
                        throw new Exception("Ya existe otra persona registrada con ese correo electrónico");
                    }

                    repositorioPersonas.Modificar(personaExistente);
                }
                else
                {
                    Persona personaNueva = new Persona
                    {
                        Dni = dni,
                        Nombre = nombre.Trim(),
                        Apellido = apellido.Trim(),
                        Mail = mail.Trim(),
                        Telefono = telefono,
                        UsuarioId = usuarioId
                    };

                    if (repositorioPersonas.DniRepetido(personaNueva))
                    {
                        throw new Exception($"Ya existe otra persona registrada con el DNI {dni}");
                    }

                    if (repositorioPersonas.MailRepetido(personaNueva))
                    {
                        throw new Exception("Ya existe otra persona registrada con ese correo electrónico");
                    }

                    repositorioPersonas.Agregar(personaNueva);
                }

                repositorioUsuarios.Modificar(usuarioExistente);
            }
        }

        public void EliminarUsuario(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioPersonas = new RepositorioPersonas(context);
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var repositorioBitacoras = new RepositorioBitacoras(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioPacientes = new RepositorioPacientes(context);
                var repositorioMedicos = new RepositorioMedicos(context);

                var usuario = repositorioUsuarios.BuscarUsuarioPorId(idUsuario);

                if (usuario == null)
                {
                    throw new Exception("No se encontró el usuario seleccionado");
                }

                if (Sesion.Instancia.UsuarioLogueado != null && Sesion.Instancia.UsuarioLogueado.UsuarioId == idUsuario)
                {
                    throw new Exception("No puede eliminar su propio usuario mientras tiene la sesión activa");
                }

                var medico = repositorioMedicos.BuscarMedicoPorIdUsuario(idUsuario);
                if (medico != null)
                {
                    if (repositorioTurnos.PersonaTieneAlgunTurno(medico.PersonaId))
                    {
                        throw new Exception("No se puede eliminar físicamente el usuario porque el médico tiene turnos registrados en el sistema. Cambie su estado a Inactivo");
                    }

                    if (repositorioHorarios.MedicoTieneHorarios(medico.MedicoId))
                    {
                        throw new Exception("No se puede eliminar el usuario porque el médico tiene horarios de atención configurados. Elimine los horarios primero o pase el usuario a Inactivo");
                    }
                }

                var paciente = repositorioPacientes.BuscarPacientePorIdUsuario(idUsuario);
                if (paciente != null && repositorioTurnos.PersonaTieneAlgunTurno(paciente.PersonaId))
                {
                    throw new Exception("No se puede eliminar físicamente el usuario porque el paciente tiene turnos o historial médico registrado. Cambie su estado a Inactivo");
                }

                if (repositorioBitacoras.UsuarioTieneSesiones(idUsuario) || repositorioAuditorias.UsuarioTieneAuditorias(idUsuario))
                {
                    throw new Exception("No se puede eliminar el usuario porque posee registros históricos en la bitácora de sesiones o auditoría de turnos. Cambie su estado a Inactivo");
                }

                if (medico != null)
                {
                    repositorioMedicos.Eliminar(medico);
                }

                if (paciente != null)
                {
                    repositorioPacientes.Eliminar(paciente);
                }

                var persona = repositorioPersonas.BuscarPersonaPorUsuarioId(idUsuario);
                if (persona != null)
                {
                    repositorioPersonas.Eliminar(persona);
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

        public IReadOnlyCollection<Usuario> ListarUsuariosActivos()
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                return repositorioUsuarios.ListarActivos();
            }
        }

        public bool UsuarioTieneTurnosActivos(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioMedicos = new RepositorioMedicos(context);
                var repositorioPacientes = new RepositorioPacientes(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                var medico = repositorioMedicos.BuscarMedicoPorIdUsuario(idUsuario);
                if (medico != null && repositorioTurnos.MedicoTieneTurnosActivos(medico.MedicoId))
                {
                    return true;
                }

                var paciente = repositorioPacientes.BuscarPacientePorIdUsuario(idUsuario);
                if (paciente != null && repositorioTurnos.PacienteTieneTurnosActivos(paciente.PacienteId))
                {
                    return true;
                }

                return false;
            }
        }

        public void GuardarGruposUsuario(int idUsuario, List<int> idsGrupos)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioGrupos = new RepositorioGrupos(context);

                var usuario = repositorioUsuarios.BuscarUsuarioPorId(idUsuario);

                if (usuario == null)
                {
                    throw new Exception("No se encontró el usuario seleccionado");
                }
                else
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

        public Usuario BuscarUsuarioConPerfilYAcciones(string nombreUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var usuario = repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);

                if (usuario != null)
                {
                    usuario.Permisos.Clear();

                    foreach (var accion in usuario.Acciones)
                    {
                        usuario.Permisos.Add(accion);
                    }

                    foreach (var grupo in usuario.Grupos.Where(g => g.EstadoGrupoId == 1))
                    {
                        var idsGruposVisitados = new HashSet<int>();
                        ArmarRamasComposite(grupo, context, idsGruposVisitados);
                        usuario.Permisos.Add(grupo);
                    }
                }
                return usuario;
            }
        }

        private void ArmarRamasComposite(Grupo grupo, Context context, HashSet<int> idsGruposVisitados = null)
        {
            if (idsGruposVisitados.Contains(grupo.GrupoId))
            {
                return;
            }

            idsGruposVisitados.Add(grupo.GrupoId);

            var repositorioGrupos = new RepositorioGrupos(context);

            grupo.Hijos.Clear();

            foreach (var accion in grupo.Acciones)
            {
                grupo.AgregarHijo(accion);
            }

            var gruposPadres = repositorioGrupos.ObtenerPadresDeGrupo(grupo.GrupoId);

            foreach (var padre in gruposPadres.Where(p => p.EstadoGrupoId == 1))
            {
                ArmarRamasComposite(padre, context, idsGruposVisitados);
                grupo.AgregarHijo(padre);
            }
        }

        public Usuario IniciarSesion(string nombreUsuario, string claveIngresada)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioBitacoras = new RepositorioBitacoras(context);

                Usuario usuarioLogueado = BuscarUsuarioConPerfilYAcciones(nombreUsuario);

                if (usuarioLogueado == null || !BCrypt.Net.BCrypt.Verify(claveIngresada, usuarioLogueado.Contraseña))
                {
                    return null;
                }

                if (usuarioLogueado.EstadoUsuarioId != 1)
                {
                    throw new Exception("El usuario se encuentra inactivo. Comuníquese con el administrador");
                }

                Sesion.Instancia.IniciarSesion(usuarioLogueado);

                var login = new BitacoraSesion
                {
                    UsuarioId = usuarioLogueado.UsuarioId,
                    FechaMovimiento = DateTime.Now,
                    TipoMovimientoId = 4
                };

                repositorioBitacoras.Agregar(login);

                return usuarioLogueado;
            }
        }

        public void CambiarContraseña(int usuarioId, string contraseñaActual, string claveNueva)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var usuario = repositorioUsuarios.BuscarUsuarioPorId(usuarioId);

                if (usuario == null)
                {
                    throw new Exception("No se encontró el usuario seleccionado");
                }

                if (!autenticador.VerificarContraseña(contraseñaActual, usuario.Contraseña))
                {
                    throw new Exception("La contraseña actual ingresada es incorrecta");
                }

                if (contraseñaActual == claveNueva)
                {
                    throw new Exception("La nueva contraseña debe ser diferente a la contraseña actual");
                }

                string hashNuevo = autenticador.HashContraseña(claveNueva);

                usuario.Contraseña = hashNuevo;
                repositorioUsuarios.Modificar(usuario);

                Sesion.Instancia.UsuarioLogueado.Contraseña = hashNuevo;
            }
        }

        public async Task RecuperarContraseña(string nombreUsuario, string mailUsuario)
        {
            using (var context = new Context())
            {
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioPersonas = new RepositorioPersonas(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                var usuario = repositorioUsuarios.BuscarUsuarioConPerfilYAcciones(nombreUsuario);

                if (usuario == null)
                {
                    throw new Exception("Los datos ingresados no coinciden con los registros");
                }

                var persona = repositorioPersonas.BuscarPersonaPorUsuarioId(usuario.UsuarioId);

                if (persona == null || string.IsNullOrWhiteSpace(persona.Mail) || !persona.Mail.Equals(mailUsuario.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Los datos ingresados no coinciden con los registros");
                }

                if (usuario.EstadoUsuarioId != 1)
                {
                    throw new Exception("El usuario se encuentra inactivo. Comuníquese con el administrador");
                }

                string nuevaContraseña = autenticador.GenerarContraseñaTemporal();
                usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(nuevaContraseña);

                repositorioUsuarios.Modificar(usuario);

                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                await servicioMail.EnviarEmailRecuperacion(persona.Mail, nuevaContraseña, configuracion.NombreClinica);
            }
        }

        public void CerrarSesion()
        {
            if (Sesion.Instancia.UsuarioLogueado != null)
            {
                using (var context = new Context())
                {
                    var repositorioBitacora = new RepositorioBitacoras(context);

                    var logout = new BitacoraSesion
                    {
                        UsuarioId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                        FechaMovimiento = DateTime.Now, 
                        TipoMovimientoId = 5
                    };

                    repositorioBitacora.Agregar(logout);
                }

                Sesion.Instancia.CerrarSesion();
            }
        }
    }
}
