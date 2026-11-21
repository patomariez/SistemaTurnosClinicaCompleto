using Entidades.Core;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraReportes
    {
        private static ControladoraReportes instancia;

        public static ControladoraReportes Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ControladoraReportes();
                }

                return instancia;
            }
        }

        public List<ReporteMedicoDTO> GenerarReportePorMedico(DateOnly desde, DateOnly hasta, int? idEspecialidad, int? idMedico)
        {
            using (var context = new Context())
            {
                if (desde > hasta)
                {
                    throw new Exception("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'");
                }

                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioHorariosAtencion = new RepositorioHorariosAtencion(context);

                // 1. Traemos los turnos filtrados del período
                var turnos = repositorioTurnos.ObtenerTurnosPorRango(desde, hasta, idEspecialidad, idMedico);

                // 2. Traemos todos los horarios de atención configurados para calcular la ocupación real de agenda
                var horarios = repositorioHorariosAtencion.Listar();

                // 3. Agrupamos los turnos por médico
                var gruposPorMedico = turnos
                    .GroupBy(t => new { t.MedicoId, Nombre = t.Medico.Usuario.NombreCompleto })
                    .ToList();

                var resultado = new List<ReporteMedicoDTO>();

                foreach (var grupo in gruposPorMedico)
                {
                    int total = grupo.Count();
                    int atendidos = grupo.Count(t => t.EstadoTurnoId == 3);
                    int ausentes = grupo.Count(t => t.EstadoTurnoId == 4);
                    int cancelados = grupo.Count(t => t.EstadoTurnoId == 5);
                    int activos = grupo.Count(t => t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2);

                    int turnosNoCancelados = total - cancelados;

                    // Indicador 1: % de turnos efectivamente atendidos sobre los no cancelados
                    double efectividad = turnosNoCancelados > 0 ? Math.Round((double)atendidos / turnosNoCancelados * 100, 1) : 0;

                    // Indicador 2: % de ausentismo sobre el total agendado
                    double ausentismo = total > 0 ? Math.Round((double)ausentes / total * 100, 1) : 0;

                    // Indicador 3: % de ocupación de su agenda disponible en el período
                    int capacidadTurnos = CalcularCapacidadAgenda(grupo.Key.MedicoId, desde, hasta, horarios);
                    double ocupacion = capacidadTurnos > 0 ? Math.Round((double)turnosNoCancelados / capacidadTurnos * 100, 1) : 0;

                    resultado.Add(new ReporteMedicoDTO
                    {
                        MedicoId = grupo.Key.MedicoId,
                        NombreMedico = grupo.Key.Nombre,
                        TotalTurnos = total,
                        Atendidos = atendidos,
                        Ausentes = ausentes,
                        Cancelados = cancelados,
                        PendientesOConfirmados = activos,
                        PorcentajeEfectividad = efectividad,
                        PorcentajeAusentismo = ausentismo,
                        PorcentajeOcupacion = ocupacion
                    });
                }

                return resultado.OrderByDescending(r => r.TotalTurnos).ToList();
            }
        }

        private int CalcularCapacidadAgenda(int idMedico, DateOnly desde, DateOnly hasta, IReadOnlyCollection<HorarioAtencion> horarios)
        {
            var horariosMedico = horarios.Where(h => h.MedicoId == idMedico).ToList();
            if (!horariosMedico.Any()) return 0;

            int capacidadTotal = 0;

            for (DateOnly fecha = desde; fecha <= hasta; fecha = fecha.AddDays(1))
            {
                string diaSemana = TraducirDiaSemana(fecha.DayOfWeek);
                var bloquesDelDia = horariosMedico.Where(h => h.Dia == diaSemana);

                foreach (var bloque in bloquesDelDia)
                {
                    double minutos = (bloque.HoraFin - bloque.HoraInicio).TotalMinutes;
                    if (minutos > 0)
                    {
                        capacidadTotal += (int)(minutos / 15);
                    }
                }
            }

            return capacidadTotal;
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
    }
}
