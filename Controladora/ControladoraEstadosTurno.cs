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
    public class ControladoraEstadosTurno
    {
        private RepositorioEstadosTurnos repositorioEstadosTurnos = new RepositorioEstadosTurnos();
        private static ControladoraEstadosTurno instancia;

        public static ControladoraEstadosTurno Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosTurno();
                }

                return instancia;
            }
        }

        public IReadOnlyCollection<EstadoTurno> ListarEstadosTurno()
        {
            return repositorioEstadosTurnos.Listar();
        }

    }
}
