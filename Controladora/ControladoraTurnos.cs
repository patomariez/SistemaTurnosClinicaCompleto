using Entidades.Core;
using Entidades.Seguridad;
using Entidades.Servicios;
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
        //private ServicioWhatsApp servicioWhatsApp = new ServicioWhatsApp();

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
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                Turno nuevoTurno = new Turno();
                nuevoTurno.PacienteId = idPaciente;
                nuevoTurno.MedicoId = idMedico;
                nuevoTurno.EspecialidadId = idEspecialidad;
                nuevoTurno.Fecha = fecha;
                nuevoTurno.Hora = hora;
                nuevoTurno.EstadoTurnoId = 1;

                repositorioTurnos.Agregar(nuevoTurno);

                var turnoCompleto = repositorioTurnos.BuscarTurnoPorId(nuevoTurno.TurnoId);

                await servicioEmail.NotificarTurnoCreadoAsync(turnoCompleto);

                var auditoria = new AuditoriaTurno
                {
                    TurnoId = nuevoTurno.TurnoId,
                    PacienteId = nuevoTurno.PacienteId,
                    MedicoId = nuevoTurno.MedicoId,
                    EspecialidadId = nuevoTurno.EspecialidadId,
                    Fecha = nuevoTurno.Fecha,
                    Hora = nuevoTurno.Hora,
                    EstadoTurnoId = nuevoTurno.EstadoTurnoId,
                    UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoAuditoria = TipoMovimiento.Alta
                };

                repositorioAuditorias.Agregar(auditoria);
            }

        }

        public async Task ReprogramarTurno(int idTurno, DateOnly fecha, TimeOnly hora)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var turnoExistente = repositorioTurnos.BuscarTurnoPorId(idTurno);

                DateTime fechaHoraTurno = turnoExistente.Fecha.ToDateTime(turnoExistente.Hora);

                if ((fechaHoraTurno - DateTime.Now).TotalHours < 24)
                {
                    throw new InvalidOperationException("Lo sentimos, los turnos solo se pueden reprogramar con al menos 24 horas de anticipación");
                }

                turnoExistente.Fecha = fecha;
                turnoExistente.Hora = hora;

                repositorioTurnos.Modificar(turnoExistente);

                await servicioEmail.NotificarTurnoModificadoAsync(turnoExistente);

                var auditoria = new AuditoriaTurno
                {
                    TurnoId = turnoExistente.TurnoId,
                    PacienteId = turnoExistente.PacienteId,
                    MedicoId = turnoExistente.MedicoId,
                    EspecialidadId = turnoExistente.EspecialidadId,
                    Fecha = turnoExistente.Fecha,
                    Hora = turnoExistente.Hora,
                    EstadoTurnoId = turnoExistente.EstadoTurnoId,
                    UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoAuditoria = TipoMovimiento.Modificacion
                };

                repositorioAuditorias.Agregar(auditoria);
            }

        }

        public async Task CancelarTurno(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);

                DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);

                if ((fechaHoraTurno - DateTime.Now).TotalHours < 24)
                {
                    throw new InvalidOperationException("Lo sentimos, los turnos solo se pueden cancelar con al menos 24 horas de anticipación");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.Cancelar();
                repositorioTurnos.Modificar(turno);

                await servicioEmail.NotificarTurnoCanceladoAsync(turno);

                int? idUsuarioActual = Sesion.Instancia.UsuarioLogueado != null
                             ? Sesion.Instancia.UsuarioLogueado.UsuarioId
                             : null;

                var auditoria = new AuditoriaTurno
                {
                    TurnoId = turno.TurnoId,
                    PacienteId = turno.PacienteId,
                    MedicoId = turno.MedicoId,
                    EspecialidadId = turno.EspecialidadId,
                    Fecha = turno.Fecha,
                    Hora = turno.Hora,
                    EstadoTurnoId = turno.EstadoTurnoId,
                    UsuarioAuditoriaId = idUsuarioActual,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoAuditoria = TipoMovimiento.Baja
                };

                repositorioAuditorias.Agregar(auditoria);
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

                var horarioAtencion = repositorioHorariosAtencion.ObtenerHorarioPorMedicoYDia(idMedico, diaTexto);

                if (horarioAtencion == null)
                {
                    return horariosDisponibles;
                }

                var horasOcupadas = repositorioTurnos.ObtenerHorasOcupadas(idMedico, fechaElegida);

                TimeOnly horaActual = horarioAtencion.HoraInicio;
                TimeOnly horaFin = horarioAtencion.HoraFin;

                while (horaActual < horaFin)
                {
                    if (!horasOcupadas.Contains(horaActual))
                    {
                        horariosDisponibles.Add(horaActual);
                    }

                    horaActual = horaActual.AddMinutes(15);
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

        public Turno BuscarTurnoPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                return repositorioTurnos.BuscarTurnoPorId(id);
            }
        }

        public bool TurnoEnHorario(int idHorario)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioHorariosAtencion = new RepositorioHorariosAtencion(context);

                var horarioAEliminar = repositorioHorariosAtencion.BuscarHorarioPorId(idHorario);
                return repositorioTurnos.TieneTurnosPendientes(horarioAEliminar);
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

                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);

                DateTime fechaHoraTurno = turno.Fecha.ToDateTime(turno.Hora);

                if ((fechaHoraTurno - DateTime.Now).TotalHours < 24)
                {
                    throw new InvalidOperationException("Lo sentimos, su turno fue cancelado ya que transcurrió el plazo de 24 horas previas");
                }

                turno.RestaurarEstadoDesdeBD();
                turno.Confirmar();
                repositorioTurnos.Modificar(turno);

                await servicioEmail.NotificarTurnoConfirmadoAsync(turno);

                int? idUsuarioActual = Sesion.Instancia.UsuarioLogueado != null
                             ? Sesion.Instancia.UsuarioLogueado.UsuarioId
                             : null;

                var auditoria = new AuditoriaTurno
                {
                    TurnoId = turno.TurnoId,
                    PacienteId = turno.PacienteId,
                    MedicoId = turno.MedicoId,
                    EspecialidadId = turno.EspecialidadId,
                    Fecha = turno.Fecha,
                    Hora = turno.Hora,
                    EstadoTurnoId = turno.EstadoTurnoId,
                    UsuarioAuditoriaId = idUsuarioActual,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoAuditoria = TipoMovimiento.Baja
                };

                repositorioAuditorias.Agregar(auditoria);
            }
        }

        public void MarcarAsistencia(int idTurno, bool estaPresente)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                Turno turno = repositorioTurnos.BuscarTurnoPorId(idTurno);

                turno.RestaurarEstadoDesdeBD();

                if (estaPresente)
                {
                    turno.Atender();
                }
                else
                {
                    turno.MarcarAusente();
                }

                repositorioTurnos.Modificar(turno);

                var auditoria = new AuditoriaTurno
                {
                    TurnoId = turno.TurnoId,
                    PacienteId = turno.PacienteId,
                    MedicoId = turno.MedicoId,
                    EspecialidadId = turno.EspecialidadId,
                    Fecha = turno.Fecha,
                    Hora = turno.Hora,
                    EstadoTurnoId = turno.EstadoTurnoId,
                    UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoAuditoria = TipoMovimiento.Modificacion
                };

                repositorioAuditorias.Agregar(auditoria);
            }
        }

        /*public async Task ProcesarMensajeEntranteAsync(string numeroPaciente, string textoRecibido)
        {
            string textoNormalizado = textoRecibido.ToLower().Trim();

            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                // 1. Identificamos el turno pendiente del paciente buscando por su número de teléfono
                Turno turnoPendiente = repositorioTurnos.BuscarTurnoPendientePorTelefono(numeroPaciente); //En caso de que haya más de un turno pendiente se selecciona el más próximo a la fecha actual

                turnoPendiente.RestaurarEstadoDesdeBD();

                if (turnoPendiente == null)
                {
                    await servicioWhatsApp.EnviarNotificacionTurnoAsync(numeroPaciente, "No se encontraron turnos pendientes asociados a este número de teléfono");
                    return;
                }

                if (textoNormalizado.Contains("quiero confirmar"))
                {
                    string menu = $"Para gestionar su turno del {turnoPendiente.Fecha:dd/MM/yyyy} a las {turnoPendiente.Hora:HH:mm} hs con el Dr/a. {turnoPendiente.Medico.Usuario.NombreCompleto} en la especialidad {turnoPendiente.Especialidad.Nombre} :\n\n" +
                                  $"Mande *1* si desea CONFIRMAR.\n" +
                                  $"Mande *2* si desea CANCELAR. \n" +
                                  $"Se le permite confirmar hasta 24 horas antes del turno, de lo contrario se cancelará automáticamente.";

                    await servicioWhatsApp.EnviarNotificacionTurnoAsync(numeroPaciente, menu);
                }
                else if (textoNormalizado == "1")
                {
                    DateTime fechaHoraTurno = turnoPendiente.Fecha.ToDateTime(turnoPendiente.Hora);

                    if ((fechaHoraTurno - DateTime.Now).TotalHours < 24)
                    {
                        throw new InvalidOperationException("Lo sentimos, los turnos solo se pueden confirmar con al menos 24 horas de anticipación. Su turno será cancelado.");
                    }

                    turnoPendiente.Confirmar();

                    repositorioTurnos.Modificar(turnoPendiente);

                    int? idUsuarioActual = Sesion.Instancia.UsuarioLogueado != null
                             ? Sesion.Instancia.UsuarioLogueado.UsuarioId
                             : null;

                    var auditoria = new AuditoriaTurno
                    {
                        TurnoId = turnoPendiente.TurnoId,
                        PacienteId = turnoPendiente.PacienteId,
                        MedicoId = turnoPendiente.MedicoId,
                        EspecialidadId = turnoPendiente.EspecialidadId,
                        Fecha = turnoPendiente.Fecha,
                        Hora = turnoPendiente.Hora,
                        EstadoTurnoId = turnoPendiente.EstadoTurnoId,
                        UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                        FechaMovimientoAuditoria = DateTime.Now,
                        TipoMovimientoAuditoria = TipoMovimiento.Modificacion
                    };

                    repositorioAuditorias.Agregar(auditoria);

                    await servicioWhatsApp.EnviarNotificacionTurnoAsync(numeroPaciente, "Su turno ha sido confirmado exitosamente. ¡Lo esperamos!");
                }
                else if (textoNormalizado == "2")
                {
                    turnoPendiente.Cancelar();

                    repositorioTurnos.Modificar(turnoPendiente);

                    int? idUsuarioActual = Sesion.Instancia.UsuarioLogueado != null
                             ? Sesion.Instancia.UsuarioLogueado.UsuarioId
                             : null;

                    var auditoria = new AuditoriaTurno
                    {
                        TurnoId = turnoPendiente.TurnoId,
                        PacienteId = turnoPendiente.PacienteId,
                        MedicoId = turnoPendiente.MedicoId,
                        EspecialidadId = turnoPendiente.EspecialidadId,
                        Fecha = turnoPendiente.Fecha,
                        Hora = turnoPendiente.Hora,
                        EstadoTurnoId = turnoPendiente.EstadoTurnoId,
                        UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                        FechaMovimientoAuditoria = DateTime.Now,
                        TipoMovimientoAuditoria = TipoMovimiento.Baja
                    };

                    repositorioAuditorias.Agregar(auditoria);

                    await servicioWhatsApp.EnviarNotificacionTurnoAsync(numeroPaciente, "Su turno ha sido cancelado exitosamente. El espacio ha sido liberado.");
                }
                else
                {
                    await servicioWhatsApp.EnviarNotificacionTurnoAsync(numeroPaciente, "Respuesta no reconocida. Por favor, mande 1 para confirmar o 2 para cancelar su turno.");
                }
            }
        }*/
    }
}
