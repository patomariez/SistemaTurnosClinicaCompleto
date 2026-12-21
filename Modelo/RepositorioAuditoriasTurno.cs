using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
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

        public bool UsuarioTieneAuditorias(int usuarioId)
        {
            return context.Auditorias_Turnos.Any(a => a.UsuarioAuditoriaId == usuarioId);
        }

        public List<AuditoriaTurno> ObtenerAuditoriasPorRango(DateTime fechaInicio, DateTime fechaFin, int? idUsuario, int? idTipoMovimiento)
        {
            var query = context.Auditorias_Turnos
                .Include(a => a.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(a => a.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(a => a.Especialidad)
                .Include(a => a.EstadoTurno)
                .Include(a => a.UsuarioAuditoria)
                .Include(a => a.TipoMovimiento)
                .Where(a => a.FechaMovimientoAuditoria >= fechaInicio && a.FechaMovimientoAuditoria <= fechaFin)
                .AsQueryable();

            if (idUsuario.HasValue)
            {
                if (idUsuario.Value == -1)
                {
                    query = query.Where(a => a.UsuarioAuditoriaId == null);
                }
                else if (idUsuario.Value > 0)
                {
                    query = query.Where(a => a.UsuarioAuditoriaId == idUsuario.Value);
                }
            }

            if (idTipoMovimiento.HasValue && idTipoMovimiento.Value > 0)
            {
                query = query.Where(a => a.TipoMovimientoId == idTipoMovimiento.Value);
            }

            return query.ToList();
        }

        public bool TieneRecordatorioEnviado(int turnoId)
        {
            return context.Auditorias_Turnos.Any(a => a.TurnoId == turnoId && a.TipoMovimientoId == 6);
        }
    }
}
