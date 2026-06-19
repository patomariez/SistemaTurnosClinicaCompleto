using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoConfirmado : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 2;
        public override string Nombre => "Confirmado";

        public TurnoConfirmado(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El turno ya está confirmado");
        }

        public override void Cancelar()
        {
            turnoContexto.EstadoTurnoId = 5;
            turnoContexto.CambiarEstado(new TurnoCancelado(turnoContexto));
        }

        public override void Atender()
        {
            turnoContexto.EstadoTurnoId = 3;
            turnoContexto.CambiarEstado(new TurnoAtendido(turnoContexto));
        }

        public override void MarcarAusente()
        {
            throw new Exception("No podés marcar como ausente un turno que ya fue atendido.");
        }
    }
}
