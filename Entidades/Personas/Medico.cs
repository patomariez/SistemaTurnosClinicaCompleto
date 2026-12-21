using Entidades.Parámetros;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Personas
{
    public class Medico
    {
        public int MedicoId { get; set; }
        public Persona Persona { get; set; }
        public int PersonaId { get; set; }

        public int Matricula { get; set; }
        public EstadoMedico EstadoMedico { get; set; }
        public int EstadoMedicoId { get; set; }

        public virtual ICollection<Especialidad> Especialidades { get; set; } = new List<Especialidad>();
    }
}
