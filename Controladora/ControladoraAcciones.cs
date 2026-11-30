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

                if (repositorioAcciones.AccionRepetida(accionNueva))
                {
                    throw new Exception($"Ya existe una acción registrada con el nombre '{accionNueva.Nombre}' en ese formulario");
                }

                repositorioAcciones.Agregar(accionNueva);
            }

        }

        public void ModificarAccion(int accionId, string nombre, string descripcion, int idFormulario)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);

                var accionExistente = repositorioAcciones.BuscarAccionPorId(accionId);

                if (accionExistente == null)
                {
                    throw new Exception("No se encontró la acción seleccionada");
                }

                accionExistente.Nombre = nombre;
                accionExistente.Descripcion = descripcion;
                accionExistente.FormularioId = idFormulario;

                if (repositorioAcciones.AccionRepetida(accionExistente))
                {
                    throw new Exception($"Ya existe otra acción registrada con el nombre '{accionExistente.Nombre}' en ese formulario");
                }

                repositorioAcciones.Modificar(accionExistente);
            }
        }

        public void EliminarAccion(int idAccion)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                var repositorioUsuarios = new RepositorioUsuarios(context);
                var repositorioGrupos = new RepositorioGrupos(context);

                var accionExistente = repositorioAcciones.BuscarAccionPorId(idAccion);

                if (accionExistente == null)
                {
                    throw new Exception("No se encontró la acción seleccionada");
                }

                if (repositorioUsuarios.AccionTieneUsuarios(idAccion))
                {
                    throw new Exception($"No se puede eliminar la acción '{accionExistente.Nombre}' porque tiene usuarios asignados");
                }

                if (repositorioGrupos.ValidarAccionEnUso(idAccion))
                {
                    throw new Exception($"No se puede eliminar la acción '{accionExistente.Nombre}' porque tiene grupos asignados");
                }

                repositorioAcciones.Eliminar(accionExistente);
            }

        }

        public Accion BuscarAccionPorId(int idAccion)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                return repositorioAcciones.BuscarAccionPorId(idAccion);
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

        public IReadOnlyCollection<Accion> ListarAccionesPorModulo(int idModulo)
        {
            using (var context = new Context())
            {
                var repositorioAcciones = new RepositorioAcciones(context);
                return repositorioAcciones.ListarAccionesPorModulo(idModulo);
            }
        }
    }
}
