using Entidades.Core;
using Entidades.Parámetros;
using Entidades.Personas;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioMedicos
    {
        private Context context;

        public RepositorioMedicos(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Medico medico)
        {
            context.Medicos.Add(medico);
            context.SaveChanges();
        }

        public void Modificar(Medico medico)
        {
            context.Entry(medico).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
        }

        public void Eliminar(Medico medico)
        {
            context.Medicos.Remove(medico);
            context.SaveChanges();
        }

        public IReadOnlyCollection<Medico> ListarMedicosConUsuarios()
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Medico> ListarMedicosActivosConUsuarios()
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .Where(m => m.EstadoMedicoId == 1 && (m.Persona.Usuario == null || m.Persona.Usuario.EstadoUsuarioId == 1))
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Medico> ListarMedicosPorEspecialidad(int idEspecialidad)
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .Where(m => m.Especialidades.Any(e => e.EspecialidadId == idEspecialidad))
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Medico> ListarMedicosActivosPorEspecialidad(int idEspecialidad)
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .Where(m => m.Especialidades.Any(e => e.EspecialidadId == idEspecialidad) && m.EstadoMedicoId == 1 && (m.Persona.Usuario == null || m.Persona.Usuario.EstadoUsuarioId == 1))
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Medico> ListarMedicosActivosConEspecialidadActiva()
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                        .ThenInclude(u => u.EstadoUsuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .Where(m => m.EstadoMedicoId == 1 && (m.Persona.Usuario == null || m.Persona.Usuario.EstadoUsuarioId == 1) && m.Especialidades.Any(e => e.EstadoEspecialidadId == 1))
                .ToList()
                .AsReadOnly();
        }

        public Medico BuscarMedicoPorId(int idMedico)
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .FirstOrDefault(m => m.MedicoId == idMedico);
        }

        public Medico BuscarMedicoPorIdUsuario(int idUsuario)
        {
            return context.Medicos
                .Include(m => m.Persona)
                    .ThenInclude(p => p.Usuario)
                .Include(m => m.EstadoMedico)
                .Include(m => m.Especialidades)
                .FirstOrDefault(m => m.Persona.UsuarioId == idUsuario);
        }

        public bool MatriculaRepetida(Medico medico)
        {
            return context.Medicos.Any(m => m.Matricula == medico.Matricula && m.MedicoId != medico.MedicoId);
        }

        public bool EspecialidadTieneMedicosAsignados(int idEspecialidad)
        {
            return context.Medicos.Any(m => m.Especialidades.Any(e => e.EspecialidadId == idEspecialidad));
        }

        public bool EstadoMedicoEnUso(int idEstadoMedico)
        {
            return context.Medicos.Any(m => m.EstadoMedicoId == idEstadoMedico);
        }
    }
}
