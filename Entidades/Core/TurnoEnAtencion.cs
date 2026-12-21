using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoEnAtencion : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 7;
        public override string Nombre => "EnAtencion";

        public TurnoEnAtencion(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El turno ya se encuentra en atención");
        }

        public override void Cancelar()
        {
            throw new Exception("El turno ya se encuentra en atención. Cancele la atención primero");
        }

        public override void IniciarAtencion()
        {
            throw new Exception("El turno ya se encuentra en atención");
        }

        public override void MarcarAusente()
        {
            throw new Exception("No se puede marcar ausente un turno que ya se encuentra atendido");
        }

        public override void RegistrarCheckIn()
        {
            throw new Exception("El paciente ya ingresó a la atención");
        }

        public override void FinalizarAtencion()
        {
            turnoContexto.EstadoTurnoId = 3;
            turnoContexto.CambiarEstado(new TurnoAtendido(turnoContexto));
        }

        public override void CancelarAtencion()
        {
            turnoContexto.EstadoTurnoId = 6;
            turnoContexto.CambiarEstado(new TurnoEnRecepcion(turnoContexto));
        }

        public override void CancelarPorProfesional()
        {
            throw new Exception("No se puede Cancelar por profesionar un turno que está en atención. Cancele la atención primero");
        }

        public override void MarcarRetiradoSinAtencion()
        {
            throw new Exception("No se puede marcar como retirado un turno que está siendo atendido");
        }
    }
}
