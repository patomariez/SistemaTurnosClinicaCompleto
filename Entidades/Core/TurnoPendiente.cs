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

        public override void IniciarAtencion()
        {
            throw new Exception("El paciente debe realizar el check-in en recepción antes de iniciar la atención");
        }

        public override void MarcarAusente()
        {
            turnoContexto.EstadoTurnoId = 4;
            turnoContexto.CambiarEstado(new TurnoAusente(turnoContexto));
        }

        public override void RegistrarCheckIn()
        {
            turnoContexto.EstadoTurnoId = 6;
            turnoContexto.CambiarEstado(new TurnoEnRecepcion(turnoContexto));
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
            throw new Exception("El paciente no registró check-in en recepción. Corresponde marcarlo como Ausente");
        }
    }
}
