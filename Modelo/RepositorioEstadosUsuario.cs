using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosUsuario
    {
        private Context context;

        public RepositorioEstadosUsuario(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoUsuario> Listar()
        {
            return context.Estados_Usuario.ToList().AsReadOnly();
        }

        public void Agregar(EstadoUsuario estado)
        {
            context.Estados_Usuario.Add(estado);
            context.SaveChanges();
        }

        public void Modificar(EstadoUsuario estado)
        {
            context.Estados_Usuario.Update(estado);
            context.SaveChanges();
        }

        public void Eliminar(EstadoUsuario estado)
        {
            context.Estados_Usuario.Remove(estado);
            context.SaveChanges();
        }

        public EstadoUsuario BuscarEstadoPorId(int id)
        {
            return context.Estados_Usuario.Find(id);
        }

        public bool EstadoUsuarioRepetido(EstadoUsuario estado)
        {
            return context.Estados_Usuario.Any(e => e.Nombre.ToLower() == estado.Nombre.Trim().ToLower() && e.EstadoUsuarioId != estado.EstadoUsuarioId);
        }
    }
}
