using Entidades.Personas;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraPersonas
    {
        private static ControladoraPersonas instancia;

        public static ControladoraPersonas Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraPersonas();
                }

                return instancia;
            }
        }

        public Persona BuscarPersonaPorUsuarioId(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioPersonas = new RepositorioPersonas(context);
                return repositorioPersonas.BuscarPersonaPorUsuarioId(idUsuario);
            }
        }

    }
}
