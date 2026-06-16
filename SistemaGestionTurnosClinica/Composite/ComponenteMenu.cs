using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vista.Composite
{
    public class ComponenteMenu
    {
        public string Nombre { get; set; }
        public int AccionRequeridaId { get; set; }

        public ComponenteMenu(string nombre, int accionId)
        {
            Nombre = nombre;
            AccionRequeridaId = accionId;
        }

        //public abstract ToolStripItem GenerarControl(Usuario usuarioActivo);
    }
}
