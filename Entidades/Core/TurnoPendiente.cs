using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoPendiente : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 1;
        public override string Nombre => "Pendiente";
        public TurnoPendiente(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            turnoContexto.EstadoTurnoId = 2;
            turnoContexto.CambiarEstado(new TurnoConfirmado(turnoContexto));
        }

        public override void Cancelar()
        {
            turnoContexto.EstadoTurnoId = 5;
            turnoContexto.CambiarEstado(new TurnoCancelado(turnoContexto));
        }

        public override void Atender()
        {
            throw new Exception("El paciente no puede ser atendido sin antes confirmar el turno");
        }

        public override void MarcarAusente()
        {
            throw new Exception("No podés marcar como ausente un turno que ni siquiera empezó");
        }
    }
}
