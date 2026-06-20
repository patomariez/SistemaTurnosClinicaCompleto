using Entidades.Core;
using Entidades.Seguridad;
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

        public void RegistrarTurno(int idPaciente, int idMedico, int idEspecialidad, DateOnly fecha, TimeOnly hora)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                Turno nuevoTurno = new Turno();
                nuevoTurno.PacienteId = idPaciente;
                nuevoTurno.MedicoId = idMedico;
                nuevoTurno.EspecialidadId = idEspecialidad;
                nuevoTurno.Fecha = fecha;
                nuevoTurno.Hora = hora;
                nuevoTurno.EstadoTurnoId = 1;

                repositorioTurnos.Agregar(nuevoTurno);
            }

        }

        public void ReprogramarTurno(int idTurno, DateOnly fecha, TimeOnly hora)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var turnoExistente = repositorioTurnos.BuscarTurnoPorId(idTurno);

                turnoExistente.Fecha = fecha;
                turnoExistente.Hora = hora;

                repositorioTurnos.Modificar(turnoExistente);
            }

        }

        public void CancelarTurno(int idTurno)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
                turno.RestaurarEstadoDesdeBD();
                turno.Cancelar();
                repositorioTurnos.Modificar(turno);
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

        public void MarcarAsistencia(int turnoId, bool estaPresente)
        {
            using (var context = new Context())
            {
                var repositorioTurnos = new RepositorioTurnos(context);
                Turno turno = repositorioTurnos.BuscarTurnoPorId(turnoId);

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
            }
        }
    }
}
