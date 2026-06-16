using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstados
    {
        private RepositorioEstados repositorioEstados = new RepositorioEstados();
        private static ControladoraEstados instancia;

        public static ControladoraEstados Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstados();
                }

                return instancia;
            }
        }

        public IReadOnlyCollection<Estado> ListarEstados()
        {
            return repositorioEstados.Listar();
        }
    }
}
