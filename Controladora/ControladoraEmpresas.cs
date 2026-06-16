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
        private RepositorioEmpresas repositorioEmpresas = new RepositorioEmpresas();
        private RepositorioEstados repositorioEstados = new RepositorioEstados();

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
            Empresa empresaNueva = new Empresa();
            empresaNueva.Nombre = nombre;
            empresaNueva.EstadoId = 1;

            repositorioEmpresas.Agregar(empresaNueva);
        }

        public void ModificarEmpresa(int empresaId, string nombre, int idEstado)
        {
            var empresaExistente = repositorioEmpresas.BuscarEmpresaPorId(empresaId);

            empresaExistente.Nombre = nombre;
            empresaExistente.EstadoId = idEstado;

            repositorioEmpresas.Modificar(empresaExistente);
        }

        public void EliminarEmpresa(int idEmpresa)
        {
            var empresa = repositorioEmpresas.BuscarEmpresaPorId(idEmpresa);

            repositorioEmpresas.Eliminar(empresa);
        }

        public IReadOnlyCollection<Empresa> ListarEmpresas()
        {
            return repositorioEmpresas.Listar();
        }
    }

}
