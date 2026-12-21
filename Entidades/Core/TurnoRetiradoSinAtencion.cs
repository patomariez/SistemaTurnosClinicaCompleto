using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class TurnoRetiradoSinAtencion : EstadoTurnoBase
    {
        public override int EstadoTurnoId => 8;
        public override string Nombre => "RetiradoSinAtencion";

        public TurnoRetiradoSinAtencion(Turno turno) : base(turno) { }

        public override void Confirmar()
        {
            throw new Exception("El turno ya finalizó como Retirado sin atención");
        }

        public override void Cancelar()
        {
            throw new Exception("No se puede cancelar un turno donde el paciente se retiró sin atención");
        }

        public override void IniciarAtencion()
        {
            throw new Exception("El turno ya finalizó como Retirado sin atención");
        }

        public override void MarcarAusente()
        {
            throw new Exception("El turno ya finalizó como Retirado sin atención");
        }

        public override void RegistrarCheckIn()
        {
            throw new Exception("El turno ya finalizó como Retirado sin atención");
        }

        public override void FinalizarAtencion()
        {
            throw new Exception("El turno ya finalizó como Retirado sin atención");
        }

        public override void CancelarAtencion()
        {
            throw new Exception("No se puede cancelar un turno donde el paciente se retiró sin atención");
        }

        public override void CancelarPorProfesional()
        {
            throw new Exception("No se puede cancelar un turno donde el paciente se retiró sin atención");
        }

        public override void MarcarRetiradoSinAtencion()
        {
            throw new Exception("El turno ya se encuentra registrado como Retirado sin atención");
        }
    }
}
