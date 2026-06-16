using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Grupo
    {
        public int GrupoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public virtual ICollection<Accion> Acciones { get; set; } = new List<Accion>();
        public Estado Estado { get; set; }
        public int EstadoId { get; set; }

    }
}
