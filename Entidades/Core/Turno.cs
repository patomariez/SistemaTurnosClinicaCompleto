using Entidades.Parámetros;
using Entidades.Personas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class Turno
    {
        public int TurnoId { get; set; }
        public Paciente Paciente { get; set; }
        public int PacienteId {  get; set; }
        public Medico Medico { get; set; }
        public int MedicoId { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly Hora { get; set; }
        public Especialidad Especialidad { get; set; }
        public int EspecialidadId { get; set; }
        public EstadoTurnoBase EstadoTurno { get; set; }
        public int EstadoTurnoId { get; set; }

        public Turno()
        {
            EstadoTurno = new TurnoPendiente(this);
            this.EstadoTurnoId = 1;
        }

        public void CambiarEstado(EstadoTurnoBase nuevoEstado)
        {
            EstadoTurno = nuevoEstado;
        }

        public void Confirmar()
        {
            EstadoTurno.Confirmar();
        }

        public void Cancelar() 
        {
            EstadoTurno.Cancelar();
        }

        public void Atender() 
        {
            EstadoTurno.Atender();
        }

        public void MarcarAusente() 
        {
            EstadoTurno.MarcarAusente();
        }


        public void RestaurarEstadoDesdeBD()
        {
            switch (this.EstadoTurnoId)
            {
                case 1: EstadoTurno = new TurnoPendiente(this); break;
                case 2: EstadoTurno = new TurnoConfirmado(this); break;
                case 3: EstadoTurno = new TurnoAtendido(this); break;
                case 4: EstadoTurno = new TurnoAusente(this); break;
                case 5: EstadoTurno = new TurnoCancelado(this); break;
            }
        }
    }
}
