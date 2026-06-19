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
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                Accion accionNueva = new Accion();
                accionNueva.Nombre = nombre;
                accionNueva.Descripcion = descripcion;
                accionNueva.FormularioId = idFormulario;

                repositorioAcciones.Agregar(accionNueva);
            }

        }

        public void ModificarAccion(int accionId, string nombre, string descripcion, int idFormulario)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);

                var accionExistente = repositorioAcciones.BuscarAccionPorId(accionId);

                accionExistente.Nombre = nombre;
                accionExistente.Descripcion = descripcion;
                accionExistente.FormularioId = idFormulario;

                repositorioAcciones.Modificar(accionExistente);
            }

        }

        public void EliminarAccion(int idAccion)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                var accion = repositorioAcciones.BuscarAccionPorId(idAccion);

                repositorioAcciones.Eliminar(accion);
            }

        }

        public IReadOnlyCollection<Accion> ListarAcciones()
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                return repositorioAcciones.Listar();
            }
        }

        public IReadOnlyCollection<Accion> ListarAccionesPorFormulario(int idFormulario)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                return repositorioAcciones.ListarAccionesPorFormulario(idFormulario);
            }
        }
    }
}
