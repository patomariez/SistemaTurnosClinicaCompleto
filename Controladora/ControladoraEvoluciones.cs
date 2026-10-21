using Entidades.Core;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEvoluciones
    {
        private static ControladoraEvoluciones instancia;

        public static ControladoraEvoluciones Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEvoluciones();
                }

                return instancia;
            }
        }

        public void AgregarEvolucion(Evolucion evolucion)
        {
            using (var context = new Context())
            {
                var repositorioEvoluciones = new RepositorioEvoluciones(context);
                repositorioEvoluciones.Agregar(evolucion);
            }
        }

        public Evolucion BuscarEvolucionPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioEvoluciones = new RepositorioEvoluciones(context);
                return repositorioEvoluciones.BuscarEvolucionPorId(id);
            }
        }

        public List<Evolucion> ObtenerEvolucionesPorIdPaciente(int idPaciente)
        {
            using (var context = new Context())
            {
                var repositorioEvoluciones = new RepositorioEvoluciones(context);
                return repositorioEvoluciones.ObtenerEvolucionesPorIdPaciente(idPaciente);
            }
        }
    }
}
