using Entidades.Parámetros;
using Entidades.Personas;
using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraMedicos
    {
        public RepositorioMedicos repositorioMedicos = new RepositorioMedicos();
        public RepositorioEspecialidades repositorioEspecialidades = new RepositorioEspecialidades();

        private static ControladoraMedicos instancia;

        public static ControladoraMedicos Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraMedicos();
                }

                return instancia;
            }
        }

        public void RegistrarDatos(int idMedico, int matricula, List<int> idsSeleccionados)
        {
            var medico = repositorioMedicos.BuscarMedicoPorId(idMedico);
            medico.Matricula = matricula;
            medico.Especialidades = new List<Especialidad>();

            foreach (int id in idsSeleccionados)
            {
                Especialidad especialidad = repositorioEspecialidades.BuscarEspecialidadPorId(id);

                if (especialidad != null)
                {
                    medico.Especialidades.Add(especialidad);
                }
            }

            repositorioMedicos.Modificar(medico);
        }

        public IReadOnlyCollection<Medico> ListarMedicos()
        {
            return repositorioMedicos.Listar();
        }

        public Medico BuscarMedicoPorId(int idMedico)
        {
            return repositorioMedicos.BuscarMedicoPorId(idMedico);
        }

        public bool ValidarEspecialidadEnUso(int idEspecialidad)
        {
            return repositorioMedicos.EspecialidadTieneMedicosAsignados(idEspecialidad);
        }

        public IReadOnlyCollection<Medico> ListarMedicosConUsuario()
        {
            return repositorioMedicos.ListarMedicosConUsuarios();
        }

        public IReadOnlyCollection<Medico> ListarMedicosPorEspecialidad(int idEspecialidad)
        {
            return repositorioMedicos.ListarMedicosPorEspecialidad(idEspecialidad);
        }
    }
}
