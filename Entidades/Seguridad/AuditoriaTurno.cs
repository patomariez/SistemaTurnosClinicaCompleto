using Entidades.Core;
using Entidades.Parámetros;
using Entidades.Personas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class AuditoriaTurno
    {
        public int AuditoriaTurnoId { get; set; }
        public Turno Turno { get; set; }
        public int TurnoId { get; set; }
        public Paciente Paciente { get; set; }
        public int PacienteId { get; set; }
        public Medico Medico { get; set; }
        public int MedicoId { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly Hora { get; set; }
        public Especialidad Especialidad { get; set; }
        public int EspecialidadId { get; set; }
        public EstadoTurno EstadoTurno { get; set; }
        public int EstadoTurnoId { get; set; }
        public Evolucion? Evolucion { get; set; }
        public int? EvolucionId { get; set; }
        public Usuario? UsuarioAuditoria { get; set; }
        public int? UsuarioAuditoriaId { get; set; }
        public DateTime FechaMovimientoAuditoria { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
        public int TipoMovimientoId { get; set; }
    }
}
