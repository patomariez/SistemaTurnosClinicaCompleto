using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioFormularios
    {
        private Context context;

        public RepositorioFormularios(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<Formulario> Listar()
        {
            return context.Formularios
                .Include(f => f.Modulo)
                .ToList()
                .AsReadOnly();
        }

        public void Agregar(Formulario formulario)
        {
            context.Formularios.Add(formulario);
            context.SaveChanges();
        }

        public void Modificar(Formulario formulario)
        {
            context.Formularios.Update(formulario);
            context.SaveChanges();
        }

        public void Eliminar(Formulario formulario)
        {
            context.Formularios.Remove(formulario);
            context.SaveChanges();
        }

        public Formulario BuscarFormularioPorId(int id)
        {
            return context.Formularios.Find(id);
        }

        public IReadOnlyCollection<Formulario> ListarFormulariosPorModulo (int idModulo)
        {
            return context.Formularios.Where(f => f.ModuloId == idModulo).ToList();
        }

        public bool FormularioRepetido(Formulario formulario)
        {
            return context.Formularios.Any(f => f.Nombre.Trim().ToLower() == formulario.Nombre.Trim().ToLower() && f.ModuloId == formulario.ModuloId && f.FormularioId != formulario.FormularioId);
        }

        public bool ModuloTieneFormularios(int idModulo)
        {
            return context.Formularios.Any(f => f.ModuloId == idModulo);
        }
    }
}
