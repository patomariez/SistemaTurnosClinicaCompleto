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

        public IReadOnlyCollection<Turno> Listar()
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Usuario)
                .Include(t => t.Especialidad)
                .ToList()
                .AsReadOnly();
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

        public void Eliminar(Turno turno)
        {
            context.Turnos.Remove(turno);
            context.SaveChanges();
        }

        public Turno BuscarTurnoPorId(int id)
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(t => t.Medico)
                    .ThenInclude(m => m.Usuario)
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
                         && t.EstadoTurnoId == 1)
                .ToList();

            bool hayChoque = turnosFuturosPendientes.Any(t =>
                TraducirDiaSemana(t.Fecha.DayOfWeek) == horarioAEliminar.Dia &&
                t.Hora >= horarioAEliminar.HoraInicio &&
                t.Hora < horarioAEliminar.HoraFin
            );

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

        public List<TimeOnly> ObtenerHorasOcupadas(int idMedico, DateOnly fecha)
        {
            return context.Turnos
                          .Include(t => t.EstadoTurno)
                          .Where(t => t.MedicoId == idMedico
                                   && t.Fecha == fecha
                                   && t.EstadoTurnoId != 3)
                          .Select(t => t.Hora)
                          .ToList();
        }

        public List<Turno> BuscarTurnosMedicoPorFecha(int idMedico, DateTime fechaSeleccionada)
        {
            return context.Turnos
                .Include(t => t.Paciente)
                    .ThenInclude(p => p.Usuario)
                .Include(t => t.Especialidad) 
                .Include(t => t.EstadoTurno)  
                .Include(t => t.Evolucion)
                .Where(t => t.MedicoId == idMedico && t.Fecha == DateOnly.FromDateTime(fechaSeleccionada))
                .OrderBy(t => t.Hora)
                .ToList();
        }

    }
}
