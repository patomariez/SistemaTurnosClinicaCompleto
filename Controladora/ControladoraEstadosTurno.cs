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
            using (var context = new Context())
            {
                var repositorioEstadosTurnos = new RepositorioEstadosTurno(context);
                return repositorioEstadosTurnos.Listar();
            }
        }

    }
}
