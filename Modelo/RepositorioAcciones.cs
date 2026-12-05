using Entidades.Core;
using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioAcciones
    {
        private Context context;

        public RepositorioAcciones(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<Accion> Listar()
        {
            return context.Acciones
                .Include(a => a.Formulario)
                .ThenInclude(f => f.Modulo)
                .ToList()
                .AsReadOnly();
        }

        public void Agregar(Accion accion)
        {
            context.Acciones.Add(accion);
            context.SaveChanges();
        }

        public void Modificar(Accion accion)
        {
            context.Acciones.Update(accion);
            context.SaveChanges();
        }

        public void Eliminar(Accion accion)
        {
            context.Acciones.Remove(accion);
            context.SaveChanges();
        }

        public Accion BuscarAccionPorId(int id)
        {
            return context.Acciones
                .Include(a => a.Formulario)
                    .ThenInclude(f => f.Modulo)
                .FirstOrDefault(a => a.AccionId == id);
        }

        public IReadOnlyCollection<Accion> ListarAccionesPorFormulario(int idFormulario)
        {
            return context.Acciones
                .Include(a => a.Formulario)
                    .ThenInclude(f => f.Modulo)
                .Where(a => a.FormularioId == idFormulario)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Accion> ListarAccionesPorModulo(int idModulo)
        {
            return context.Acciones
                .Include(a => a.Formulario)
                    .ThenInclude(f => f.Modulo)
                .Where(a => a.Formulario.ModuloId  == idModulo)
                .ToList()
                .AsReadOnly();
        }

        public bool AccionRepetida(Accion accion)
        {
            return context.Acciones
                .Any(a => a.Nombre.Trim().ToLower() == accion.Nombre.Trim().ToLower() && a.FormularioId == accion.FormularioId && a.AccionId != accion.AccionId);
        }

        public bool FormularioTieneAcciones(int idFormulario)
        {
            return context.Acciones.Any(a => a.FormularioId == idFormulario);
        }

    }
}
