using Entidades.Core;
using Entidades.Seguridad;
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
                    double ausentismo = turnosNoCancelados > 0 ? Math.Round((double)ausentes / turnosNoCancelados * 100, 1) : 0;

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
                    (1, "Antes de 10:00"),
                    (2, "10:00 - 12:00"),
                    (3, "12:00 - 14:00"),
                    (4, "14:00 - 16:00"),
                    (5, "16:00 - 18:00"),
                    (6, "18:00 en adelante")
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

                    double ausentismo = turnosNoCancelados > 0 ? Math.Round((double)ausentes / turnosNoCancelados * 100, 1) : 0;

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

        public List<ReporteAuditoriaDTO> GenerarReporteAuditoria(DateOnly desde, DateOnly hasta, int? idUsuario, int? idTipoMovimiento, int? idTurno)
        {
            // Cubrimos desde las 00:00:00 del día 'Desde' hasta las 23:59:59 del día 'Hasta'
            DateTime fechaInicio = desde.ToDateTime(TimeOnly.MinValue);
            DateTime fechaFin = hasta.ToDateTime(TimeOnly.MaxValue);

            using (var context = new Context())
            {
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioBitacoras = new RepositorioBitacoras(context);

                var todasLasAuditorias = repositorioAuditorias.ObtenerAuditoriasPorRango(DateTime.MinValue, DateTime.MaxValue, null, null).OrderBy(a => a.TurnoId).ThenBy(a => a.FechaMovimientoAuditoria).ThenBy(a => a.AuditoriaTurnoId).ToList(); 

                var resultado = new List<ReporteAuditoriaDTO>();
                AuditoriaTurno? anteriorMismoTurno = null;

                foreach (var a in todasLasAuditorias)
                {
                    string usuarioResponsable = a.UsuarioAuditoria != null ? a.UsuarioAuditoria.NombreUsuario : "SISTEMA";

                    string paciente = a.Paciente?.Usuario?.NombreCompleto ?? "N/A";
                    string medico = a.Medico?.Usuario?.NombreCompleto ?? "N/A";
                    string especialidad = a.Especialidad?.Nombre ?? "N/A";
                    string estadoActual = a.EstadoTurno?.Nombre ?? "N/A";

                    string detalleTrazabilidad;

                    if (anteriorMismoTurno == null || anteriorMismoTurno.TurnoId != a.TurnoId)
                    {
                        detalleTrazabilidad = $"[ORIGINAL] Turno #{a.TurnoId} | Pac: {paciente} | Méd: {medico} ({especialidad}) | Fecha: {a.Fecha:dd/MM/yyyy} {a.Hora:HH:mm} | Estado: {estadoActual}";
                    }
                    else
                    {
                        var cambios = new List<string>();

                        if (anteriorMismoTurno.Fecha != a.Fecha || anteriorMismoTurno.Hora != a.Hora)
                        {
                            cambios.Add($"Fecha/Hora: {anteriorMismoTurno.Fecha:dd/MM/yyyy} {anteriorMismoTurno.Hora:HH:mm} -> {a.Fecha:dd/MM/yyyy} {a.Hora:HH:mm}");
                        }

                        if (anteriorMismoTurno.EstadoTurnoId != a.EstadoTurnoId)
                        {
                            string estadoAnterior = anteriorMismoTurno.EstadoTurno?.Nombre ?? "N/A";
                            cambios.Add($"Estado: {estadoAnterior} -> {estadoActual}");
                        }

                        if (anteriorMismoTurno.MedicoId != a.MedicoId)
                        {
                            string medicoAnterior = anteriorMismoTurno.Medico?.Usuario?.NombreCompleto ?? $"ID {anteriorMismoTurno.MedicoId}";
                            cambios.Add($"Médico: {medicoAnterior} -> {medico}");
                        }

                        if (anteriorMismoTurno.EspecialidadId != a.EspecialidadId)
                        {
                            string espAnterior = anteriorMismoTurno.Especialidad?.Nombre ?? $"ID {anteriorMismoTurno.EspecialidadId}";
                            cambios.Add($"Especialidad: {espAnterior} -> {especialidad}");
                        }

                        if (anteriorMismoTurno.EvolucionId != a.EvolucionId)
                        {
                            string evoAnterior = anteriorMismoTurno.EvolucionId.HasValue ? $"#{anteriorMismoTurno.EvolucionId.Value}" : "Sin evolución";
                            string evoActual = a.EvolucionId.HasValue ? $"#{a.EvolucionId.Value}" : "Sin evolución";

                            cambios.Add($"Evolución clínica: {evoAnterior} -> {evoActual}");
                        }

                        string resumenCambios = cambios.Any() ? string.Join(" | ", cambios) : $"Fecha: {a.Fecha:dd/MM/yyyy} {a.Hora:HH:mm} | Estado: {estadoActual}";

                        detalleTrazabilidad = $"Turno #{a.TurnoId} (Pac: {paciente}) | {resumenCambios}";
                    }

                    anteriorMismoTurno = a;

                    bool cumpleFecha = idTurno.HasValue || (a.FechaMovimientoAuditoria >= fechaInicio && a.FechaMovimientoAuditoria <= fechaFin); bool cumpleUsuario = !idUsuario.HasValue || (idUsuario.Value == -1 && a.UsuarioAuditoriaId == null) || (idUsuario.Value > 0 && a.UsuarioAuditoriaId == idUsuario.Value);
                    bool cumpleTipo = !idTipoMovimiento.HasValue || a.TipoMovimientoId == idTipoMovimiento.Value;
                    bool cumpleTurno = !idTurno.HasValue || a.TurnoId == idTurno.Value;

                    if (cumpleFecha && cumpleUsuario && cumpleTipo && cumpleTurno)
                    {
                        resultado.Add(new ReporteAuditoriaDTO
                        {
                            FechaHoraMovimiento = a.FechaMovimientoAuditoria,
                            Modulo = "Turnos",
                            TipoMovimiento = a.TipoMovimiento?.Nombre ?? "N/A",
                            Usuario = usuarioResponsable,
                            Detalle = detalleTrazabilidad
                        });
                    }
                }

                if (!idTurno.HasValue)
                {
                    var bitacorasSesiones = repositorioBitacoras.ObtenerBitacorasPorRango(fechaInicio, fechaFin, idUsuario, idTipoMovimiento);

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
                }
                else
                {
                    return resultado.OrderBy(r => r.FechaHoraMovimiento).ToList();
                }

                return resultado.OrderByDescending(r => r.FechaHoraMovimiento).ToList();
            }
        }
    }
}
