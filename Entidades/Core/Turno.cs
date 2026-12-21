using Entidades.Parámetros;
using Entidades.Personas;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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
        public int DuracionMinutos { get; set;  }
        public Especialidad Especialidad { get; set; }
        public int EspecialidadId { get; set; }
        public EstadoTurno EstadoTurno { get; set; }
        public int EstadoTurnoId { get; set; }
        public Evolucion? Evolucion { get; set; }
        public int? EvolucionId { get; set; }

        [NotMapped]
        public EstadoTurnoBase EstadoLogico { get; set; }

        public Turno()
        {
            EstadoLogico = new TurnoPendiente(this);
            this.EstadoTurnoId = 1;
        }

        public void CambiarEstado(EstadoTurnoBase nuevoEstado)
        {
            EstadoLogico = nuevoEstado;
        }

        public void Confirmar()
        {
            EstadoLogico.Confirmar();
        }

        public void RegistrarCheckIn()
        {
            EstadoLogico.RegistrarCheckIn();
        }

        public void Cancelar() 
        {
            EstadoLogico.Cancelar();
        }

        public void CancelarAtencion()
        {
            EstadoLogico.CancelarAtencion();
        }

        public void CancelarPorProfesional()
        {
            EstadoLogico.CancelarPorProfesional();
        }

        public void IniciarAtencion()
        {
            EstadoLogico.IniciarAtencion();
        }

        public void FinalizarAtencion() 
        {
            EstadoLogico.FinalizarAtencion();
        }

        public void MarcarAusente() 
        {
            EstadoLogico.MarcarAusente();
        }

        public void MarcarRetiradoSinAtencion()
        {
            EstadoLogico.MarcarRetiradoSinAtencion();
        }

        public void RestaurarEstadoDesdeBD()
        {
            switch (this.EstadoTurnoId)
            {
                case 1: EstadoLogico = new TurnoPendiente(this); 
                    break;
                case 2: EstadoLogico = new TurnoConfirmado(this); 
                    break;
                case 3: EstadoLogico = new TurnoAtendido(this); 
                    break;
                case 4: EstadoLogico = new TurnoAusente(this); 
                    break;
                case 5: EstadoLogico = new TurnoCancelado(this); 
                    break;
                case 6: EstadoLogico = new TurnoEnRecepcion(this);
                    break;
                case 7: EstadoLogico = new TurnoEnAtencion(this);
                    break;
                case 8: EstadoLogico = new TurnoRetiradoSinAtencion(this);
                    break;
                case 9: EstadoLogico = new TurnoCanceladoPorProfesional(this);
                    break;
            }
        }
    }
}
