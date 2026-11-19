using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraFormularios
    {
        private static ControladoraFormularios instancia;

        public static ControladoraFormularios Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraFormularios();
                }

                return instancia;
            }
        }

        public void AgregarFormulario(string nombre, int idModulo)
        {
            using (var context = new Context())
            {
                var repositorioFormularios = new RepositorioFormularios(context);

                Formulario formNuevo = new Formulario();
                formNuevo.Nombre = nombre;
                formNuevo.ModuloId = idModulo;

                if (repositorioFormularios.FormularioRepetido(formNuevo))
                {
                    throw new Exception($"Ya existe el formulario '{formNuevo.Nombre}' en ese módulo");
                }

                repositorioFormularios.Agregar(formNuevo);
            }
        }

        public void ModificarFormulario(int idFormulario, string nombre, int idModulo)
        {
            using (var context = new Context())
            {
                var repositorioFormularios = new RepositorioFormularios(context);

                var formExistente = repositorioFormularios.BuscarFormularioPorId(idFormulario);

                if (formExistente == null)
                {
                    throw new Exception("No se encontró el formulario seleccionado");
                }

                formExistente.Nombre = nombre.Trim();
                formExistente.ModuloId = idModulo;

                if (repositorioFormularios.FormularioRepetido(formExistente))
                {
                    throw new Exception($"Ya existe el formulario '{formExistente.Nombre}' en ese módulo");
                }

                repositorioFormularios.Modificar(formExistente);
            }
        }

        public void EliminarFormulario(int idFormulario)
        {
            using (var context = new Context())
            {
                var repositorioFormularios = new RepositorioFormularios(context);
                var repositorioAcciones = new RepositorioAcciones(context);

                var formExistente = repositorioFormularios.BuscarFormularioPorId(idFormulario);

                if (formExistente == null)
                {
                    throw new Exception("No se encontró el formulario seleccionado");
                }

                if (repositorioAcciones.FormularioTieneAcciones(idFormulario))
                {
                    throw new Exception("No se puede eliminar el formulario porque tiene acciones asociadas");
                }

                repositorioFormularios.Eliminar(formExistente);
            }
        }

        public IReadOnlyCollection<Formulario> ListarFormularios()
        {
            using (var context  = new Context()) 
            {
                var repositorioFormularios = new RepositorioFormularios(context);
                return repositorioFormularios.Listar();
            }
        }

        public IReadOnlyCollection<Formulario> ListarFormulariosPorModulo (int idModulo)
        {
            using (var context = new Context())
            {
                var repositorioFormularios = new RepositorioFormularios(context);
                return repositorioFormularios.ListarFormulariosPorModulo(idModulo);
            }
        }
    }
}
