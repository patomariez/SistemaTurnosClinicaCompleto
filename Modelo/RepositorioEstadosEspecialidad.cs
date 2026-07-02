using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosEspecialidad
    {
        private Context context;

        public RepositorioEstadosEspecialidad(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoEspecialidad> Listar()
        {
            return context.Estados_Especialidad.ToList().AsReadOnly();
        }

        public void Agregar(EstadoEspecialidad estado)
        {
            context.Estados_Especialidad.Add(estado);
            context.SaveChanges();
        }

        public void Modificar(EstadoEspecialidad estado)
        {
            context.Estados_Especialidad.Update(estado);
            context.SaveChanges();
        }

        public void Eliminar(EstadoEspecialidad estado)
        {
            context.Estados_Especialidad.Remove(estado);
            context.SaveChanges();
        }

        public EstadoEspecialidad BuscarEstadoPorId(int id)
        {
            return context.Estados_Especialidad.Find(id);
        }

    }
}
