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
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioHorariosAtencion = new RepositorioHorariosAtencion(context);

                var turnos = repositorioTurnos.ObtenerTurnosPorRango(desde, hasta, idEspecialidad, idMedico);
                var horarios = repositorioHorariosAtencion.Listar();

                var gruposPorMedico = turnos.GroupBy(t => new { t.MedicoId, Nombre = t.Medico.Usuario.NombreCompleto }).ToList();

                var resultado = new List<ReporteMedicoDTO>();

                foreach (var grupo in gruposPorMedico)
                {
                    int total = grupo.Count();
                    int atendidos = grupo.Count(t => t.EstadoTurnoId == 3);
                    int ausentes = grupo.Count(t => t.EstadoTurnoId == 4);
                    int cancelados = grupo.Count(t => t.EstadoTurnoId == 5);
                    int activos = grupo.Count(t => t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2);

                    int turnosNoCancelados = total - cancelados;

                    // % de turnos efectivamente atendidos sobre los no cancelados
                    double efectividad = turnosNoCancelados > 0 ? Math.Round((double)atendidos / turnosNoCancelados * 100, 1) : 0;

                    // % de ausentismo sobre el total agendado
                    double ausentismo = total > 0 ? Math.Round((double)ausentes / turnosNoCancelados * 100, 1) : 0;

                    // % de ocupación de su agenda disponible en el período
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

        public List<ReporteFranjaHorariaDTO> GenerarReportePorFranjaHoraria(DateOnly desde, DateOnly hasta, int? idEspecialidad)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);

                var turnos = repositorioTurnos.ObtenerTurnosPorRango(desde, hasta, idEspecialidad, null);

                if (!turnos.Any())
                {
                    return new List<ReporteFranjaHorariaDTO>();
                }

                int totalGeneral = turnos.Count;

                // Defino las franjas horarias
                var franjasBase = new List<(int Orden, string Nombre)>
                {
                    (1, "08:00 - 10:00"),
                    (2, "10:00 - 12:00"),
                    (3, "12:00 - 14:00"),
                    (4, "14:00 - 16:00"),
                    (5, "16:00 - 18:00"),
                    (6, "18:00 - 20:00")
                };

                var resultado = new List<ReporteFranjaHorariaDTO>();

                foreach (var franja in franjasBase)
                {
                    var turnosFranja = turnos.Where(t => ObtenerOrdenFranja(t.Hora) == franja.Orden).ToList();

                    int total = turnosFranja.Count;
                    int atendidos = turnosFranja.Count(t => t.EstadoTurnoId == 3);
                    int ausentes = turnosFranja.Count(t => t.EstadoTurnoId == 4);
                    int cancelados = turnosFranja.Count(t => t.EstadoTurnoId == 5);
                    int activos = turnosFranja.Count(t => t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2); // Pendiente o confirmado

                    int turnosNoCancelados = total - cancelados;

                    // Qué porcentaje del total de turnos de la clínica cae en esta franja
                    double participacionDemanda = totalGeneral > 0 ? Math.Round((double)total / totalGeneral * 100, 1) : 0;

                    double efectividad = turnosNoCancelados > 0 ? Math.Round((double)atendidos / turnosNoCancelados * 100, 1) : 0;

                    double ausentismo = total > 0 ? Math.Round((double)ausentes / total * 100, 1) : 0;

                    resultado.Add(new ReporteFranjaHorariaDTO
                    {
                        Orden = franja.Orden,
                        FranjaHoraria = franja.Nombre,
                        TotalTurnos = total,
                        Atendidos = atendidos,
                        Ausentes = ausentes,
                        Cancelados = cancelados,
                        PendientesOConfirmados = activos,
                        PorcentajeDemanda = participacionDemanda,
                        PorcentajeEfectividad = efectividad,
                        PorcentajeAusentismo = ausentismo
                    });
                }

                return resultado.OrderBy(r => r.Orden).ToList();
            }
        }

        private int ObtenerOrdenFranja(TimeOnly hora)
        {
            if (hora.Hour < 10)
            {
                return 1;      // 08:00 - 10:00
            }
            else if (hora.Hour < 12)
            {
                return 2;      // 10:00 - 12:00
            }
            else if (hora.Hour < 14)
            {
                return 3;      // 12:00 - 14:00
            }
            else if (hora.Hour < 16)
            {
                return 4;      // 14:00 - 16:00
            }
            else if (hora.Hour < 18)
            {
                return 5;      // 16:00 - 18:00
            }
            else
            {
                return 6;      // 18:00 - 20:00
            }
        }

        private int CalcularCapacidadAgenda(int idMedico, DateOnly desde, DateOnly hasta, IReadOnlyCollection<HorarioAtencion> horarios)
        {
            var horariosMedico = horarios.Where(h => h.MedicoId == idMedico).ToList();

            if (!horariosMedico.Any())
            {
                return 0;
            }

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

        public List<ReporteAuditoriaDTO> GenerarReporteAuditoria(DateOnly desde, DateOnly hasta, int? idUsuario, int? idTipoMovimiento)
        {
            // Cubrimos desde las 00:00:00 del día 'Desde' hasta las 23:59:59 del día 'Hasta'
            DateTime fechaInicio = desde.ToDateTime(TimeOnly.MinValue);
            DateTime fechaFin = hasta.ToDateTime(TimeOnly.MaxValue);

            using (var context = new Context())
            {
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioBitacoras = new RepositorioBitacoras(context);

                var auditoriasTurnos = repositorioAuditorias.ObtenerAuditoriasPorRango(fechaInicio, fechaFin, idUsuario, idTipoMovimiento);
                var bitacorasSesiones = repositorioBitacoras.ObtenerBitacorasPorRango(fechaInicio, fechaFin, idUsuario, idTipoMovimiento);

                var resultado = new List<ReporteAuditoriaDTO>();

                foreach (var a in auditoriasTurnos)
                {
                    string usuarioResponsable = a.UsuarioAuditoria != null ? a.UsuarioAuditoria.NombreUsuario : "SISTEMA";

                    string paciente = a.Paciente?.Usuario?.NombreCompleto ?? "N/A";
                    string medico = a.Medico?.Usuario?.NombreCompleto ?? "N/A";
                    string estado = a.EstadoTurno?.Nombre ?? "N/A";

                    resultado.Add(new ReporteAuditoriaDTO
                    {
                        FechaHoraMovimiento = a.FechaMovimientoAuditoria,
                        Modulo = "Turnos",
                        TipoMovimiento = a.TipoMovimiento.Nombre,
                        Usuario = usuarioResponsable,
                        Detalle = $"Turno #{a.TurnoId} ({a.Fecha:dd/MM/yyyy} {a.Hora:HH:mm}) - Pac: {paciente} | Méd: {medico} | Estado: {estado}"
                    });
                }

                foreach (var b in bitacorasSesiones)
                {
                    string tipoNombre = b.TipoMovimiento?.Nombre ?? "SESION";
                    string descripcion = tipoNombre == "LOGIN" ? "Inicio de sesión en el sistema" : tipoNombre == "LOGOUT" ? "Cierre de sesión en el sistema" : $"Movimiento de sesión: {tipoNombre}";

                    resultado.Add(new ReporteAuditoriaDTO
                    {
                        FechaHoraMovimiento = b.FechaMovimiento,
                        Modulo = "Sesiones",
                        TipoMovimiento = tipoNombre,
                        Usuario = b.Usuario?.NombreUsuario ?? "Desconocido",
                        Detalle = descripcion
                    });
                }

                return resultado
                    .OrderByDescending(r => r.FechaHoraMovimiento)
                    .ToList();
            }
        }
    }
}
