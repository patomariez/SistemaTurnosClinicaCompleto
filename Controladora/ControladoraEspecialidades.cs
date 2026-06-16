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
        private RepositorioEspecialidades repositorioEspecialidades = new RepositorioEspecialidades();
        private RepositorioEstados repositorioEstados = new RepositorioEstados();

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
            Especialidad especialidadNueva = new Especialidad();
            especialidadNueva.Nombre = nombre;
            especialidadNueva.EstadoId = 1;

            repositorioEspecialidades.Agregar(especialidadNueva);
        }

        public void ModificarEspecialidad(int especialidadId, string nombre, int idEstado)
        {
            var especialidadExistente = repositorioEspecialidades.BuscarEspecialidadPorId(especialidadId);

            especialidadExistente.Nombre = nombre;
            especialidadExistente.EstadoId = idEstado;

            repositorioEspecialidades.Modificar(especialidadExistente);
        }

        public void EliminarEspecialidad(int idEspecialidad)
        {
            var especialidad = repositorioEspecialidades.BuscarEspecialidadPorId(idEspecialidad);

            repositorioEspecialidades.Eliminar(especialidad);
        }

        public IReadOnlyCollection<Especialidad> ListarEspecialidades()
        {
            return repositorioEspecialidades.Listar();
        }
    }
}
