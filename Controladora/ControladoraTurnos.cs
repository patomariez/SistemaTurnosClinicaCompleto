using Entidades.Core;
using Entidades.Seguridad;
using Entidades.Servicios;
using Entidades.Personas;
using Entidades.Parámetros;
using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraTurnos
    {
        private ServicioEmail servicioEmail = new ServicioEmail();

        private static ControladoraTurnos instancia;

        public static ControladoraTurnos Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraTurnos();
                }

                return instancia;
            }
        }

        public async Task RegistrarTurno(int idPaciente, int idMedico, int idEspecialidad, DateOnly fecha, TimeOnly hora)
        {
            using (var context = new Context())
            {
                var repositorioPacientes = new RepositorioPacientes(context);
                var repositorioMedicos = new RepositorioMedicos(context);
                var repositorioEspecialidades = new RepositorioEspecialidades(context);
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);


                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                int horasAnticipacionConfirmacion = configuracion.HorasAnticipacionConfirmacion;
                int diasHorizonte = configuracion.DiasHorizonteReserva;
                bool cancelaAuto = configuracion.CancelarNoConfirmadosAutomaticamente;

                var paciente = repositorioPacientes.BuscarPacientePorId(idPaciente);

                if (paciente == null || paciente.EstadoPacienteId != 1)
                {
                    throw new Exception("El paciente seleccionado no existe o se encuentra inactivo");
                }

                var medico = repositorioMedicos.BuscarMedicoPorId(idMedico);

                if (medico == null || medico.EstadoMedicoId != 1)
                {
                    throw new Exception("El médico seleccionado no existe o se encuentra inactivo");
                }

                var especialidad = repositorioEspecialidades.BuscarEspecialidadPorId(idEspecialidad);

                if (especialidad == null || especialidad.EstadoEspecialidadId != 1)
                {
                    throw new Exception("La especialidad seleccionada no existe o se encuentra inactiva");
                }

                if (!medico.Especialidades.Any(e => e.EspecialidadId == idEspecialidad))
                {
                    throw new Exception("El médico seleccionado no atiende la especialidad indicada");
                }

                if (fecha.ToDateTime(hora) <= DateTime.Now)
                {
                    throw new Exception("No se puede registrar un turno en una fecha u hora anterior a la actual");
                }

                DateOnly fechaMaxima = DateOnly.FromDateTime(DateTime.Today.AddDays(diasHorizonte));
                if (fecha > fechaMaxima)
                {
                    throw new Exception($"No se pueden reservar turnos con más de {diasHorizonte} días de anticipación");
                }

                string diaTexto = TraducirDiaSemana(fecha.DayOfWeek);
                var horariosAtencion = repositorioHorarios.ObtenerHorarioPorMedicoYDia(idMedico, diaTexto);

                var franjaAtencion = horariosAtencion.FirstOrDefault(h => hora >= h.HoraInicio && hora < h.HoraFin);

                if (franjaAtencion == null)
                {
                    throw new Exception("El médico seleccionado no atiende en el día u horario elegido");
                }

                int duracion = franjaAtencion.DuracionMinutos;

                if (hora.AddMinutes(duracion) > franjaAtencion.HoraFin)
                {
                    throw new Exception("El turno excede el horario de finalización de atención del médico");
                }

                if (repositorioTurnos.MedicoTieneTurnoEnFechaYHora(idMedico, fecha, hora, duracion))
                {
                    throw new Exception("El médico ya tiene un turno asignado que se superpone con ese horario");
                }

                if (repositorioTurnos.PacienteTieneTurnoEnFechaYHora(idPaciente, fecha, hora, duracion))
                {
                    throw new Exception("El paciente ya posee otro turno registrado que se superpone con ese horario");
                }

                DateTime fechaHoraTurno = fecha.ToDateTime(hora);

                Turno nuevoTurno = new Turno();
                nuevoTurno.PacienteId = idPaciente;
                nuevoTurno.MedicoId = idMedico;
                nuevoTurno.EspecialidadId = idEspecialidad;
                nuevoTurno.Fecha = fecha;
                nuevoTurno.Hora = hora;
                nuevoTurno.DuracionMinutos = duracion;
                nuevoTurno.EstadoTurnoId = 1;

                repositorioTurnos.Agregar(nuevoTurno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, nuevoTurno, 1);

                var turnoCompleto = repositorioTurnos.BuscarTurnoPorId(nuevoTurno.TurnoId); // Para traer las propiedades de navegación (Paciente, Medico, etc)

                if (!string.IsNullOrWhiteSpace(turnoCompleto.Paciente?.Persona?.Mail))
                {
                    await servicioEmail.NotificarTurnoCreadoAsync(turnoCompleto, horasAnticipacionConfirmacion, cancelaAuto, configuracion.NombreClinica);
                }
            }
        }

        public async Task ReprogramarTurno(int idTurno, DateOnly fecha, TimeOnly hora)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                int horasAnticipacionConfirmacion = configuracion.HorasAnticipacionConfirmacion;
                int diasHorizonte = configuracion.DiasHorizonteReserva;

                var turnoExistente = repositorioTurnos.BuscarTurnoPorId(idTurno);

                if (turnoExistente == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                if (turnoExistente.EstadoTurnoId != 1 && turnoExistente.EstadoTurnoId != 2)
                {
                    throw new Exception("Solo se pueden reprogramar turnos en estado Pendiente o Confirmado");
                }

                DateTime fechaHoraActualTurno = turnoExistente.Fecha.ToDateTime(turnoExistente.Hora);
                if (fechaHoraActualTurno <= DateTime.Now)
                {
                    throw new Exception("No se puede reprogramar un turno cuya fecha y hora ya transcurrieron");
                }

                DateTime nuevaFechaHora = fecha.ToDateTime(hora);
                if (nuevaFechaHora <= DateTime.Now)
                {
                    throw new Exception("La nueva fecha y hora del turno debe ser posterior a la actual");
                }

                DateOnly fechaMaxima = DateOnly.FromDateTime(DateTime.Today.AddDays(diasHorizonte));
                if (fecha > fechaMaxima)
                {
                    throw new Exception($"No se pueden reprogramar turnos con más de {diasHorizonte} días de anticipación");
                }

                string diaTexto = TraducirDiaSemana(fecha.DayOfWeek);
                var horariosAtencion = repositorioHorarios.ObtenerHorarioPorMedicoYDia(turnoExistente.MedicoId, diaTexto);

                var franjaAtencion = horariosAtencion.FirstOrDefault(h => hora >= h.HoraInicio && hora < h.HoraFin);

                if (franjaAtencion == null)
                {
                    throw new Exception("El médico seleccionado no atiende en el día u horario elegido");
                }

                int duracion = franjaAtencion.DuracionMinutos;

                if (hora.AddMinutes(duracion) > franjaAtencion.HoraFin)
                {
                    throw new Exception("El turno excede el horario de finalización de atención del médico");
                }

                if (repositorioTurnos.MedicoTieneTurnoEnFechaYHora(turnoExistente.MedicoId, fecha, hora, duracion, idTurno))
                {
                    throw new Exception("El médico ya tiene otro turno asignado que se superpone con ese horario");
                }

                if (repositorioTurnos.PacienteTieneTurnoEnFechaYHora(turnoExistente.PacienteId, fecha, hora, duracion, idTurno))
                {
                    throw new Exception("El paciente ya posee otro turno registrado que se superpone con ese horario");
                }

                turnoExistente.Fecha = fecha;
                turnoExistente.Hora = hora;
                turnoExistente.DuracionMinutos = duracion;
                turnoExistente.EstadoTurnoId = 1;

                repositorioTurnos.Modificar(turnoExistente);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turnoExistente, 3);

                if (!string.IsNullOrWhiteSpace(turnoExistente.Paciente?.Persona?.Mail))
                {
                    await servicioEmail.NotificarTurnoModificadoAsync(turnoExistente, configuracion.NombreClinica);
                }
            }

        }

        public async Task CancelarTurno(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);

                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);

                if (fechaHoraTurno <= DateTime.Now)
                {
                    throw new Exception("No se puede cancelar un turno cuya fecha y hora ya transcurrieron");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.Cancelar();
                repositorioTurnos.Modificar(turno);

                int? idUsuarioActual = Sesion.Instancia.UsuarioLogueado != null ? Sesion.Instancia.UsuarioLogueado.UsuarioId : null;

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 2);

                if (!string.IsNullOrWhiteSpace(turno.Paciente?.Persona?.Mail))
                {
                    var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                    await servicioEmail.NotificarTurnoCanceladoAsync(turno, configuracion.NombreClinica);
                }
            }
        }

        public List<TimeOnly> ObtenerHorariosDisponibles(int idMedico, DateOnly fechaElegida)
        {
            using (var context = new Context())
            {
                var repositorioHorariosAtencion = new RepositorioHorariosAtencion(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                List<TimeOnly> horariosDisponibles = new List<TimeOnly>();

                string diaTexto = TraducirDiaSemana(fechaElegida.DayOfWeek);

                var horariosAtencion = repositorioHorariosAtencion.ObtenerHorarioPorMedicoYDia(idMedico, diaTexto);

                if (!horariosAtencion.Any())
                {
                    return horariosDisponibles;
                }

                var rangosOcupados = repositorioTurnos.ObtenerRangosOcupados(idMedico, fechaElegida);
                DateOnly fechaHoy = DateOnly.FromDateTime(DateTime.Now);
                TimeOnly horaActualSistema = TimeOnly.FromDateTime(DateTime.Now);

                foreach (var franja in horariosAtencion)
                {
                    int pasoMinutos = franja.DuracionMinutos;
                    TimeOnly horaActual = franja.HoraInicio;

                    while (horaActual.AddMinutes(pasoMinutos) <= franja.HoraFin)
                    {
                        TimeOnly finBloque = horaActual.AddMinutes(pasoMinutos);

                        bool esHorarioPasadoHoy = (fechaElegida == fechaHoy && horaActual <= horaActualSistema);
                        bool estaOcupado = rangosOcupados.Any(r => horaActual < r.Fin && finBloque > r.Inicio);

                        if (!estaOcupado && !esHorarioPasadoHoy)
                        {
                            horariosDisponibles.Add(horaActual);
                        }

                        horaActual = finBloque;
                    }
                }

                return horariosDisponibles;
            }
        }

        public string TraducirDiaSemana(DayOfWeek diaIngles)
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

        public IReadOnlyCollection<Turno> ListarTurnos()
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.Listar();
            }
        }

        public IReadOnlyCollection<Turno> ListarTurnosPendientesPorPaciente(int idPaciente)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.ListarTurnosPendientesPorPaciente(idPaciente);
            }
        }

        public Turno BuscarTurnoPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.BuscarTurnoPorId(id);
            }
        }

        public Turno? BuscarProximoTurnoPaciente(int idPaciente)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.ObtenerProximoTurnoPaciente(idPaciente);
            }
        }

        public Turno? BuscarProximoTurnoMedico(int idMedico)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.ObtenerProximoTurnoMedico(idMedico);
            }
        }

        public (int TotalActivos, int Confirmados, int Pendientes) ObtenerResumenTurnosHoy()
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.ObtenerResumenTurnosHoy();
            }
        }

        public List<Turno> ObtenerAgendaPorFecha(int idMedico, DateTime fecha)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.BuscarTurnosMedicoPorFecha(idMedico, fecha);
            }
        }

        public async Task ConfirmarTurno(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                int horasAnticipacion = configuracion.HorasAnticipacionConfirmacion;
                bool cancelaAuto = configuracion.CancelarNoConfirmadosAutomaticamente;

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);

                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);

                if (fechaHoraTurno <= DateTime.Now)
                {
                    throw new Exception("No se puede confirmar un turno cuya fecha y hora ya transcurrieron");
                }

                if (cancelaAuto && turno.EstadoTurnoId == 1 && (fechaHoraTurno - DateTime.Now).TotalHours < horasAnticipacion)
                {
                    throw new Exception($"Lo sentimos, el plazo mínimo de {horasAnticipacion} horas previas para confirmar ya venció");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.Confirmar();
                repositorioTurnos.Modificar(turno);

                int? idUsuarioActual = Sesion.Instancia.UsuarioLogueado != null ? Sesion.Instancia.UsuarioLogueado.UsuarioId : null;

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 3);

                if (!string.IsNullOrWhiteSpace(turno.Paciente?.Persona?.Mail))
                {
                    await servicioEmail.NotificarTurnoConfirmadoAsync(turno, configuracion.NombreClinica);
                }
            }
        }

        public void MarcarAsistencia(int idTurno, bool estaPresente)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                Turno turno = repositorioTurnos.BuscarTurnoPorId(idTurno);

                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);

                if (fechaHoraTurno > DateTime.Now)
                {
                    throw new Exception("No se puede registrar asistencia ni ausentismo para un turno futuro");
                }

                turno.RestaurarEstadoDesdeBD();

                if (estaPresente)
                {
                    turno.FinalizarAtencion();
                }
                else
                {
                    turno.MarcarAusente();
                }

                repositorioTurnos.Modificar(turno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 3);
            }
        }

        public void RegistrarCheckIn(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.RegistrarCheckIn();
                repositorioTurnos.Modificar(turno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 3);
            }
        }

        public void IniciarAtencion(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.IniciarAtencion();
                repositorioTurnos.Modificar(turno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 3);
            }
        }

        public void CancelarAtencion(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.CancelarAtencion();
                repositorioTurnos.Modificar(turno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 3);
            }
        }

        public void MarcarRetiradoSinAtencion(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.MarcarRetiradoSinAtencion();
                repositorioTurnos.Modificar(turno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 3);
            }
        }

        public async Task CancelarTurnoPorProfesional(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
                if (turno == null)
                {
                    throw new Exception("No se encontró el turno seleccionado");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.CancelarPorProfesional();
                repositorioTurnos.Modificar(turno);

                RegistrarAuditoriaMovimiento(repositorioAuditorias, turno, 2);

                if (!string.IsNullOrWhiteSpace(turno.Paciente?.Persona?.Mail))
                {
                    var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                    await servicioEmail.NotificarTurnoCanceladoAsync(turno, configuracion.NombreClinica);
                }
            }
        }

        private void RegistrarAuditoriaMovimiento(RepositorioAuditoriasTurno repositorioAuditorias, Turno turno, int tipoMovimientoId)
        {
            var auditoria = new AuditoriaTurno
            {
                TurnoId = turno.TurnoId,
                PacienteId = turno.PacienteId,
                MedicoId = turno.MedicoId,
                EspecialidadId = turno.EspecialidadId,
                Fecha = turno.Fecha,
                Hora = turno.Hora,
                EstadoTurnoId = turno.EstadoTurnoId,
                EvolucionId = turno.EvolucionId,
                UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado?.UsuarioId,
                FechaMovimientoAuditoria = DateTime.Now,
                TipoMovimientoId = tipoMovimientoId
            };

            repositorioAuditorias.Agregar(auditoria);
        }

        public async Task CancelarTurnosNoConfirmadosAsync()
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioConfiguracion = new RepositorioConfiguracionClinica(context);

                var configuracion = repositorioConfiguracion.ObtenerConfiguracion();
                int horasRecordatorio = configuracion.HorasAnticipacionRecordatorio;
                int horasConfirmacion = configuracion.HorasAnticipacionConfirmacion;
                bool cancelarAuto = configuracion.CancelarNoConfirmadosAutomaticamente;

                var pendientes = repositorioTurnos.ObtenerTurnosPendientesProximos();
                DateTime ahora = DateTime.Now;

                foreach (var turno in pendientes)
                {
                    DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);
                    double horasRestantes = (fechaHoraTurno - ahora).TotalHours;
                    bool tieneMail = !string.IsNullOrWhiteSpace(turno.Paciente?.Persona?.Mail);

                    // 1. Cancelación automática (se ejecuta siempre, tenga o no mail)
                    if (cancelarAuto && horasRestantes < horasConfirmacion)
                    {
                        turno.RestaurarEstadoDesdeBD();
                        turno.Cancelar();
                        repositorioTurnos.Modificar(turno);

                        var auditoriaBaja = new AuditoriaTurno
                        {
                            TurnoId = turno.TurnoId,
                            PacienteId = turno.PacienteId,
                            MedicoId = turno.MedicoId,
                            EspecialidadId = turno.EspecialidadId,
                            Fecha = turno.Fecha,
                            Hora = turno.Hora,
                            EstadoTurnoId = turno.EstadoTurnoId,
                            UsuarioAuditoriaId = null, // SISTEMA
                            FechaMovimientoAuditoria = DateTime.Now,
                            TipoMovimientoId = 2
                        };

                        repositorioAuditorias.Agregar(auditoriaBaja);

                        if (tieneMail)
                        {
                            try
                            {
                                await servicioEmail.NotificarTurnoCanceladoAsync(turno, configuracion.NombreClinica);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error al notificar cancelación del turno {turno.TurnoId}: {ex.Message}");
                            }
                        }

                        continue;
                    }

                    // 2. Recordatorio único previo (solo entra si tieneMail es true)
                    if (tieneMail && horasRestantes > 0 && horasRestantes <= horasRecordatorio && !repositorioAuditorias.TieneRecordatorioEnviado(turno.TurnoId))
                    {
                        try
                        {
                            await servicioEmail.NotificarRecordatorioTurnoAsync(turno, horasConfirmacion, configuracion.NombreClinica);

                            var auditoriaRecordatorio = new AuditoriaTurno
                            {
                                TurnoId = turno.TurnoId,
                                PacienteId = turno.PacienteId,
                                MedicoId = turno.MedicoId,
                                EspecialidadId = turno.EspecialidadId,
                                Fecha = turno.Fecha,
                                Hora = turno.Hora,
                                EstadoTurnoId = turno.EstadoTurnoId,
                                UsuarioAuditoriaId = null, // SISTEMA
                                FechaMovimientoAuditoria = DateTime.Now,
                                TipoMovimientoId = 6
                            };

                            repositorioAuditorias.Agregar(auditoriaRecordatorio);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error al enviar/auditar recordatorio del turno {turno.TurnoId}: {ex.InnerException?.Message ?? ex.Message}");
                        }
                    }
                }
            }
        }
    }
}
