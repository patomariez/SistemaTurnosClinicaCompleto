using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosGrupo
    {
        private Context context;

        public RepositorioEstadosGrupo(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoGrupo> Listar()
        {
            return context.Estados_Grupo.ToList().AsReadOnly();
        }
    }
}
