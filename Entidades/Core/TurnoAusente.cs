using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoAusente : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 4;
        public override string Nombre => "Ausente";

        public TurnoAusente(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El turno ya finalizó");
        }

        public override void Cancelar()
        {
            throw new Exception("No podés cancelar un turno que ya fue atendido");
        }

        public override void Atender()
        {
            throw new Exception("El turno ya finalizó");
        }

        public override void MarcarAusente()
        {
            throw new Exception("El turno ya está finalizado");
        }
    }
}
