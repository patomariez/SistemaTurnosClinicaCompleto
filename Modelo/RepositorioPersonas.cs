using Entidades.Core;
using Entidades.Personas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioPersonas
    {
        private Context context;

        public RepositorioPersonas()
        {
            context = new Context();
        }

        public IReadOnlyCollection<Persona> Listar()
        {
            return context.Personas.ToList().AsReadOnly();
        }

        public void Agregar(Persona persona)
        {
            context.Personas.Add(persona);
            context.SaveChanges();
        }

        public void Modificar(Persona persona)
        {
            context.Personas.Update(persona);
            context.SaveChanges();
        }

        public void Eliminar(Persona persona)
        {
            context.Personas.Remove(persona);
            context.SaveChanges();
        }

    }
}
