using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraAcciones
    {
        private RepositorioAcciones repositorioAcciones = new RepositorioAcciones();

        private static ControladoraAcciones instancia;

        public static ControladoraAcciones Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraAcciones();
                }

                return instancia;
            }
        }

        public void AgregarAccion(string nombre, string descripcion, int idFormulario)
        {
            Accion accionNueva = new Accion();
            accionNueva.Nombre = nombre;
            accionNueva.Descripcion = descripcion;
            accionNueva.FormularioId = idFormulario;

            repositorioAcciones.Agregar(accionNueva);
        }

        public void ModificarAccion(int accionId, string nombre, string descripcion, int idFormulario)
        {
            var accionExistente = repositorioAcciones.BuscarAccionPorId(accionId);

            accionExistente.Nombre = nombre;
            accionExistente.Descripcion = descripcion;
            accionExistente.FormularioId = idFormulario;

            repositorioAcciones.Modificar(accionExistente);
        }

        public void EliminarAccion(int idAccion)
        {
            var accion = repositorioAcciones.BuscarAccionPorId(idAccion);

            repositorioAcciones.Eliminar(accion);
        }

        public IReadOnlyCollection<Accion> ListarAcciones()
        {
            return repositorioAcciones.Listar();
        }

        public IReadOnlyCollection<Accion> ListarAccionesPorFormulario(int idFormulario)
        {
            return repositorioAcciones.ListarAccionesPorFormulario(idFormulario);
        }
    }
}
