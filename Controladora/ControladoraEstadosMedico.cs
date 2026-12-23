using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosMedico
    {
        private static ControladoraEstadosMedico instancia;

        public static ControladoraEstadosMedico Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosMedico();
                }

                return instancia;
            }
        }

        public void AgregarEstadoMedico(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosMedico = new RepositorioEstadosMedico(context);

                string nombreEstado = nombre.Trim();

                EstadoMedico nuevoEstado = new EstadoMedico();
                nuevoEstado.Nombre = nombreEstado;

                if (repositorioEstadosMedico.EstadoMedicoRepetido(nuevoEstado))
                {
                    throw new Exception($"Ya existe un estado de médico registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosMedico.Agregar(nuevoEstado);
            }
        }

        public void ModificarEstadoMedico(int idEstadoMedico, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosMedico = new RepositorioEstadosMedico(context);

                var existente = repositorioEstadosMedico.BuscarEstadoMedicoPorId(idEstadoMedico);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de médico seleccionado");
                }

                string nombreEstado = nombre.Trim();

                existente.Nombre = nombreEstado;

                if (repositorioEstadosMedico.EstadoMedicoRepetido(existente))
                {
                    throw new Exception($"Ya existe otro estado de médico registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosMedico.Modificar(existente);
            }
        }

        public void EliminarEstadoMedico(int idEstadoMedico)
        {
            using (var context = new Context())
            {
                var repositorioEstadosMedico = new RepositorioEstadosMedico(context);
                var repositorioMedicos = new RepositorioMedicos(context);

                var existente = repositorioEstadosMedico.BuscarEstadoMedicoPorId(idEstadoMedico);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de médico seleccionado");
                }

                if (idEstadoMedico == 1 || idEstadoMedico == 2)
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque es un estado base del sistema");
                }

                if (repositorioMedicos.EstadoMedicoEnUso(idEstadoMedico))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene médicos asociados");
                }

                repositorioEstadosMedico.Eliminar(existente);
            }
        }

        public IReadOnlyCollection<EstadoMedico> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosMedico(context);
                return repositorioEstados.Listar();
            }
        }
    }

}
