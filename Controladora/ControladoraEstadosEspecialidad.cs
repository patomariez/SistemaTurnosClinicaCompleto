using Entidades.Core;
using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosEspecialidad
    {
        private static ControladoraEstadosEspecialidad instancia;

        public static ControladoraEstadosEspecialidad Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosEspecialidad();
                }

                return instancia;
            }
        }

        public void AgregarEstadoEspecialidad(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosEspecialidad = new RepositorioEstadosEspecialidad(context);

                string nombreEstado = nombre.Trim();

                EstadoEspecialidad nuevoEstado = new EstadoEspecialidad();
                nuevoEstado.Nombre = nombreEstado;

                if (repositorioEstadosEspecialidad.EstadoEspecialidadRepetido(nuevoEstado))
                {
                    throw new Exception($"Ya existe un estado de especialidad registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosEspecialidad.Agregar(nuevoEstado);
            }
        }

        public void ModificarEstadoEspecialidad(int idEstadoEspecialidad, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosEspecialidad = new RepositorioEstadosEspecialidad(context);

                var existente = repositorioEstadosEspecialidad.BuscarEstadoPorId(idEstadoEspecialidad);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de especialidad seleccionado");
                }

                string nombreEstado = nombre.Trim();

                existente.Nombre = nombreEstado;

                if (repositorioEstadosEspecialidad.EstadoEspecialidadRepetido(existente))
                {
                    throw new Exception($"Ya existe otro estado de especialidad registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosEspecialidad.Modificar(existente);
            }
        }

        public void EliminarEstadoEspecialidad(int idEstadoEspecialidad)
        {
            using (var context = new Context())
            {
                var repositorioEstadosEspecialidad = new RepositorioEstadosEspecialidad(context);
                var repositorioEspecialidades = new RepositorioEspecialidades(context);

                var existente = repositorioEstadosEspecialidad.BuscarEstadoPorId(idEstadoEspecialidad);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de especialidad seleccionado");
                }

                if (idEstadoEspecialidad == 1 || idEstadoEspecialidad == 2)
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque es un estado base del sistema");
                }

                if (repositorioEspecialidades.EstadoEspecialidadEnUso(idEstadoEspecialidad))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene especialidades asociadas");
                }

                repositorioEstadosEspecialidad.Eliminar(existente);
            }
        }

        public IReadOnlyCollection<EstadoEspecialidad> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosEspecialidad(context);
                return repositorioEstados.Listar();
            }
        }
    }
}
