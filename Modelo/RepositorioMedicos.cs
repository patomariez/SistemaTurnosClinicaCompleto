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

        public IReadOnlyCollection<Medico> Listar()
        {
            return context.Medicos
                .Include(m => m.Usuario)
                .ToList()
                .AsReadOnly();
        }

        public Medico ObtenerMedicoPorUsuarioId(int idUsuario)
        {
            return context.Medicos.Include(m => m.Especialidades).FirstOrDefault(m => m.UsuarioId == idUsuario);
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
                          .Include(m => m.Usuario)
                          .Include(m => m.Usuario.EstadoUsuario)
                          .ToList();
        }

        public IReadOnlyCollection<Medico> ListarMedicosPorEspecialidad(int idEspecialidad)
        {
            return context.Medicos
                          .Include(m => m.Usuario)
                          .Include(m => m.Especialidades)
                          .Where(m => m.Especialidades.Any(e => e.EspecialidadId == idEspecialidad))
                          .ToList();
        }

        public Medico BuscarMedicoPorId(int id)
        {
            return context.Medicos
                          .Include(m => m.Usuario)
                          .Include(m => m.Especialidades)
                          .FirstOrDefault(m => m.PersonaId == id);
        }

        public bool MatriculaRepetida(Medico medico)
        {
            return context.Medicos.Any(m => m.Matricula == medico.Matricula && m.UsuarioId != medico.UsuarioId);
        }

        public bool EspecialidadTieneMedicosAsignados(int idEspecialidad)
        {
            return context.Medicos.Any(m => m.Especialidades.Any(e => e.EspecialidadId == idEspecialidad));
        }

    }
}
