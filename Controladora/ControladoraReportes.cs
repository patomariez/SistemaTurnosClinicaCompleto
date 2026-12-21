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

                var gruposPorMedico = turnos.GroupBy(t => new { t.MedicoId, Nombre = t.Medico.Persona.NombreCompleto }).ToList();

                var resultado = new List<ReporteMedicoDTO>();

                foreach (var grupo in gruposPorMedico)
                {
                    int total = grupo.Count();
                    int atendidos = grupo.Count(t => t.EstadoTurnoId == 3);
                    int ausentes = grupo.Count(t => t.EstadoTurnoId == 4 || t.EstadoTurnoId == 8);
                    int cancelados = grupo.Count(t => t.EstadoTurnoId == 5 || t.EstadoTurnoId == 9);
                    int activos = grupo.Count(t => t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2 || t.EstadoTurnoId == 6 || t.EstadoTurnoId == 7);

                    int turnosNoCancelados = total - cancelados;

                    // % de turnos efectivamente atendidos sobre los no cancelados
                    double efectividad = turnosNoCancelados > 0 ? Math.Round((double)atendidos / turnosNoCancelados * 100, 1) : 0;

                    // % de ausentismo sobre el total agendado
                    double ausentismo = turnosNoCancelados > 0 ? Math.Round((double)ausentes / turnosNoCancelados * 100, 1) : 0;

                    // % de ocupación de su agenda disponible en el período
                    int capacidadTurnos = CalcularCapacidadAgenda(grupo.Key.MedicoId, desde, hasta, horarios);
                    double ocupacion = capacidadTurnos > 0 ? Math.Round((double)turnosNoCancelados / capacidadTurnos * 100, 1) : 0;

                    ReporteMedicoDTO reporte = new ReporteMedicoDTO();
                    reporte.MedicoId = grupo.Key.MedicoId;
                    reporte.NombreMedico = grupo.Key.Nombre;
                    reporte.TotalTurnos = total;
                    reporte.Atendidos = atendidos;
                    reporte.Ausentes = ausentes;
                    reporte.Cancelados = cancelados;
                    reporte.PendientesOConfirmados = activos;
                    reporte.PorcentajeEfectividad = efectividad;
                    reporte.PorcentajeAusentismo = ausentismo;
                    reporte.PorcentajeOcupacion = ocupacion;

                    resultado.Add(reporte);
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
                    (2, "10:00 - 11:59"),
                    (3, "12:00 - 13:59"),
                    (4, "14:00 - 15:59"),
                    (5, "16:00 - 17:59"),
                    (6, "18:00 en adelante")
                };

                var resultado = new List<ReporteFranjaHorariaDTO>();

                foreach (var franja in franjasBase)
                {
                    var turnosFranja = turnos.Where(t => ObtenerOrdenFranja(t.Hora) == franja.Orden).ToList();

                    int total = turnosFranja.Count;
                    int atendidos = turnosFranja.Count(t => t.EstadoTurnoId == 3);
                    int ausentes = turnosFranja.Count(t => t.EstadoTurnoId == 4 || t.EstadoTurnoId == 8);
                    int cancelados = turnosFranja.Count(t => t.EstadoTurnoId == 5 || t.EstadoTurnoId == 9);
                    int activos = turnosFranja.Count(t => t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2 || t.EstadoTurnoId == 6 || t.EstadoTurnoId == 7);

                    int turnosNoCancelados = total - cancelados;

                    // Qué porcentaje del total de turnos de la clínica cae en esta franja
                    double participacionDemanda = totalGeneral > 0 ? Math.Round((double)total / totalGeneral * 100, 1) : 0;

                    double efectividad = turnosNoCancelados > 0 ? Math.Round((double)atendidos / turnosNoCancelados * 100, 1) : 0;

                    double ausentismo = turnosNoCancelados > 0 ? Math.Round((double)ausentes / turnosNoCancelados * 100, 1) : 0;

                    ReporteFranjaHorariaDTO reporte = new ReporteFranjaHorariaDTO();
                    reporte.Orden = franja.Orden;
                    reporte.FranjaHoraria = franja.Nombre;
                    reporte.TotalTurnos = total;
                    reporte.Atendidos = atendidos;
                    reporte.Ausentes = ausentes;
                    reporte.Cancelados = cancelados;
                    reporte.PendientesOConfirmados = activos;
                    reporte.PorcentajeDemanda = participacionDemanda;
                    reporte.PorcentajeEfectividad = efectividad;
                    reporte.PorcentajeAusentismo = ausentismo;

                    resultado.Add(reporte);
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
                    int duracion = bloque.DuracionMinutos > 0 ? bloque.DuracionMinutos : 15;
                    if (minutos > 0)
                    {
                        capacidadTotal += (int)(minutos / duracion);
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
            // Cubro desde las 00:00:00 del día 'Desde' hasta las 23:59:59 del día 'Hasta'
            DateTime fechaInicio = desde.ToDateTime(TimeOnly.MinValue);
            DateTime fechaFin = hasta.ToDateTime(TimeOnly.MaxValue);

            using (var context = new Context())
            {
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioBitacoras = new RepositorioBitacoras(context);

                var todasLasAuditorias = repositorioAuditorias.ObtenerAuditoriasPorRango(DateTime.MinValue, DateTime.MaxValue, null, null).OrderBy(a => a.TurnoId).ThenBy(a => a.FechaMovimientoAuditoria).ThenBy(a => a.AuditoriaTurnoId).ToList(); 

                var resultado = new List<ReporteAuditoriaDTO>();
                AuditoriaTurno? anteriorMismoTurno = null;

                foreach (var auditoria in todasLasAuditorias)
                {
                    string usuarioResponsable = auditoria.UsuarioAuditoria != null ? auditoria.UsuarioAuditoria.NombreUsuario : "SISTEMA";

                    string paciente = auditoria.Paciente?.Persona?.NombreCompleto ?? "N/A";
                    string medico = auditoria.Medico?.Persona?.NombreCompleto ?? "N/A";
                    string especialidad = auditoria.Especialidad?.Nombre ?? "N/A";
                    string estadoActual = auditoria.EstadoTurno?.Nombre ?? "N/A";

                    string detalleTrazabilidad;

                    if (anteriorMismoTurno == null || anteriorMismoTurno.TurnoId != auditoria.TurnoId)
                    {
                        detalleTrazabilidad = $"[ORIGINAL] Turno #{auditoria.TurnoId} | Pac: {paciente} | Méd: {medico} ({especialidad}) | Fecha: {auditoria.Fecha:dd/MM/yyyy} {auditoria.Hora:HH:mm} | Estado: {estadoActual}";
                    }
                    else
                    {
                        var cambios = new List<string>();

                        if (anteriorMismoTurno.Fecha != auditoria.Fecha || anteriorMismoTurno.Hora != auditoria.Hora)
                        {
                            cambios.Add($"Fecha/Hora: {anteriorMismoTurno.Fecha:dd/MM/yyyy} {anteriorMismoTurno.Hora:HH:mm} -> {auditoria.Fecha:dd/MM/yyyy} {auditoria  .Hora:HH:mm}");
                        }

                        if (anteriorMismoTurno.EstadoTurnoId != auditoria.EstadoTurnoId)
                        {
                            string estadoAnterior = anteriorMismoTurno.EstadoTurno?.Nombre ?? "N/A";
                            cambios.Add($"Estado: {estadoAnterior} -> {estadoActual}");
                        }

                        if (anteriorMismoTurno.MedicoId != auditoria.MedicoId)
                        {
                            string medicoAnterior = anteriorMismoTurno.Medico?.Persona?.NombreCompleto ?? $"ID {anteriorMismoTurno.MedicoId}";
                            cambios.Add($"Médico: {medicoAnterior} -> {medico}");
                        }

                        if (anteriorMismoTurno.EspecialidadId != auditoria.EspecialidadId)
                        {
                            string espAnterior = anteriorMismoTurno.Especialidad?.Nombre ?? $"ID {anteriorMismoTurno.EspecialidadId}";
                            cambios.Add($"Especialidad: {espAnterior} -> {especialidad}");
                        }

                        if (anteriorMismoTurno.EvolucionId != auditoria.EvolucionId)
                        {
                            string evoAnterior = anteriorMismoTurno.EvolucionId.HasValue ? $"#{anteriorMismoTurno.EvolucionId.Value}" : "Sin evolución";
                            string evoActual = auditoria.EvolucionId.HasValue ? $"#{auditoria.EvolucionId.Value}" : "Sin evolución";

                            cambios.Add($"Evolución clínica: {evoAnterior} -> {evoActual}");
                        }

                        string resumenCambios = cambios.Any() ? string.Join(" | ", cambios) : $"Fecha: {auditoria.Fecha:dd/MM/yyyy} {auditoria.Hora:HH:mm} | Estado: {estadoActual}";

                        detalleTrazabilidad = $"Turno #{auditoria.TurnoId} (Pac: {paciente}) | {resumenCambios}";
                    }

                    anteriorMismoTurno = auditoria;

                    bool cumpleFecha = idTurno.HasValue || (auditoria.FechaMovimientoAuditoria >= fechaInicio && auditoria.FechaMovimientoAuditoria <= fechaFin); 
                    bool cumpleUsuario = !idUsuario.HasValue || (idUsuario.Value == -1 && auditoria.UsuarioAuditoriaId == null) || (idUsuario.Value > 0 && auditoria.UsuarioAuditoriaId == idUsuario.Value);
                    bool cumpleTipo = !idTipoMovimiento.HasValue || auditoria.TipoMovimientoId == idTipoMovimiento.Value;
                    bool cumpleTurno = !idTurno.HasValue || auditoria.TurnoId == idTurno.Value;

                    if (cumpleFecha && cumpleUsuario && cumpleTipo && cumpleTurno)
                    {
                        ReporteAuditoriaDTO reporte = new ReporteAuditoriaDTO();
                        reporte.FechaHoraMovimiento = auditoria.FechaMovimientoAuditoria;
                        reporte.Modulo = "Turnos";
                        reporte.TipoMovimiento = auditoria.TipoMovimiento.Nombre;
                        reporte.Usuario = usuarioResponsable;
                        reporte.Detalle = detalleTrazabilidad;

                        resultado.Add(reporte);
                    }
                }

                if (!idTurno.HasValue)
                {
                    var bitacorasSesiones = repositorioBitacoras.ObtenerBitacorasPorRango(fechaInicio, fechaFin, idUsuario, idTipoMovimiento);

                    foreach (var bitacora in bitacorasSesiones)
                    {
                        string tipoNombre = bitacora.TipoMovimiento.Nombre;
                        string descripcion = tipoNombre == "LOGIN" ? "Inicio de sesión en el sistema" : tipoNombre == "LOGOUT" ? "Cierre de sesión en el sistema" : $"Movimiento de sesión: {tipoNombre}";

                        ReporteAuditoriaDTO reporte = new ReporteAuditoriaDTO();
                        reporte.FechaHoraMovimiento = bitacora.FechaMovimiento;
                        reporte.Modulo = "Sesiones";
                        reporte.TipoMovimiento = tipoNombre;
                        reporte.Usuario = bitacora.Usuario.NombreUsuario;
                        reporte.Detalle = descripcion;

                        resultado.Add(reporte);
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
