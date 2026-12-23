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
                .Include(p => p.Persona)
                    .ThenInclude(per => per.Usuario)
                .Include(p => p.EstadoPaciente)
                .Include(p => p.TipoSangre)
                .Include(p => p.PlanObraSocial)
                    .ThenInclude(pl => pl.Empresa)
                .FirstOrDefault(p => p.Persona.UsuarioId == idUsuario);
        }

        public Paciente BuscarPacientePorId(int idPaciente)
        {
            return context.Pacientes
                .Include(p => p.Persona)
                    .ThenInclude(per => per.Usuario)
                .Include(p => p.EstadoPaciente)
                .Include(p => p.TipoSangre)
                .Include(p => p.PlanObraSocial)
                    .ThenInclude(pl => pl.Empresa)
                .FirstOrDefault(p => p.PacienteId == idPaciente);
        }

        public IReadOnlyCollection<Paciente> ListarPacientesConUsuarios()
        {
            return context.Pacientes
                .Include(p => p.Persona)
                    .ThenInclude(per => per.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(p => p.EstadoPaciente)
                .Include(p => p.TipoSangre)
                .Include(p => p.PlanObraSocial)
                    .ThenInclude(plan => plan.Empresa)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Paciente> ListarActivosConUsuario()
        {
            return context.Pacientes
                .Include(p => p.Persona)
                    .ThenInclude(per => per.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(p => p.EstadoPaciente)
                .Include(p => p.TipoSangre)
                .Include(p => p.PlanObraSocial)
                    .ThenInclude(plan => plan.Empresa)
                .Where(p => p.EstadoPacienteId == 1 && (p.Persona.Usuario == null || p.Persona.Usuario.EstadoUsuarioId == 1))                  
                .ToList()
                .AsReadOnly();
        }

        public bool DniEnUso(Paciente paciente)
        {
            if (paciente.Persona == null)
            {
                return false;
            }

            int personaIdActual = paciente.PersonaId != 0 ? paciente.PersonaId : paciente.Persona.PersonaId;
            return context.Personas.Any(per => per.Dni == paciente.Persona.Dni && per.PersonaId != personaIdActual);
        }

        public bool PlanTienePacientes(int idPlan)
        {
            return context.Pacientes.Any(p => p.PlanObraSocial.PlanId == idPlan);
        }

        public bool TipoSangreTienePacientes(int idTipo)
        {
            return context.Pacientes.Any(p => p.TipoSangre.TipoSangreId == idTipo);
        }

        public bool EstadoPacienteEnUso(int idEstadoPaciente)
        {
            return context.Pacientes.Any(p => p.EstadoPacienteId == idEstadoPaciente);
        }
    }
}
