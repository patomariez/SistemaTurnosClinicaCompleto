using Entidades.Parámetros;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Personas
{
    public class Medico : Persona
    {
        public int MedicoId { get; set; }
        public int Matricula {  get; set; }
        public virtual ICollection<Especialidad> Especialidades { get; set; } = new List<Especialidad>();
    }
}
