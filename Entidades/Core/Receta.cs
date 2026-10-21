using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class Receta
    {
        public int RecetaId { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Prescripcion { get; set; }
        public Evolucion Evolucion { get; set; }
        public int EvolucionId { get; set; }

    }
}
