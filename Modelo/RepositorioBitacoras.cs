using Entidades.Core;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioBitacoras
    {
        private Context context;

        public RepositorioBitacoras(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(BitacoraSesion bitacora)
        {
            context.Bitacoras_Sesiones.Add(bitacora);
            context.SaveChanges();
        }

        public bool TipoMovimientoEnUso(int idTipoMovimiento)
        {
            return context.Bitacoras_Sesiones.Any(b => b.TipoMovimientoId == idTipoMovimiento);
        }

    }
}
