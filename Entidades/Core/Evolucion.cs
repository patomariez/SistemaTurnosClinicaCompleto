using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class Evolucion
    {
        public int EvolucionId { get; set; }
        public string Sintomas { get; set; }
        public string Diagnostico { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
        public Turno Turno { get; set; }
        public int TurnoId { get; set; }
        public List<Receta> Recetas { get; set; } = new List<Receta>();
        public List<Certificado> Certificados { get; set; } = new List<Certificado>();
    }
}
