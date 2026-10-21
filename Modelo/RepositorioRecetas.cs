using Entidades.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioRecetas
    {
        private Context context;

        public RepositorioRecetas(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public Receta BuscarRecetaPorId(int id)
        {
            return context.Recetas.FirstOrDefault(r => r.RecetaId == id);
        }
    }
}
