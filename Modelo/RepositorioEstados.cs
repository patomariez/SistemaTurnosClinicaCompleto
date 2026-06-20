using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstados
    {
        private Context context;

        public RepositorioEstados(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<Estado> Listar()
        {
            return context.Estados.ToList().AsReadOnly();
        }

        public void Agregar(Estado estado)
        {
            context.Estados.Add(estado);
            context.SaveChanges();
        }

        public void Modificar(Estado estado)
        {
            context.Estados.Update(estado);
            context.SaveChanges();
        }

        public void Eliminar(Estado estado)
        {
            context.Estados.Remove(estado);
            context.SaveChanges();
        }

        public Estado BuscarEstadoPorId(int id)
        {
            return context.Estados.Find(id);
        }

    }
}
