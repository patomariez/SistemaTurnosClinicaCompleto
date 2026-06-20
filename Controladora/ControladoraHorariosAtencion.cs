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

        public void AgregarHorario(int idMedico, string dia, TimeOnly horaInicio, TimeOnly horaFin)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                HorarioAtencion horarioNuevo = new HorarioAtencion();
                horarioNuevo.MedicoId = idMedico;
                horarioNuevo.Dia = dia;
                horarioNuevo.HoraInicio = horaInicio;
                horarioNuevo.HoraFin = horaFin;

                repositorioHorarios.Agregar(horarioNuevo);
            }
        }

        public void ModificarHorario(int idHorario, string dia, TimeOnly horaInicio, TimeOnly horaFin)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var horarioExistente = repositorioHorarios.BuscarHorarioPorId(idHorario);

                horarioExistente.Dia = dia;
                horarioExistente.HoraInicio = horaInicio;
                horarioExistente.HoraFin = horaFin;

                repositorioHorarios.Modificar(horarioExistente);
            }

        }

        public void EliminarHorario(int idHorario)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                var horario = repositorioHorarios.BuscarHorarioPorId(idHorario);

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

        public HorarioAtencion BuscarHorarioPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioHorarios = new RepositorioHorariosAtencion(context);
                return repositorioHorarios.BuscarHorarioPorId(id);
            }

        }
    }

}