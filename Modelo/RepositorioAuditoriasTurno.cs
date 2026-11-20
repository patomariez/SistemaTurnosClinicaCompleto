using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioAuditoriasTurno
    {
        private Context context;

        public RepositorioAuditoriasTurno(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(AuditoriaTurno auditoria)
        {
            context.Auditorias_Turnos.Add(auditoria);
            context.SaveChanges();
        }

        public bool TipoMovimientoEnUso(int idTipoMovimiento)
        {
            return context.Auditorias_Turnos.Any(a => a.TipoMovimientoId == idTipoMovimiento);
        }

        public bool EstadoTurnoEnUso(int idEstadoTurno)
        {
            return context.Auditorias_Turnos.Any(a => a.EstadoTurnoId == idEstadoTurno);
        }

    }
}
