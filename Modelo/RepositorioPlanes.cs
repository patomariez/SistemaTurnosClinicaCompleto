using Entidades.Core;
using Entidades.Parámetros;
using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioPlanes
    {
        private Context context;

        public RepositorioPlanes(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<Plan> Listar()
        {
            return context.Planes
                .Include(p => p.Empresa)
                .ToList()
                .AsReadOnly();
        }

        public void Agregar(Plan plan)
        {
            context.Planes.Add(plan);
            context.SaveChanges();
        }

        public void Modificar(Plan plan)
        {
            context.Planes.Update(plan);
            context.SaveChanges();
        }

        public void Eliminar(Plan plan)
        {
            context.Planes.Remove(plan);
            context.SaveChanges();
        }

        public Plan BuscarPlanPorId(int idPlan)
        {
            return context.Planes
                .Include(p => p.Empresa)
                .FirstOrDefault(p => p.PlanId == idPlan);
        }

        public bool EmpresaTienePlanesAsignados(int idEmpresa)
        {
            return context.Planes.Any(p => p.EmpresaId == idEmpresa);
        }

        public IReadOnlyCollection<Plan> ListarPlanesPorEmpresa(int idEmpresa)
        {
            return context.Planes
                .Where(p => p.EmpresaId == idEmpresa)
                .ToList()
                .AsReadOnly();
        }

        public bool PlanRepetido(Plan plan)
        {
            return context.Planes.Any(p => p.Nombre.Trim().ToLower() == plan.Nombre.Trim().ToLower() && p.PlanId != plan.PlanId && p.EmpresaId == plan.EmpresaId);
        }

    }
}
