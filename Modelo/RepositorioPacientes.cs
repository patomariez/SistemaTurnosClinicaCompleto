using Entidades.Core;
using Entidades.Personas;
using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioPacientes
    {
        private Context context;

        public RepositorioPacientes(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Paciente paciente)
        {
            context.Pacientes.Add(paciente);
            context.SaveChanges();
        }

        public void Modificar(Paciente paciente)
        {
            context.Pacientes.Update(paciente);
            context.SaveChanges();
        }

        public void Eliminar(Paciente paciente)
        {
            context.Pacientes.Remove(paciente);
            context.SaveChanges();
        }

        public Paciente BuscarPacientePorIdUsuario(int idUsuario)
        {
            return context.Pacientes
                .Include(p => p.Usuario)
                .Include(p => p.TipoSangre)
                .Include(p => p.PlanObraSocial)
                    .ThenInclude(pl => pl.Empresa)
                .FirstOrDefault(p => p.UsuarioId == idUsuario);
        }

        public Paciente BuscarPacientePorId(int idPaciente)
        {
            return context.Pacientes
                .Include(p => p.Usuario)
                .Include(p => p.TipoSangre)
                .Include(p => p.PlanObraSocial)
                    .ThenInclude(pl => pl.Empresa)
                .FirstOrDefault(p => p.PersonaId == idPaciente);
        }

        public IReadOnlyCollection<Paciente> ListarPacientesConUsuarios()
        {
            return context.Pacientes
                          .Include(p => p.Usuario)
                          .Include(p => p.TipoSangre)
                          .Include(p => p.PlanObraSocial)
                            .ThenInclude(plan => plan.Empresa)
                          .Include(p => p.Usuario)
                            .ThenInclude(u => u.EstadoUsuario)
                          .ToList();
        }

        public IReadOnlyCollection<Paciente> ListarActivosConUsuario()
        {
            return context.Pacientes
                  .Include(p => p.Usuario)
                  .Include(p => p.TipoSangre)
                  .Include(p => p.PlanObraSocial)
                    .ThenInclude(plan => plan.Empresa)
                  .Include(p => p.Usuario)
                    .ThenInclude(u => u.EstadoUsuario)
                  .Where(p => p.Usuario.EstadoUsuarioId == 1)
                  .ToList();
        }

        public bool DniEnUso(Paciente paciente)
        {
            return context.Pacientes.Any(p => p.DNI == paciente.DNI && p.UsuarioId != paciente.UsuarioId);
        }

        public bool PlanTienePacientes(int idPlan)
        {
            return context.Pacientes.Any(p => p.PlanObraSocial.PlanId == idPlan);
        }

        public bool TipoSangreTienePacientes(int idTipo)
        {
            return context.Pacientes.Any(p => p.TipoSangre.TipoSangreId == idTipo);
        }
    }
}
