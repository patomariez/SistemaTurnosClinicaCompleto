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

                var empresaRepetida = repositorioEmpresas.EmpresaRepetida(empresaNueva);
                if (empresaRepetida)
                {
                    throw new Exception($"Ya existe una empresa registrada con el nombre '{nombre.Trim()}'");
                }

                repositorioEmpresas.Agregar(empresaNueva);
            }
        }

        public void ModificarEmpresa(int empresaId, string nombre, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                var repositorioPlanes = new RepositorioPlanes(context);

                var empresaExistente = repositorioEmpresas.BuscarEmpresaPorId(empresaId);

                if (empresaExistente == null)
                {
                    throw new Exception("No se encontró la empresa seleccionada");
                }

                empresaExistente.Nombre = nombre;

                var empresaRepetida = repositorioEmpresas.EmpresaRepetida(empresaExistente);
                if (empresaRepetida)
                {
                    throw new Exception($"Ya existe una empresa registrada con el nombre '{nombre.Trim()}'");
                }

                if (idEstado == 2 && repositorioPlanes.EmpresaTienePlanesAsignados(empresaId))
                {
                    throw new Exception("No se puede inactivar la empresa porque tiene planes de obra social asociados");
                }

                repositorioEmpresas.Modificar(empresaExistente);
            }

        }

        public void EliminarEmpresa(int idEmpresa)
        {
            using (var context = new Context())
            {
                var repositorioEmpresas = new RepositorioEmpresas(context);
                var repositorioPlanes = new RepositorioPlanes(context);

                var empresa = repositorioEmpresas.BuscarEmpresaPorId(idEmpresa);

                if (empresa == null)
                {
                    throw new Exception("No se encontró la empresa seleccionada");
                }

                if (repositorioPlanes.EmpresaTienePlanesAsignados(idEmpresa))
                {
                    throw new Exception($"No se puede eliminar la empresa '{empresa.Nombre}' porque tiene planes asignados");
                }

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
