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

        public void RegistrarDatos(int idPaciente, int dni, DateOnly fechaNacimiento, string direccion, int idTipoSangre, int idPlan, string historial)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                var paciente = repositorioPacientes.BuscarPacientePorId(idPaciente);
                paciente.DNI = dni;
                paciente.FechaNacimiento = fechaNacimiento;
                paciente.Direccion = direccion;
                paciente.TipoSangreId = idTipoSangre;
                paciente.PlanObraSocialId = idPlan;
                paciente.HistorialMedico = historial;

                repositorioPacientes.Modificar(paciente);
            }
        }

        public IReadOnlyCollection<Paciente> ListarPacientes()
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.Listar();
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

        public bool ValidarTipoEnUso(int idTipo)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                return repositorioPacientes.TipoSangreTienePacientes(idTipo);
            }
        }
    }
}
