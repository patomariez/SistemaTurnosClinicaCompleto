using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Accion : Componente 
    {
        public int AccionId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public Formulario Formulario { get; set; }
        public int FormularioId { get; set; }

        public override bool TieneAcceso(string nombreFormulario)
        {
            return string.Equals(this.Formulario?.Nombre.Trim(), nombreFormulario.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
