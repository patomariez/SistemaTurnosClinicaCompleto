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
    public class ControladoraPlanes
    {
        private RepositorioPlanes repositorioPlanes = new RepositorioPlanes();

        private static ControladoraPlanes instancia;

        public static ControladoraPlanes Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraPlanes();
                }

                return instancia;
            }
        }

        public void AgregarPlan(string nombre, decimal descuento, int idEmpresa)
        {
            Plan planNuevo = new Plan();
            planNuevo.Nombre = nombre;
            planNuevo.Descuento = descuento;
            planNuevo.EmpresaId = idEmpresa;
            planNuevo.EstadoId = 1;

            repositorioPlanes.Agregar(planNuevo);
        }

        public void ModificarPlan(int idPlan, string nombre, decimal descuento, int idEmpresa, int idEstado)
        {
            var planExistente = repositorioPlanes.BuscarPlanPorId(idPlan);

            planExistente.Nombre = nombre;
            planExistente.Descuento = descuento;
            planExistente.EmpresaId = idEmpresa;
            planExistente.EstadoId = idEstado;

            repositorioPlanes.Modificar(planExistente);
        }

        public void EliminarPlan(int idPlan)
        {
            var plan = repositorioPlanes.BuscarPlanPorId(idPlan);

            repositorioPlanes.Eliminar(plan);
        }


        public IReadOnlyCollection<Plan> ListarPlanes()
        {
            return repositorioPlanes.Listar();
        }

        public IReadOnlyCollection<Plan> ListarPlanesPorEmpresa(int idEmpresa)
        {
            return repositorioPlanes.ListarPlanesPorEmpresa(idEmpresa);
        }

        public bool ValidarEmpresaEnUso(int idEmpresa)
        {
            return repositorioPlanes.EmpresaTienePlanesAsignados(idEmpresa);
        }
    }
}
