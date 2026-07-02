using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosUsuario
    {
        private static ControladoraEstadosUsuario instancia;

        public static ControladoraEstadosUsuario Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosUsuario();
                }

                return instancia;
            }
        }

        public IReadOnlyCollection<EstadoUsuario> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosUsuario(context);
                return repositorioEstados.Listar();
            }
        }
    }
}
