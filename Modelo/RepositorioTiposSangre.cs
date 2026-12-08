using Entidades.Core;
using Entidades.Parámetros;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioTiposSangre
    {
        private Context context;

        public RepositorioTiposSangre(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<TipoSangre> Listar()
        {
            return context.Tipos_Sangre
                .ToList()
                .AsReadOnly();
        }

        public void Agregar(TipoSangre tipo)
        {
            context.Tipos_Sangre.Add(tipo);
            context.SaveChanges();
        }

        public void Modificar(TipoSangre tipo)
        {
            context.Tipos_Sangre.Update(tipo);
            context.SaveChanges();
        }

        public void Eliminar(TipoSangre tipo)
        {
            context.Tipos_Sangre.Remove(tipo);
            context.SaveChanges();
        }

        public TipoSangre BuscarTipoSangrePorId(int id)
        {
            return context.Tipos_Sangre.Find(id);
        }

        public bool TipoRepetido(TipoSangre tipoSangre)
        {
            return context.Tipos_Sangre.Any(t => t.Grupo.Trim().ToLower() == tipoSangre.Grupo.Trim().ToLower() && t.Factor.Trim() == tipoSangre.Factor.Trim() && t.TipoSangreId != tipoSangre.TipoSangreId);
        }

    }
}
