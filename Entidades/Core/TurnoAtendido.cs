using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoAtendido : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 3;
        public override string Nombre => "Atendido";

        public TurnoAtendido(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El turno ya está atendido");
        }

        public override void Cancelar()
        {
            throw new Exception("No podés cancelar un turno que ya fue atendido");
        }

        public override void Atender()
        {
            throw new Exception("El turno ya está atendido");
        }

        public override void MarcarAusente()
        {
            turnoContexto.EstadoTurnoId = 4;
            turnoContexto.CambiarEstado(new TurnoAusente(turnoContexto));
        }
    }
}
