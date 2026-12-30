using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Entidades.Seguridad
{
    public class Accion : Componente 
    {
        public int AccionId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public Formulario Formulario { get; set; }
        public int FormularioId { get; set; }

        public override bool TieneAcceso(int idAccion)
        {
            return this.AccionId == idAccion;
        }

        public override bool TieneAccesoAFormulario(int formularioId)
        {
            return this.FormularioId == formularioId;
        }
    }
}
