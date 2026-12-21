using Entidades.Personas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class HorarioAtencion
    {
        public int HorarioAtencionId { get; set; }
        public Medico Medico { get; set; }
        public int MedicoId { get; set; }
        public string Dia { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin {  get; set; }
        public int DuracionMinutos { get; set; }
    }
}
