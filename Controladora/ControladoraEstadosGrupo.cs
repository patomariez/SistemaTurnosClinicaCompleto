using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosGrupo
    {
        private static ControladoraEstadosGrupo instancia;

        public static ControladoraEstadosGrupo Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosGrupo();
                }

                return instancia;
            }
        }

        public IReadOnlyCollection<EstadoGrupo> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosGrupo(context);
                return repositorioEstados.Listar();
            }
        }
    }
}
