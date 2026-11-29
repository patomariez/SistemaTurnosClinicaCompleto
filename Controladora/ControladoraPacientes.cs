using Entidades.Parámetros;
using Entidades.Personas;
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

        public void RegistrarDatos(int idUsuario, int dni, DateOnly fechaNacimiento, string direccion, int idTipoSangre, int? idPlan, string historial)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                var repositorioTiposSanguineos = new RepositorioTiposSangre(context);
                var repositorioPlanes = new RepositorioPlanes(context);

                Paciente pacienteExistente = repositorioPacientes.BuscarPacientePorIdUsuario(idUsuario);

                if (pacienteExistente == null)
                {
                    Paciente pacienteNuevo = new Paciente();
                    pacienteNuevo.UsuarioId = idUsuario;
                    pacienteNuevo.DNI = dni;
                    pacienteNuevo.FechaNacimiento = fechaNacimiento;
                    pacienteNuevo.Direccion = direccion;
                    pacienteNuevo.TipoSangreId = idTipoSangre;
                    pacienteNuevo.PlanObraSocialId = idPlan;
                    pacienteNuevo.HistorialMedico = historial;

                    bool dniEnUso = repositorioPacientes.DniEnUso(pacienteNuevo);
                    if (dniEnUso)
                    {
                        throw new Exception($"El DNI {dni} ya se encuentra registrado en otro usuario del sistema");
                    }

                    repositorioPacientes.Agregar(pacienteNuevo);
                }
                else
                {
                    pacienteExistente.DNI = dni;
                    pacienteExistente.FechaNacimiento = fechaNacimiento;
                    pacienteExistente.Direccion = direccion;
                    pacienteExistente.TipoSangreId = idTipoSangre;
                    pacienteExistente.PlanObraSocialId = idPlan;
                    pacienteExistente.HistorialMedico = historial;

                    bool dniEnUso = repositorioPacientes.DniEnUso(pacienteExistente);
                    if (dniEnUso)
                    {
                        throw new Exception($"El DNI {dni} ya se encuentra registrado en otro usuario del sistema");
                    }

                    repositorioPacientes.Modificar(pacienteExistente);
                }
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

        public Paciente BuscarPacientePorId(int idPaciente)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.BuscarPacientePorId(idPaciente);
            }
        }

        public bool ValidarPlanEnUso(int idPlan)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.PlanTienePacientes(idPlan);
            }
        }

        public bool ValidarTipoSangreEnUso(int idTipo)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.TipoSangreTienePacientes(idTipo);
            }
        }
    }
}
