using Entidades.Core;
using Entidades.Parámetros;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraHorariosAtencion
    {
        private static ControladoraHorariosAtencion instancia;

        public static ControladoraHorariosAtencion Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraHorariosAtencion();
                }

                return instancia;
            }
        }

        public void AgregarHorario(int idMedico, string dia, TimeOnly horaInicio, TimeOnly horaFin, int duracionMinutos)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);

                if (horaInicio >= horaFin)
                {
                    throw new Exception("La hora de inicio debe ser anterior a la hora de fin");
                }

                double duracionFranja = (horaFin - horaInicio).TotalMinutes;

                if (duracionMinutos > duracionFranja)
                {
                    throw new Exception("La duración del turno no puede superar la duración de la franja horaria");
                }

                if (duracionMinutos <= 0)
                {
                    throw new Exception("La duración del turno debe ser mayor a 0 minutos");
                }

                if ((horaFin - horaInicio).TotalMinutes < duracionMinutos)
                {
                    throw new Exception("La franja horaria es demasiado corta para al menos un turno con esa duración");
                }

                HorarioAtencion horarioNuevo = new HorarioAtencion();
                horarioNuevo.MedicoId = idMedico;
                horarioNuevo.Dia = dia;
                horarioNuevo.HoraInicio = horaInicio;
                horarioNuevo.HoraFin = horaFin;
                horarioNuevo.DuracionMinutos = duracionMinutos;

                var horarioSolapado = repositorioHorarios.HorarioSolapado(horarioNuevo);
                if (horarioSolapado)
                {
                    throw new Exception($"Ya existe un horario cargado para el día {dia} que se superpone con esa franja horaria");
                }

                repositorioHorarios.Agregar(horarioNuevo);
            }
        }

        public void ModificarHorario(int idHorario, string dia, TimeOnly horaInicio, TimeOnly horaFin, int duracionMinutos)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                var horarioExistente = repositorioHorarios.BuscarHorarioPorId(idHorario);

                if (horarioExistente == null)
                {
                    throw new Exception("No se encontró el horario seleccionado");
                }

                if (horaInicio >= horaFin)
                {
                    throw new Exception("La hora de inicio debe ser anterior a la hora de fin");
                }

                if (duracionMinutos <= 0)
                {
                    throw new Exception("La duración del turno debe ser mayor a 0 minutos");
                }

                double duracionFranja = (horaFin - horaInicio).TotalMinutes;

                if (duracionMinutos > duracionFranja)
                {
                    throw new Exception("La duración del turno no puede superar la duración de la franja horaria");
                }

                if ((horaFin - horaInicio).TotalMinutes < duracionMinutos)
                {
                    throw new Exception("La franja horaria es demasiado corta para al menos un turno con esa duración");
                }

                bool acortaHorario = horarioExistente.Dia != dia || horaInicio > horarioExistente.HoraInicio || horaFin < horarioExistente.HoraFin;

                if (acortaHorario && repositorioTurnos.TieneTurnosPendientes(horarioExistente))
                {
                    throw new Exception("No se puede reducir ni cambiar de día el horario porque tiene turnos pendientes o confirmados asignados");
                }

                horarioExistente.Dia = dia;
                horarioExistente.HoraInicio = horaInicio;
                horarioExistente.HoraFin = horaFin;
                horarioExistente.DuracionMinutos = duracionMinutos;

                var horarioSolapado = repositorioHorarios.HorarioSolapado(horarioExistente);
                if (horarioSolapado)
                {
                    throw new Exception($"Esta modificación se superpone con otro horario cargado para el día {dia}");
                }

                repositorioHorarios.Modificar(horarioExistente);
            }
        }

        public void EliminarHorario(int idHorario)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                var horario = repositorioHorarios.BuscarHorarioPorId(idHorario);

                if (horario == null)
                {
                    throw new Exception("No se encontró el horario seleccionado");
                }

                if (repositorioTurnos.TieneTurnosPendientes(horario))
                {
                    throw new Exception("No se puede eliminar el horario porque contiene turnos pendientes o confirmados");
                }

                repositorioHorarios.Eliminar(horario);
            }
        }

        public IReadOnlyCollection<HorarioAtencion> ListarHorarios()
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                return repositorioHorarios.Listar();
            }
        }

        public IReadOnlyCollection<HorarioAtencion> ListarHorariosPorIdUsuarioMedico(int idUsuario)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                return repositorioHorarios.ListarPorIdUsuarioMedico(idUsuario);
            }
        }

        public IReadOnlyCollection<HorarioAtencion> ListarHorariosPorIdMedico(int idMedico)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                return repositorioHorarios.ListarPorIdMedico(idMedico);
            }
        }
    }

}