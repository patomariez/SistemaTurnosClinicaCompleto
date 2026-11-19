using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraModulos
    {
        private static ControladoraModulos instancia;

        public static ControladoraModulos Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraModulos();
                }

                return instancia;
            }
        }

        public void AgregarModulo(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioModulos = new RepositorioModulos(context);

                Modulo moduloNuevo = new Modulo();
                moduloNuevo.Nombre = nombre;

                if (repositorioModulos.ModuloRepetido(moduloNuevo))
                {
                    throw new Exception($"Ya existe el módulo '{moduloNuevo.Nombre}'");
                }

                repositorioModulos.Agregar(moduloNuevo);
            }
        }

        public void ModificarModulo(int id, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioModulos = new RepositorioModulos(context);

                var moduloExistente = repositorioModulos.BuscarModuloPorId(id);

                if (moduloExistente == null)
                {
                    throw new Exception("No se encontró el módulo seleccionado");
                }

                moduloExistente.Nombre = nombre.Trim().ToUpper();

                if (repositorioModulos.ModuloRepetido(moduloExistente))
                {
                    throw new Exception($"Ya existe otro módulo con el nombre '{moduloExistente.Nombre}'");
                }

                repositorioModulos.Modificar(moduloExistente);
            }
        }

        public void EliminarModulo(int idModulo)
        {
            using (var context = new Context())
            {
                var repositorioModulos = new RepositorioModulos(context);
                var repositorioFormularios = new RepositorioFormularios(context);

                var moduloExistente = repositorioModulos.BuscarModuloPorId(idModulo);

                if (moduloExistente == null)
                {
                    throw new Exception("No se encontró el módulo seleccionado");
                }

                if (repositorioFormularios.ModuloTieneFormularios(idModulo))
                {
                    throw new Exception("No se puede eliminar el módulo porque tiene formularios asociados");
                }

                repositorioModulos.Eliminar(moduloExistente);
            }
        }

        public Modulo BuscarModuloPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioModulos = new RepositorioModulos(context);

                return repositorioModulos.BuscarModuloPorId(id);
            }
        }


        public IReadOnlyCollection<Modulo> ListarModulos()
        {
            using (var context = new Context())
            {
                var repositorioModulos = new RepositorioModulos(context);
                return repositorioModulos.Listar();
            } 
        }
    }
}
