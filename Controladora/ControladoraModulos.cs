using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraModulos
    {
        private RepositorioModulos repositorioModulos = new RepositorioModulos();

        private static ControladoraModulos instancia;

        public static ControladoraModulos Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraModulos();
                }

                return instancia;
            }
        }

        public IReadOnlyCollection<Modulo> ListarModulos()
        {
            return repositorioModulos.Listar();
        }
    }
}
