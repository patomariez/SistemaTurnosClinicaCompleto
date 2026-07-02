using Entidades.Personas;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Parámetros
{
    public class Especialidad
    {
        public int EspecialidadId { get; set; }
        public string Nombre { get; set; }
        public EstadoEspecialidad Estado { get; set; }
        public int EstadoEspecialidadId { get; set; }
        public virtual ICollection<Medico> Medicos { get; set; } = new List<Medico>();
    }
}
