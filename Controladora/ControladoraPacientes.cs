using Entidades.Parámetros;
using Entidades.Personas;
using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraPacientes
    {
        private static ControladoraPacientes instancia;

        public static ControladoraPacientes Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraPacientes();
                }

                return instancia;
            }
        }

        public void RegistrarDatos(int idUsuario, int dni, DateOnly fechaNacimiento, string direccion, int idTipoSangre, int? idPlan, string historial, int idEstadoPaciente = 1)
        {
            using (var context = new Context())
            {
                var repositorioPersonas = new RepositorioPersonas(context);
                var repositorioPacientes = new RepositorioPacientes(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                var persona = repositorioPersonas.BuscarPersonaPorUsuarioId(idUsuario);
                if (persona == null)
                {
                    throw new Exception("No se encontró el perfil personal asociado al usuario seleccionado");
                }

                persona.Dni = dni;

                if (repositorioPersonas.DniRepetido(persona))
                {
                    throw new Exception($"El DNI {dni} ya se encuentra registrado en otra persona del sistema");
                }

                repositorioPersonas.Modificar(persona);

                Paciente pacienteExistente = repositorioPacientes.BuscarPacientePorIdUsuario(idUsuario);

                if (pacienteExistente == null)
                {
                    Paciente pacienteNuevo = new Paciente();
                    pacienteNuevo.PersonaId = persona.PersonaId;
                    pacienteNuevo.FechaNacimiento = fechaNacimiento;
                    pacienteNuevo.Direccion = direccion;
                    pacienteNuevo.TipoSangreId = idTipoSangre;
                    pacienteNuevo.PlanObraSocialId = idPlan;
                    pacienteNuevo.HistorialMedico = historial;
                    pacienteNuevo.EstadoPacienteId = idEstadoPaciente;

                    repositorioPacientes.Agregar(pacienteNuevo);
                }
                else
                {
                    if (idEstadoPaciente == 2 && repositorioTurnos.PacienteTieneTurnosActivos(pacienteExistente.PacienteId))
                    {
                        throw new Exception("No se puede pasar el paciente a estado Inactivo porque tiene turnos pendientes o confirmados");
                    }

                    pacienteExistente.FechaNacimiento = fechaNacimiento;
                    pacienteExistente.Direccion = direccion;
                    pacienteExistente.TipoSangreId = idTipoSangre;
                    pacienteExistente.PlanObraSocialId = idPlan;
                    pacienteExistente.HistorialMedico = historial;
                    pacienteExistente.EstadoPacienteId = idEstadoPaciente;

                    repositorioPacientes.Modificar(pacienteExistente);
                }
            }
        }

        public void RegistrarDatosPorPacienteId(int idPaciente, int dni, DateOnly fechaNacimiento, string direccion, int idTipoSangre, int? idPlan, string historial, int estadoPacienteId = 1)
        {
            using (var context = new Context())
            {
                var repositorioPersonas = new RepositorioPersonas(context);
                var repositorioPacientes = new RepositorioPacientes(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                Paciente pacienteExistente = repositorioPacientes.BuscarPacientePorId(idPaciente);
                if (pacienteExistente == null || pacienteExistente.Persona == null)
                {
                    throw new Exception("No se encontró el paciente seleccionado en el sistema");
                }

                var persona = pacienteExistente.Persona;
                persona.Dni = dni;

                if (repositorioPersonas.DniRepetido(persona))
                {
                    throw new Exception($"El DNI {dni} ya se encuentra registrado en otra persona del sistema");
                }

                repositorioPersonas.Modificar(persona);

                if (estadoPacienteId == 2 && repositorioTurnos.PacienteTieneTurnosActivos(pacienteExistente.PacienteId))
                {
                    throw new Exception("No se puede pasar el paciente a estado Inactivo porque tiene turnos pendientes o confirmados");
                }

                pacienteExistente.FechaNacimiento = fechaNacimiento;
                pacienteExistente.Direccion = direccion;
                pacienteExistente.TipoSangreId = idTipoSangre;
                pacienteExistente.PlanObraSocialId = idPlan;
                pacienteExistente.HistorialMedico = historial;
                pacienteExistente.EstadoPacienteId = estadoPacienteId;

                repositorioPacientes.Modificar(pacienteExistente);
            }
        }

        public Paciente RegistrarPacienteSinUsuario(int dni, string nombre, string apellido, long? telefono, string? mail, int? idPlan)
        {
            using (var context = new Context())
            {
                var repositorioPersonas = new RepositorioPersonas(context);
                var repositorioPacientes = new RepositorioPacientes(context);

                var personaExistente = repositorioPersonas.BuscarPersonaPorDni(dni);
                int personaId;

                if (personaExistente != null)
                {
                    if (personaExistente.Paciente != null)
                    {
                        throw new Exception($"Ya existe un paciente registrado con el DNI {dni} ({personaExistente.NombreCompleto})");
                    }

                    personaId = personaExistente.PersonaId;
                }
                else
                {
                    Persona personaNueva = new Persona
                    {
                        Dni = dni,
                        Nombre = nombre.Trim(),
                        Apellido = apellido.Trim(),
                        Telefono = telefono,
                        Mail = string.IsNullOrWhiteSpace(mail) ? null : mail.Trim(),
                        UsuarioId = null
                    };

                    if (repositorioPersonas.MailRepetido(personaNueva))
                    {
                        throw new Exception("Ya existe otra persona registrada con ese correo electrónico");
                    }

                    repositorioPersonas.Agregar(personaNueva);
                    personaId = personaNueva.PersonaId;
                }

                Paciente pacienteNuevo = new Paciente
                {
                    PersonaId = personaId,
                    PlanObraSocialId = idPlan,
                    EstadoPacienteId = 1
                };

                repositorioPacientes.Agregar(pacienteNuevo);

                return repositorioPacientes.BuscarPacientePorId(pacienteNuevo.PacienteId);
            }
        }

        public Paciente BuscarPacientePorId(int idPaciente)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.BuscarPacientePorId(idPaciente);
            }
        }

        public IReadOnlyCollection<Paciente> ListarPacientesActivos()
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.ListarActivosConUsuario();
            }
        }

        public IReadOnlyCollection<Paciente> ListarPacientesConUsuario()
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.ListarPacientesConUsuarios();
            }

        }

        public Paciente BuscarPacientePorIdUsuario(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.BuscarPacientePorIdUsuario(idUsuario);
            }
        }
    }
}
