using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraFormularios
    {
        private RepositorioFormularios repositorioFormularios = new RepositorioFormularios();

        private static ControladoraFormularios instancia;

        public static ControladoraFormularios Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraFormularios();
                }

                return instancia;
            }
        }

        public IReadOnlyCollection<Formulario> ListarFormularios()
        {
            return repositorioFormularios.Listar();
        }

        public IReadOnlyCollection<Formulario> ListarFormulariosPorModulo (int idModulo)
        {
            return repositorioFormularios.ListarFormulariosPorModulo(idModulo);
        }
    }
}
