using Entidades.Core;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraRecetas
    {
        private static ControladoraRecetas instancia;

        public static ControladoraRecetas Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraRecetas();
                }

                return instancia;
            }
        }

        public Receta BuscarRecetaPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioRecetas = new RepositorioRecetas(context);
                return repositorioRecetas.BuscarRecetaPorId(id);
            }
        }
    }
}
