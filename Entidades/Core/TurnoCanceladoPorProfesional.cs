using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoCanceladoPorProfesional : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 9;
        public override string Nombre => "CanceladoPorProfesional";

        public TurnoCanceladoPorProfesional(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El turno fue cancelado por el profesional");
        }

        public override void Cancelar()
        {
            throw new Exception("No se puede cancelar un turno que fue cancelado por el profesional");
        }

        public override void IniciarAtencion()
        {
            throw new Exception("El turno fue cancelado por el profesional");
        }

        public override void MarcarAusente()
        {
            throw new Exception("El turno fue cancelado por el profesional");
        }

        public override void RegistrarCheckIn()
        {
            throw new Exception("El turno fue cancelado por el profesional");
        }

        public override void FinalizarAtencion()
        {
            throw new Exception("El turno fue cancelado por el profesional");
        }

        public override void CancelarAtencion()
        {
            throw new Exception("No se puede cancelar un turno que fue cancelado por el profesional");
        }

        public override void CancelarPorProfesional()
        {
            throw new Exception("El turno ya se encuentra cancelado por el profesional");
        }

        public override void MarcarRetiradoSinAtencion()
        {
            throw new Exception("El turno fue cancelado por el profesional");
        }

    }
}
