using Entidades.Core;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosTurno
    {
        private Context context;

        public RepositorioEstadosTurno(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoTurno> Listar()
        {
            return context.Estados_Turno.ToList().AsReadOnly();
        }

        public void Agregar(EstadoTurno estadoTurno)
        {
            context.Estados_Turno.Add(estadoTurno);
            context.SaveChanges();
        }

        public void Modificar(EstadoTurno estadoTurno)
        {
            context.Estados_Turno.Update(estadoTurno);
            context.SaveChanges();
        }

        public void Eliminar(EstadoTurno estadoTurno)
        {
            context.Estados_Turno.Remove(estadoTurno);
            context.SaveChanges();
        }

        public EstadoTurno BuscarEstadoTurnoPorId(int id)
        {
            return context.Estados_Turno.Find(id);
        }

        public bool EstadoTurnoRepetido(EstadoTurno estadoTurno)
        {
            return context.Estados_Turno.Any(e => e.Nombre.Trim().ToLower() == estadoTurno.Nombre.Trim().ToLower() && e.EstadoTurnoId != estadoTurno.EstadoTurnoId);
        }
    }
}
