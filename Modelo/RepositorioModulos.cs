using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioModulos
    {
        private Context context;

        public RepositorioModulos(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<Modulo> Listar()
        {
            return context.Modulos
                .ToList()
                .AsReadOnly();
        }

        public void Agregar(Modulo modulo)
        {
            context.Modulos.Add(modulo);
            context.SaveChanges();
        }

        public void Modificar(Modulo modulo)
        {
            context.Modulos.Update(modulo);
            context.SaveChanges();
        }

        public void Eliminar(Modulo modulo)
        {
            context.Modulos.Remove(modulo);
            context.SaveChanges();
        }

        public Modulo BuscarModuloPorId(int id)
        {
            return context.Modulos.Find(id);
        }

        public bool ModuloRepetido(Modulo modulo)
        {
            return context.Modulos.Any(m => m.Nombre.Trim().ToLower() == modulo.Nombre.Trim().ToLower() && m.ModuloId != modulo.ModuloId);
        }
    }
}
