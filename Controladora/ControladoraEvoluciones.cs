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
    public class ControladoraEvoluciones
    {
        private static ControladoraEvoluciones instancia;

        public static ControladoraEvoluciones Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEvoluciones();
                }

                return instancia;
            }
        }

        public void AgregarEvolucion(Evolucion evolucion)
        {
            using (var context = new Context())
            {
                var repositorioEvoluciones = new RepositorioEvoluciones(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioTurnos = new RepositorioTurnos(context);

                Turno turno = repositorioTurnos.BuscarTurnoPorId(evolucion.TurnoId);

                if (turno == null)
                {
                    throw new Exception("No se encontró el turno asociado a la evolución");
                }

                if (turno.Fecha.ToDateTime(turno.Hora) > DateTime.Now)
                {
                    throw new InvalidOperationException("No se puede registrar una evolución clínica para un turno futuro");
                }

                if (repositorioEvoluciones.TurnoTieneEvolucion(evolucion.TurnoId))
                {
                    throw new InvalidOperationException("Este turno ya posee una evolución clínica registrada");
                }

                repositorioEvoluciones.Agregar(evolucion);

                turno.EvolucionId = evolucion.EvolucionId;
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
                    EvolucionId = evolucion.EvolucionId,
                    UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoId = 3
                };

                repositorioAuditorias.Agregar(auditoria);
            }
        }

        public Evolucion BuscarEvolucionPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioEvoluciones = new RepositorioEvoluciones(context);
                return repositorioEvoluciones.BuscarEvolucionPorId(id);
            }
        }

        public List<Evolucion> ObtenerEvolucionesPorIdPaciente(int idPaciente)
        {
            using (var context = new Context())
            {
                var repositorioEvoluciones = new RepositorioEvoluciones(context);
                return repositorioEvoluciones.ObtenerEvolucionesPorIdPaciente(idPaciente);
            }
        }
    }
}
