using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosPaciente
    {
        private static ControladoraEstadosPaciente instancia;

        public static ControladoraEstadosPaciente Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosPaciente();
                }

                return instancia;
            }
        }

        public void AgregarEstadoPaciente(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosPaciente = new RepositorioEstadosPaciente(context);

                string nombreEstado = nombre.Trim();

                EstadoPaciente nuevoEstado = new EstadoPaciente();
                nuevoEstado.Nombre = nombreEstado;

                if (repositorioEstadosPaciente.EstadoPacienteRepetido(nuevoEstado))
                {
                    throw new Exception($"Ya existe un estado de paciente registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosPaciente.Agregar(nuevoEstado);
            }
        }

        public void ModificarEstadoPaciente(int idEstadoPaciente, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosPaciente = new RepositorioEstadosPaciente(context);

                var existente = repositorioEstadosPaciente.BuscarEstadoPacientePorId(idEstadoPaciente);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de paciente seleccionado");
                }

                string nombreEstado = nombre.Trim();

                existente.Nombre = nombreEstado;

                if (repositorioEstadosPaciente.EstadoPacienteRepetido(existente))
                {
                    throw new Exception($"Ya existe otro estado de paciente registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosPaciente.Modificar(existente);
            }
        }

        public void EliminarEstadoPaciente(int idEstadoPaciente)
        {
            using (var context = new Context())
            {
                var repositorioEstadosPaciente = new RepositorioEstadosPaciente(context);
                var repositorioPacientes = new RepositorioPacientes(context);

                var existente = repositorioEstadosPaciente.BuscarEstadoPacientePorId(idEstadoPaciente);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de paciente seleccionado");
                }

                if (idEstadoPaciente == 1 || idEstadoPaciente == 2)
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque es un estado base del sistema");
                }

                if (repositorioPacientes.EstadoPacienteEnUso(idEstadoPaciente))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene pacientes asociados");
                }

                repositorioEstadosPaciente.Eliminar(existente);
            }
        }

        public IReadOnlyCollection<EstadoPaciente> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosPaciente(context);
                return repositorioEstados.Listar();
            }
        }
    }

}
