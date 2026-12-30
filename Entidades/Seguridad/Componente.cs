using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public abstract class Componente
    {
        public abstract bool TieneAcceso(int idAccion);
        public abstract bool TieneAccesoAFormulario(int formularioId);
    }
}
