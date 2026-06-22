using Entidades.Parámetros;
using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEmpresas
    {
        private static ControladoraEmpresas instancia;

        public static ControladoraEmpresas Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEmpresas();
                }

                return instancia;
            }
        }

        public void AgregarEmpresa(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                Empresa empresaNueva = new Empresa();
                empresaNueva.Nombre = nombre;
                empresaNueva.EstadoId = 1;

                repositorioEmpresas.Agregar(empresaNueva);
            }
        }

        public void ModificarEmpresa(int empresaId, string nombre, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                var empresaExistente = repositorioEmpresas.BuscarEmpresaPorId(empresaId);

                empresaExistente.Nombre = nombre;
                empresaExistente.EstadoId = idEstado;

                repositorioEmpresas.Modificar(empresaExistente);
            }

        }

        public void EliminarEmpresa(int idEmpresa)
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                var empresa = repositorioEmpresas.BuscarEmpresaPorId(idEmpresa);

                repositorioEmpresas.Eliminar(empresa);
            }
        }

        public IReadOnlyCollection<Empresa> ListarEmpresas()
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                return repositorioEmpresas.Listar();
            }
        }

        public Empresa BuscarEmpresaPorId(int idEmpresa)
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                return repositorioEmpresas.BuscarEmpresaPorId(idEmpresa);
            }
        }
    }
}
