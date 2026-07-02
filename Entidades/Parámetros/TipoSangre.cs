using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Parámetros
{
    public class TipoSangre
    {
        public int TipoSangreId { get; set; }
        public string Grupo { get; set; }
        public string Factor {  get; set; }
        /*public Estado Estado { get; set; }
        public int EstadoId { get; set; }*/

        public string GrupoYFactor
        {
            get { return $"{Grupo}{Factor}"; }
        }
    }
}
