using Entidades.Core;
using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioGrupos
    {
        private Context context;

        public RepositorioGrupos(Context contextoCompartido)
        {
            context = contextoCompartido;
        }

        public IReadOnlyCollection<Grupo> Listar()
        {
            return context.Grupos.Include(g => g.Acciones).ToList().AsReadOnly();
        }

        public void Agregar(Grupo grupo)
        {
            context.Grupos.Add(grupo);
            context.SaveChanges();
        }

        public void Modificar(Grupo grupo)
        {
            context.Entry(grupo).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            context.SaveChanges();
        }

        public void Eliminar(Grupo grupo)
        {
            context.Grupos.Remove(grupo);
            context.SaveChanges();
        }

        public Grupo BuscarGrupoPorId(int id)
        {
            return context.Grupos
                          .Include(g => g.Acciones)
                          .FirstOrDefault(g => g.GrupoId == id);
        }

        public bool ValidarAccionEnUso(int idAccion)
        {
            return context.Grupos.Any(g => g.Acciones.Any(a => a.AccionId == idAccion));
        }

    }
}
