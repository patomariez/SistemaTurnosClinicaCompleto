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
            throw new Exception("El turno ya fue atendido");
        }

        public override void Cancelar()
        {
            throw new Exception("No se puede cancelar un turno que ya fue atendido");
        }

        public override void FinalizarAtencion()
        {
            throw new Exception("El turno ya fue atendido");
        }

        public override void MarcarAusente()
        {
            throw new Exception("No podés marcar como ausente un turno que ya fue atendido");
        }

        public override void RegistrarCheckIn()
        {
            throw new Exception("El turno ya fue atendido");
        }

        public override void IniciarAtencion()
        {
            throw new Exception("El turno ya fue atendido");
        }

        public override void CancelarAtencion()
        {
            throw new Exception("No se puede cancelar un turno que ya fue atendido");
        }

        public override void CancelarPorProfesional()
        {
            throw new Exception("No se puede cancelar un turno que ya fue atendido");
        }

        public override void MarcarRetiradoSinAtencion()
        {
            throw new Exception("No se puede marcar como retirado un turno que ya fue atendido");
        }
    }
}
