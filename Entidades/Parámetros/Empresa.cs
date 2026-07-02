using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Parámetros
{
    public class Empresa
    {
        public int EmpresaId { get; set; }
        public string Nombre { get; set; }
        public virtual ICollection<Plan> Planes { get; set; } = new List<Plan>();
        /*public Estado Estado { get; set; }
        public int EstadoId { get; set; }*/
    }
}
