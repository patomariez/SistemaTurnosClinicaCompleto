using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace Vista.Composite
{
    public class ItemFormulario : ComponenteMenu
    {
        private Form _formularioAbrir;

        public ItemFormulario(string nombre, int accionId, Form formularioAbrir)
            : base(nombre, accionId)
        {
            _formularioAbrir = formularioAbrir;
        }

        public override ToolStripItem GenerarControl(Usuario usuarioActivo)
        {
            // Validamos si el usuario tiene la acción en su grupo
            if (!usuarioActivo.Acciones.Contains(AccionRequeridaId))
            {
                return null; // Si no tiene permiso, no devolvemos nada
            }

            // Creamos el botón visual
            ToolStripMenuItem item = new ToolStripMenuItem(Nombre);

            // Le asignamos el evento Click para que abra la pantalla
            item.Click += (sender, e) =>
            {
                _formularioAbrir.Show(); // O ShowDialog() dependiendo de tu lógica
            };

            return item;
        }
    }
}*/
