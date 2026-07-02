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
