using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosGrupo
    {
        private Context context;

        public RepositorioEstadosGrupo(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoGrupo> Listar()
        {
            return context.Estados_Grupo.ToList().AsReadOnly();
        }

        public void Agregar(EstadoGrupo estado)
        {
            context.Estados_Grupo.Add(estado);
            context.SaveChanges();
        }

        public void Modificar(EstadoGrupo estado)
        {
            context.Estados_Grupo.Update(estado);
            context.SaveChanges();
        }

        public void Eliminar(EstadoGrupo estado)
        {
            context.Estados_Grupo.Remove(estado);
            context.SaveChanges();
        }

        public EstadoGrupo BuscarEstadoGrupoPorId(int id)
        {
            return context.Estados_Grupo.Find(id);
        }

        public bool EstadoGrupoRepetido(EstadoGrupo estado)
        {
            return context.Estados_Grupo.Any(e => e.Nombre.ToLower() == estado.Nombre.Trim().ToLower() && e.EstadoGrupoId != estado.EstadoGrupoId);
        }
    }
}
