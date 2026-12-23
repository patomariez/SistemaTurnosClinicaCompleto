using Entidades.Core;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosMedico
    {
        private Context context;

        public RepositorioEstadosMedico(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoMedico> Listar()
        {
            return context.Estados_Medico.ToList().AsReadOnly();
        }

        public void Agregar(EstadoMedico estadoMedico)
        {
            context.Estados_Medico.Add(estadoMedico);
            context.SaveChanges();
        }

        public void Modificar(EstadoMedico estadoMedico)
        {
            context.Estados_Medico.Update(estadoMedico);
            context.SaveChanges();
        }

        public void Eliminar(EstadoMedico estadoMedico)
        {
            context.Estados_Medico.Remove(estadoMedico);
            context.SaveChanges();
        }

        public EstadoMedico BuscarEstadoMedicoPorId(int id)
        {
            return context.Estados_Medico.Find(id);
        }

        public bool EstadoMedicoRepetido(EstadoMedico estadoMedico)
        {
            return context.Estados_Medico.Any(e => e.Nombre.Trim().ToLower() == estadoMedico.Nombre.Trim().ToLower() && e.EstadoMedicoId != estadoMedico.EstadoMedicoId);
        }

    }
}
