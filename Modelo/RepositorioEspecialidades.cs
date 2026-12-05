using Entidades.Core;
using Entidades.Parámetros;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEspecialidades
    {
        private Context context;

        public RepositorioEspecialidades(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Especialidad especialidad)
        {
            context.Especialidades.Add(especialidad);
            context.SaveChanges();
        }

        public void Modificar(Especialidad especialidad)
        {
            context.Especialidades.Update(especialidad);
            context.SaveChanges();
        }

        public void Eliminar(Especialidad especialidad)
        {
            context.Especialidades.Remove(especialidad);
            context.SaveChanges();
        }

        public IReadOnlyCollection<Especialidad> Listar()
        {
            return context.Especialidades
                .Include(e => e.Estado)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Especialidad> ListarActivas()
        {
            return context.Especialidades
                .Include(e => e.Estado)
                .Where(e => e.EstadoEspecialidadId == 1)
                .ToList()
                .AsReadOnly();
        }

        public bool EspecialidadRepetida(Especialidad especialidad)
        {
            return context.Especialidades.Any(e => e.Nombre.Trim().ToLower() == especialidad.Nombre.Trim().ToLower() && e.EspecialidadId != especialidad.EspecialidadId);
        }

        public bool EstadoEspecialidadEnUso(int idEstadoEspecialidad)
        {
            return context.Especialidades.Any(e => e.EstadoEspecialidadId == idEstadoEspecialidad);
        }

        public Especialidad BuscarEspecialidadPorId(int id)
        {
            return context.Especialidades.Find(id);
        }

    }
}
