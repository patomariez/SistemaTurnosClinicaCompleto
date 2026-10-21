using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class Certificado
    {
        public int CertificadoId { get; set; }
        public string Descripcion { get; set; }
        public int DiasReposo { get; set; }
        public string Diagnostico { get; set; }
        public DateTime FechaEmision { get; set; }
        public Evolucion Evolucion { get; set; }
        public int EvolucionId { get; set; }
    }
}
