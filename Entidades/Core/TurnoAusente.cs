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

        public override void FinalizarAtencion()
        {
            throw new Exception("El turno ya finalizó");
        }

        public override void MarcarAusente()
        {
            throw new Exception("El turno ya finalizó");
        }

        public override void RegistrarCheckIn()
        {
            throw new Exception("El turno ya finalizó");
        }

        public override void IniciarAtencion()
        {
            throw new Exception("El turno ya finalizó");
        }

        public override void CancelarPorProfesional()
        {
            throw new Exception("No se puede cancelar un turno que ya finalizó");
        }

        public override void CancelarAtencion()
        {
            throw new Exception("No se puede cancelar un turno que ya finalizó");
        }

        public override void MarcarRetiradoSinAtencion()
        {
            throw new Exception("El turno ya finalizó");
        }
    }
}
