using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoEnRecepcion : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 6;
        public override string Nombre => "EnRecepcion";

        public TurnoEnRecepcion(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El paciente ya realizó el check-in en recepción");
        }

        public override void Cancelar()
        {
            turnoContexto.EstadoTurnoId = 5;
            turnoContexto.CambiarEstado(new TurnoCancelado(turnoContexto));
        }

        public override void IniciarAtencion()
        {
            turnoContexto.EstadoTurnoId = 7;
            turnoContexto.CambiarEstado(new TurnoEnAtencion(turnoContexto));
        }

        public override void MarcarAusente()
        {
            throw new Exception("El paciente ya hizo check-in en recepción. Si se retiró sin avisar, debe marcarse como Retirado sin atención");
        }

        public override void RegistrarCheckIn()
        {
            throw new Exception("El paciente ya se encuentra registrado en recepción");
        }

        public override void FinalizarAtencion()
        {
            throw new Exception("No se puede finalizar una atención que aún no fue iniciada");
        }

        public override void CancelarAtencion()
        {
            throw new Exception("El turno no se encuentra en atención");
        }

        public override void CancelarPorProfesional()
        {
            turnoContexto.EstadoTurnoId = 9;
            turnoContexto.CambiarEstado(new TurnoCanceladoPorProfesional(turnoContexto));
        }

        public override void MarcarRetiradoSinAtencion()
        {
            turnoContexto.EstadoTurnoId = 8;
            turnoContexto.CambiarEstado(new TurnoRetiradoSinAtencion(turnoContexto));
        }
    }
}
