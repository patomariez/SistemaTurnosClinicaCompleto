using Entidades.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioTurnos
    {
        private Context context;

        public RepositorioTurnos(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Turno turno)
        {
            context.Turnos.Add(turno);
            context.SaveChanges();
        }

        public void Modificar(Turno turno)
        {
            context.Turnos.Update(turno);
            context.SaveChanges();
        }

        public IReadOnlyCollection<Turno> Listar()
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .ToList()
                .AsReadOnly();
        }


        public Turno BuscarTurnoPorId(int id)
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .FirstOrDefault(t => t.TurnoId == id);
        }

        public bool TieneTurnosPendientes(HorarioAtencion horarioAEliminar)
        {
            DateOnly fechaHoy = DateOnly.FromDateTime(DateTime.Today);
            var turnosFuturosPendientes = context.Turnos
                .Include(t => t.EstadoTurno)
                .Where(t => t.MedicoId == horarioAEliminar.MedicoId
                         && t.Fecha >= fechaHoy
                         && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2))
                .ToList();

            bool hayChoque = turnosFuturosPendientes.Any(t =>
            {
                int duracion = t.DuracionMinutos;
                TimeOnly finTurno = t.Hora.AddMinutes(duracion);

                return TraducirDiaSemana(t.Fecha.DayOfWeek) == horarioAEliminar.Dia && t.Hora < horarioAEliminar.HoraFin && finTurno > horarioAEliminar.HoraInicio;
            });

            return hayChoque;
        }

        private string TraducirDiaSemana(DayOfWeek diaIngles)
        {
            switch (diaIngles)
            {
                case DayOfWeek.Monday: return "Lunes";
                case DayOfWeek.Tuesday: return "Martes";
                case DayOfWeek.Wednesday: return "Miercoles";
                case DayOfWeek.Thursday: return "Jueves";
                case DayOfWeek.Friday: return "Viernes";
                case DayOfWeek.Saturday: return "Sabado";
                case DayOfWeek.Sunday: return "Domingo";
                default: return "";
            }
        }

        public List<(TimeOnly Inicio, TimeOnly Fin)> ObtenerRangosOcupados(int idMedico, DateOnly fecha)
        {
            return context.Turnos
                .Where(t => t.MedicoId == idMedico && t.Fecha == fecha && (t.EstadoTurnoId != 5 && t.EstadoTurnoId != 9))
                .Select(t => new { t.Hora, t.DuracionMinutos })
                .ToList()
                .Select(t => (t.Hora, t.Hora.AddMinutes(t.DuracionMinutos)))
                .ToList();
        }

        public List<Turno> BuscarTurnosMedicoPorFecha(int idMedico, DateTime fechaSeleccionada)
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .Include(t => t.Evolucion)
                .Where(t => t.MedicoId == idMedico && t.Fecha == DateOnly.FromDateTime(fechaSeleccionada) && (t.EstadoTurnoId != 5 && t.EstadoTurnoId != 9))
                .OrderBy(t => t.Hora)
                .ToList();
        }

        public bool TieneTurnosActivosPorEspecialidad(int idEspecialidad)
        {
            // Estado 1 = Pendiente, Estado 2 = Confirmado
            return context.Turnos.Any(t => t.EspecialidadId == idEspecialidad && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2));
        }

        public bool TieneTurnosHistoricosPorEspecialidad(int idEspecialidad)
        {
            return context.Turnos.Any(t => t.EspecialidadId == idEspecialidad);
        }

        public bool MedicoTieneTurnoEnFechaYHora(int idMedico, DateOnly fecha, TimeOnly hora, int duracionMinutos, int? idTurnoExcluir = null)
        {
            TimeOnly horaFinNueva = hora.AddMinutes(duracionMinutos);

            return context.Turnos
                .Where(t => t.MedicoId == idMedico && t.Fecha == fecha && (t.EstadoTurnoId != 5 && t.EstadoTurnoId != 9) &&
                       (!idTurnoExcluir.HasValue || t.TurnoId != idTurnoExcluir.Value))
                .Select(t => new { t.Hora, t.DuracionMinutos })
                .ToList()
                .Any(t =>
                {
                    TimeOnly finExistente = t.Hora.AddMinutes(t.DuracionMinutos);
                    return hora < finExistente && horaFinNueva > t.Hora;
                });
        }

        public bool PacienteTieneTurnoEnFechaYHora(int idPaciente, DateOnly fecha, TimeOnly hora, int duracionMinutos, int? idTurnoExcluir = null)
        {
            TimeOnly horaFinNueva = hora.AddMinutes(duracionMinutos);

            return context.Turnos
                .Where(t => t.PacienteId == idPaciente && t.Fecha == fecha && (t.EstadoTurnoId != 5 && t.EstadoTurnoId != 9) &&
                       (!idTurnoExcluir.HasValue || t.TurnoId != idTurnoExcluir.Value))
                .Select(t => new { t.Hora, t.DuracionMinutos })
                .ToList()
                .Any(t =>
                {
                    TimeOnly finExistente = t.Hora.AddMinutes(t.DuracionMinutos);
                    return hora < finExistente && horaFinNueva > t.Hora;
                });
        }

        public bool EstadoTurnoEnUso(int idEstadoTurno)
        {
            return context.Turnos.Any(t => t.EstadoTurnoId == idEstadoTurno);
        }

        public List<Turno> ObtenerTurnosPorRango(DateOnly desde, DateOnly hasta, int? idEspecialidad = null, int? idMedico = null)
        {
            var query = context.Turnos
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .Where(t => t.Fecha >= desde && t.Fecha <= hasta)
                .AsQueryable();

            if (idEspecialidad.HasValue && idEspecialidad.Value > 0)
            {
                query = query.Where(t => t.EspecialidadId == idEspecialidad.Value);
            }

            if (idMedico.HasValue && idMedico.Value > 0)
            {
                query = query.Where(t => t.MedicoId == idMedico.Value);
            }

            return query.ToList();
        }

        public List<Turno> ObtenerTurnosPendientesProximos()
        {
            DateOnly ayer = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));

            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(t => t.Especialidad)
                .Where(t => t.EstadoTurnoId == 1 && t.Fecha >= ayer)
                .ToList();
        }

        public IReadOnlyCollection<Turno> ListarTurnosPendientesPorPaciente(int idPaciente)
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .Where(t => t.PacienteId == idPaciente && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2 || t.EstadoTurnoId == 6))
                .ToList();
        }

        public Turno? ObtenerProximoTurnoPaciente(int idPaciente)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Now);
            var horaActual = TimeOnly.FromDateTime(DateTime.Now);

            return context.Turnos
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .Where(t => t.PacienteId == idPaciente && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2) && (t.Fecha >= hoy))
                .OrderBy(t => t.Fecha)
                .ThenBy(t => t.Hora)
                .FirstOrDefault();
        }

        public Turno? ObtenerProximoTurnoMedico(int idMedico)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Now);
            var horaActual = TimeOnly.FromDateTime(DateTime.Now);

            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Persona)
                .Include(t => t.Especialidad)
                .Include(t => t.EstadoTurno)
                .Where(t => t.MedicoId == idMedico && t.EstadoTurnoId == 2 && (t.Fecha >= hoy))
                .OrderBy(t => t.Fecha)
                .ThenBy(t => t.Hora)
                .FirstOrDefault();
        }

        public (int TotalActivos, int Confirmados, int Pendientes) ObtenerResumenTurnosHoy()
        {
            var hoy = DateOnly.FromDateTime(DateTime.Now);

            var turnosHoy = context.Turnos
                .Where(t => t.Fecha == hoy && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2))
                .Select(t => t.EstadoTurnoId)
                .ToList();

            int confirmados = turnosHoy.Count(id => id == 2);
            int pendientes = turnosHoy.Count(id => id == 1);

            return (turnosHoy.Count, confirmados, pendientes);
        }

        public bool PacienteTieneTurnosActivos(int idPaciente)
        {
            return context.Turnos.Any(t => t.PacienteId == idPaciente && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2));
        }

        public bool MedicoTieneTurnosActivos(int idMedico)
        {
            return context.Turnos.Any(t => t.MedicoId == idMedico && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2));
        }

        public bool PersonaTieneAlgunTurno(int personaId)
        {
            return context.Turnos.Any(t => t.Paciente.PersonaId == personaId || t.Medico.PersonaId == personaId);
        }
    }
}
