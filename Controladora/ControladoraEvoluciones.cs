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

                repositorioEvoluciones.Agregar(evolucion);

                Turno turno = repositorioTurnos.BuscarTurnoPorId(evolucion.TurnoId);

                var auditoria = new AuditoriaTurno
                {
                    TurnoId = evolucion.Turno.TurnoId,
                    PacienteId = evolucion.Turno.PacienteId,
                    MedicoId = evolucion.Turno.MedicoId,
                    EspecialidadId = evolucion.Turno.EspecialidadId,
                    Fecha = evolucion.Turno.Fecha,
                    Hora = evolucion.Turno.Hora,
                    EstadoTurnoId = evolucion.Turno.EstadoTurnoId,
                    EvolucionId = evolucion.EvolucionId,
                    UsuarioAuditoriaId = Sesion.Instancia.UsuarioLogueado.UsuarioId,
                    FechaMovimientoAuditoria = DateTime.Now,
                    TipoMovimientoAuditoria = TipoMovimiento.Modificacion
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
