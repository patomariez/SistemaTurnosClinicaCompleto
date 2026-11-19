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
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);

                Plan planNuevo = new Plan();
                planNuevo.Nombre = nombre;
                planNuevo.Descuento = descuento;
                planNuevo.EmpresaId = idEmpresa;

                var planRepetido = repositorioPlanes.PlanRepetido(planNuevo);

                if (planRepetido)
                {
                    throw new Exception($"La obra social seleccionada ya tiene registrado un plan llamado '{nombre.Trim()}'");
                }

                repositorioPlanes.Agregar(planNuevo);
            }
        }

        public void ModificarPlan(int idPlan, string nombre, decimal descuento, int idEmpresa, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);

                var planExistente = repositorioPlanes.BuscarPlanPorId(idPlan);

                if (planExistente == null)
                {
                    throw new Exception("No se encontró el plan seleccionado");
                }

                planExistente.Nombre = nombre;
                planExistente.Descuento = descuento;
                planExistente.EmpresaId = idEmpresa;

                var planRepetido = repositorioPlanes.PlanRepetido(planExistente);

                if (planRepetido)
                {
                    throw new Exception($"La obra social seleccionada ya tiene registrado un plan llamado '{nombre.Trim()}'");
                }

                repositorioPlanes.Modificar(planExistente);
            }

        }

        public void EliminarPlan(int idPlan)
        {
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);
                var repositorioPacientes = new RepositorioPacientes(context);

                var plan = repositorioPlanes.BuscarPlanPorId(idPlan);

                if (plan == null)
                {
                    throw new Exception("No se encontró el plan seleccionado");
                }

                var planEnUso = repositorioPacientes.PlanTienePacientes(idPlan);

                if (planEnUso)
                {
                    throw new Exception($"No se puede eliminar el plan '{plan.Nombre}' porque hay pacientes que lo tienen asignado");
                }

                repositorioPlanes.Eliminar(plan);
            }

        }


        public IReadOnlyCollection<Plan> ListarPlanes()
        {
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);
                return repositorioPlanes.Listar();
            }
        }

        public IReadOnlyCollection<Plan> ListarPlanesPorEmpresa(int idEmpresa)
        {
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);
                return repositorioPlanes.ListarPlanesPorEmpresa(idEmpresa);
            }
        }

        public Plan BuscarPlanPorId(int idPlan)
        {
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);
                return repositorioPlanes.BuscarPlanPorId(idPlan);
            }
        }

        public bool ValidarEmpresaEnUso(int idEmpresa)
        {
            using (var context = new Context())
            {
                var repositorioPlanes = new RepositorioPlanes(context);
                return repositorioPlanes.EmpresaTienePlanesAsignados(idEmpresa);
            }
        }
    }
}
