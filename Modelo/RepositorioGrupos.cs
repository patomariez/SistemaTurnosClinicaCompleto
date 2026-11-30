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
    public class RepositorioGrupos
    {
        private Context context;

        public RepositorioGrupos(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Grupo grupo)
        {
            context.Grupos.Add(grupo);
            context.SaveChanges();
        }

        public void Modificar(Grupo grupo)
        {
            context.Entry(grupo).State = Microsoft.EntityFrameworkCore.EntityState.Modified; //Uso Entry en lugar de Update para evitar conflictos de jerarquía circular
            context.SaveChanges();
        }

        public void Eliminar(Grupo grupo)
        {
            context.Grupos.Remove(grupo);
            context.SaveChanges();
        }

        public IReadOnlyCollection<Grupo> Listar()
        {
            return context.Grupos
                .Include(g => g.Acciones)
                .Include(g => g.Subgrupos)
                    .ThenInclude(s => s.Acciones)
                .Include(g => g.EstadoGrupo)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<Grupo> ListarActivos()
        {
            return context.Grupos
                .Include(g => g.Acciones)
                .Include(g => g.Subgrupos)
                    .ThenInclude(s => s.Acciones)
                .Include(g => g.EstadoGrupo)
                .Where(g => g.EstadoGrupoId == 1)
                .ToList()
                .AsReadOnly();
        }

        public Grupo BuscarGrupoPorId(int id)
        {
            return context.Grupos
                          .Include(g => g.Acciones)
                          .Include(g => g.Subgrupos)
                            .ThenInclude(s => s.Acciones)
                          .Include(g => g.EstadoGrupo)
                          .FirstOrDefault(g => g.GrupoId == id);
        }

        public bool ValidarAccionEnUso(int idAccion)
        {
            return context.Grupos.Any(g => g.Acciones.Any(a => a.AccionId == idAccion));
        }

        public List<Grupo> ObtenerPadresDeGrupo(int idGrupo)
        {
            return context.Grupos
                          .Include(p => p.Subgrupos)
                          .Include(p => p.Acciones)
                            .ThenInclude(a => a.Formulario)
                                .ThenInclude(f => f.Modulo)
                          .Where(p => p.Subgrupos.Any(s => s.GrupoId == idGrupo))
                          .ToList();
        }

        public List<Accion> ObtenerAccionesEfectivas(List<int> idsGruposBase)
        {
            var accionesEfectivas = new List<Accion>();
            var gruposVisitados = new HashSet<int>();
            var colaGrupos = new Queue<int>();

            foreach (var id in idsGruposBase)
            {
                colaGrupos.Enqueue(id);
            }

            while (colaGrupos.Count > 0)
            {
                int idActual = colaGrupos.Dequeue();

                if (gruposVisitados.Contains(idActual)) continue;
                gruposVisitados.Add(idActual);

                var grupo = context.Grupos
                                   .Include(g => g.Acciones)
                                   .FirstOrDefault(g => g.GrupoId == idActual);

                if (grupo != null)
                {
                    foreach (var accion in grupo.Acciones)
                    {
                        if (!accionesEfectivas.Any(a => a.AccionId == accion.AccionId))
                        {
                            accionesEfectivas.Add(accion);
                        }
                    }

                    var idsPadres = context.Grupos
                                           .Where(p => p.Subgrupos.Any(s => s.GrupoId == idActual))
                                           .Select(p => p.GrupoId)
                                           .ToList();

                    foreach (var idPadre in idsPadres)
                    {
                        colaGrupos.Enqueue(idPadre);
                    }
                }
            }

            return accionesEfectivas;
        }

        public List<int> ObtenerIdsDescendientes(int idGrupoBase)
        {
            var idsDescendientes = new HashSet<int>();
            var colaGrupos = new Queue<int>();

            var grupoInicial = context.Grupos
                                      .Include(g => g.Subgrupos)
                                      .FirstOrDefault(g => g.GrupoId == idGrupoBase);

            if (grupoInicial != null)
            {
                foreach (var subgrupo in grupoInicial.Subgrupos)
                {
                    colaGrupos.Enqueue(subgrupo.GrupoId);
                }
            }

            while (colaGrupos.Count > 0)
            {
                int idActual = colaGrupos.Dequeue();

                if (idsDescendientes.Contains(idActual)) continue;

                idsDescendientes.Add(idActual);

                var grupo = context.Grupos
                                   .Include(g => g.Subgrupos)
                                   .FirstOrDefault(g => g.GrupoId == idActual);

                if (grupo != null)
                {
                    foreach (var sub in grupo.Subgrupos)
                    {
                        colaGrupos.Enqueue(sub.GrupoId);
                    }
                }
            }

            return idsDescendientes.ToList();
        }

        public bool GrupoRepetido(Grupo grupo)
        {
            return context.Grupos.Any(g => g.Nombre.ToLower() == grupo.Nombre.ToLower() && g.GrupoId != grupo.GrupoId);
        }

        public bool TieneRelacionesJerarquicas(int idGrupo)
        {
            return context.Grupos.Any(g => (g.GrupoId == idGrupo && g.Subgrupos.Any()) || g.Subgrupos.Any(s => s.GrupoId == idGrupo));
        }

    }
}
