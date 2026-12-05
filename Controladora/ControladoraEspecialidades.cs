using Entidades.Parámetros;
using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEspecialidades
    {
        private static ControladoraEspecialidades instancia;

        public static ControladoraEspecialidades Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEspecialidades();
                }

                return instancia;
            }
        }

        public void AgregarEspecialidad(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEspecialidades = new RepositorioEspecialidades(context);

                Especialidad especialidadNueva = new Especialidad();
                especialidadNueva.Nombre = nombre;
                especialidadNueva.EstadoEspecialidadId = 1;

                bool especialidadRepetida = repositorioEspecialidades.EspecialidadRepetida(especialidadNueva);

                if (especialidadRepetida)
                {
                    throw new Exception($"La especialidad '{especialidadNueva.Nombre.Trim()}' ya se encuentra registrada");
                }

                repositorioEspecialidades.Agregar(especialidadNueva);
            }
        }

        public void ModificarEspecialidad(int especialidadId, string nombre, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioEspecialidades = new RepositorioEspecialidades(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                var especialidadExistente = repositorioEspecialidades.BuscarEspecialidadPorId(especialidadId);

                if (especialidadExistente == null)
                {
                    throw new Exception("No se encontró la especialidad seleccionada");
                }

                especialidadExistente.Nombre = nombre;
                especialidadExistente.EstadoEspecialidadId = idEstado;

                bool especialidadRepetida = repositorioEspecialidades.EspecialidadRepetida(especialidadExistente);

                if (especialidadRepetida)
                {
                    throw new Exception($"La especialidad '{especialidadExistente.Nombre.Trim()}' ya se encuentra registrada");
                }

                if (especialidadExistente.EstadoEspecialidadId == 2)
                {
                    if (repositorioTurnos.TieneTurnosActivosPorEspecialidad(especialidadExistente.EspecialidadId))
                    {
                        throw new Exception("No se puede inactivar la especialidad porque tiene turnos pendientes o confirmados asociados");
                    }
                }

                repositorioEspecialidades.Modificar(especialidadExistente);
            }
        }

        public void EliminarEspecialidad(int idEspecialidad)
        {
            using (var context = new Context())
            {
                var repositorioEspecialidades = new RepositorioEspecialidades(context);
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioMedicos = new RepositorioMedicos(context);

                var especialidad = repositorioEspecialidades.BuscarEspecialidadPorId(idEspecialidad);

                if (especialidad == null)
                {
                    throw new Exception("No se encontró la especialidad seleccionada");
                }

                if (repositorioMedicos.EspecialidadTieneMedicosAsignados(especialidad.EspecialidadId))
                {
                    throw new Exception("No se puede eliminar la especialidad porque hay médicos que la tienen asignada");
                }

                if (repositorioTurnos.TieneTurnosHistoricosPorEspecialidad(especialidad.EspecialidadId))
                {
                    throw new Exception("No se puede eliminar la especialidad porque existen turnos registrados con ella. Puede cambiar su estado a Inactivo");
                }

                repositorioEspecialidades.Eliminar(especialidad);
            }
        }

        public IReadOnlyCollection<Especialidad> ListarEspecialidades()
        {
            using (var context = new Context())
            {
                var repositorioEspecialidades = new RepositorioEspecialidades(context);
                return repositorioEspecialidades.Listar();
            }
        }

        public IReadOnlyCollection<Especialidad> ListarEspecialidadesActivas()
        {
            using (var context = new Context())
            {
                var repositorioEspecialidades = new RepositorioEspecialidades(context);
                return repositorioEspecialidades.ListarActivas();
            }
        }

        public Especialidad BuscarEspecialidadPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioEspecialidades = new RepositorioEspecialidades(context);
                return repositorioEspecialidades.BuscarEspecialidadPorId(id);
            }
        }
    }
}
