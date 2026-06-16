using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Vista.Composite
{
    public class ModuloMenu : ComponenteMenu
    {
        private List<ComponenteMenu> _hijos = new List<ComponenteMenu>();

        public ModuloMenu(string nombre, int accionId) : base(nombre, accionId) { }

        public void Agregar(ComponenteMenu componente)
        {
            _hijos.Add(componente);
        }

        public override ToolStripItem GenerarControl(Usuario usuarioActivo)
        {
            // Primero validamos si el usuario tiene acceso a este módulo en general
            if (!usuarioActivo.TienePermiso(AccionRequeridaId))
            {
                return null;
            }

            // Creamos el botón desplegable principal
            ToolStripMenuItem menuPrincipal = new ToolStripMenuItem(Nombre);

            // Recorremos los hijos (formularios u otros módulos)
            foreach (var hijo in _hijos)
            {
                ToolStripItem controlHijo = hijo.GenerarControl(usuarioActivo);

                // Si el hijo se generó (es decir, tenía permiso), lo agregamos al menú
                if (controlHijo != null)
                {
                    menuPrincipal.DropDownItems.Add(controlHijo);
                }
            }

            // Si después de revisar los hijos, la carpeta quedó vacía, no la mostramos
            if (menuPrincipal.DropDownItems.Count == 0)
            {
                return null;
            }

            return menuPrincipal;
        }
    }
}
*/