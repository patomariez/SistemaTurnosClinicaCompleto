using Entidades.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEvoluciones
    {
        private Context context;

        public RepositorioEvoluciones(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Evolucion evolucion)
        {
            context.Evoluciones.Add(evolucion);
            context.SaveChanges();
        }

        public Evolucion BuscarEvolucionPorId(int idEvolucion)
        {
            return context.Evoluciones
                .Include(e => e.Turno)
                .Include(e => e.Recetas)
                .Include(e => e.Certificados)
                .FirstOrDefault(e => e.EvolucionId == idEvolucion);
        }

        public List<Evolucion> ObtenerEvolucionesPorIdPaciente(int idPaciente)
        {
            return context.Evoluciones
                    .Include(e => e.Turno)
                    .Include(e => e.Recetas)
                    .Include(e => e.Certificados)
                    .Where(e => e.Turno.Paciente.PersonaId == idPaciente)
                    .ToList();
        }

        public bool TurnoTieneEvolucion(int idTurno)
        {
            return context.Evoluciones.Any(e => e.TurnoId == idTurno);
        }
    }
}
