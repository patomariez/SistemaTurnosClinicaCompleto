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
    public class RepositorioEmpresas
    {
        private Context context;

        public RepositorioEmpresas(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<Empresa> Listar()
        {
            return context.Empresas.ToList().AsReadOnly();
        }

        public void Agregar(Empresa empresa)
        {
            context.Empresas.Add(empresa);
            context.SaveChanges();
        }

        public void Modificar(Empresa empresa)
        {
            context.Empresas.Update(empresa);
            context.SaveChanges();
        }

        public void Eliminar(Empresa empresa)
        {
            context.Empresas.Remove(empresa);
            context.SaveChanges();
        }

        public Empresa BuscarEmpresaPorId(int id)
        {
            return context.Empresas.Find(id);
        }

        public bool EmpresaRepetida(Empresa empresa)
        {
            return context.Empresas.Any(e => e.Nombre.Trim().ToLower() == empresa.Nombre.Trim().ToLower() && e.EmpresaId != empresa.EmpresaId);
        }

    }
}
