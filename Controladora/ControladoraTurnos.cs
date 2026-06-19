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
        private RepositorioTurnos repositorioTurnos = new RepositorioTurnos();
        private RepositorioHorariosAtencion repositorioHorariosAtencion = new RepositorioHorariosAtencion();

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
            Turno nuevoTurno = new Turno();
            nuevoTurno.PacienteId = idPaciente;
            nuevoTurno.MedicoId = idMedico;
            nuevoTurno.EspecialidadId = idEspecialidad;
            nuevoTurno.Fecha = fecha;
            nuevoTurno.Hora = hora;
            nuevoTurno.EstadoTurnoId = 1;

            repositorioTurnos.Agregar(nuevoTurno);
        }

        public void ReprogramarTurno(int idTurno, DateOnly fecha, TimeOnly hora)
        {
            var turnoExistente = repositorioTurnos.BuscarTurnoPorId(idTurno);

            turnoExistente.Fecha = fecha;
            turnoExistente.Hora = hora;

            repositorioTurnos.Modificar(turnoExistente);
        }

        public void CancelarTurno(int idTurno)
        {
            var turno = repositorioTurnos.BuscarTurnoPorId(idTurno);
            turno.RestaurarEstadoDesdeBD();
            turno.Cancelar();
            repositorioTurnos.Modificar(turno);
        }

        public List<TimeOnly> ObtenerHorariosDisponibles(int idMedico, DateOnly fechaElegida)
        {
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
            return repositorioTurnos.Listar();
        }

        public Turno BuscarTurnoPorId(int id)
        {
            return repositorioTurnos.BuscarTurnoPorId(id);
        }

        public bool TurnoEnHorario(int idHorario)
        {
            var horarioAEliminar = repositorioHorariosAtencion.BuscarHorarioPorId(idHorario);
            return repositorioTurnos.TieneTurnosPendientes(horarioAEliminar);
        }

        public List<Turno> ObtenerAgendaPorFecha(int idMedico, DateTime fecha)
        {
            return repositorioTurnos.BuscarTurnosMedicoPorFecha(idMedico, fecha);
        }

        public void MarcarAsistencia(int turnoId, bool estaPresente)
        {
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
