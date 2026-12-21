using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Core
{
    [NotMapped]
    public abstract class EstadoTurnoBase
    {
        protected Turno turnoContexto;

        public abstract int EstadoTurnoId { get; }
        public abstract string Nombre { get; }

        public EstadoTurnoBase(Turno turno)
        {
            turnoContexto = turno;
        }

        public abstract void Confirmar();
        public abstract void Cancelar();
        public abstract void CancelarAtencion();
        public abstract void CancelarPorProfesional();
        public abstract void IniciarAtencion();
        public abstract void FinalizarAtencion();
        public abstract void RegistrarCheckIn();
        public abstract void MarcarAusente();
        public abstract void MarcarRetiradoSinAtencion();
    }
}
