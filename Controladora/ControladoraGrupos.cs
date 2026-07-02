using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraGrupos
    {
        private static ControladoraGrupos instancia;

        public static ControladoraGrupos Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraGrupos();
                }

                return instancia;
            }
        }

        public void AgregarGrupo(string nombre, string descripcion, List<int> idsAccionesSeleccionadas, List<int> idsPadresSeleccionados)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                var repositorioAcciones = new RepositorioAcciones(context);

                Grupo grupoNuevo = new Grupo();
                grupoNuevo.Nombre = nombre;
                grupoNuevo.Descripcion = descripcion;
                grupoNuevo.EstadoGrupoId = 1;

                foreach (var id in idsAccionesSeleccionadas)
                {
                    var accion = repositorioAcciones.BuscarAccionPorId(id);
                    grupoNuevo.Acciones.Add(accion);
                }

                foreach (var id in idsPadresSeleccionados)
                {
                    var padre = repositorioGrupos.BuscarGrupoPorId(id);
                    padre.Subgrupos.Add(grupoNuevo);
                }

                repositorioGrupos.Agregar(grupoNuevo);
            }

        }

        public void ModificarGrupo(int idGrupo, string nombre, string descripcion, int idEstado, List<int> idsAccionesFinales, List<int> idsPadresFinales)
        {
            // 1. Traemos el grupo desde la base de datos con las acciones que tiene AHORA
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                var repositorioAcciones = new RepositorioAcciones(context);

                var grupo = repositorioGrupos.BuscarGrupoPorId(idGrupo);

                if (grupo != null)
                {
                    grupo.Nombre = nombre;
                    grupo.Descripcion = descripcion;
                    grupo.EstadoGrupoId = idEstado;


                    var accionesParaQuitar = grupo.Acciones.Where(a => !idsAccionesFinales.Contains(a.AccionId)).ToList();

                    foreach (var accion in accionesParaQuitar)
                    {
                        grupo.Acciones.Remove(accion);
                    }

                    var idsActuales = grupo.Acciones.Select(a => a.AccionId).ToList();

                    var idsNuevosParaAgregar = idsAccionesFinales.Where(id => !idsActuales.Contains(id)).ToList();

                    if (idsNuevosParaAgregar.Any())
                    {
                        List<Accion> accionesNuevas = new List<Accion>();

                        foreach (int id in idsNuevosParaAgregar)
                        {
                            var accionNueva = repositorioAcciones.BuscarAccionPorId(id);
                            accionesNuevas.Add(accionNueva);
                        }

                        foreach (var accion in accionesNuevas)
                        {
                            grupo.Acciones.Add(accion);
                        }
                    }

                    var padresActuales = repositorioGrupos.ObtenerPadresDeGrupo(idGrupo);

                    var padresParaQuitar = padresActuales.Where(p => !idsPadresFinales.Contains(p.GrupoId)).ToList();
                    foreach (var padreViejo in padresParaQuitar)
                    {
                        padreViejo.Subgrupos.Remove(grupo);
                    }

                    var idsPadresActuales = padresActuales.Select(p => p.GrupoId).ToList();
                    var idsNuevosPadres = idsPadresFinales.Where(id => !idsPadresActuales.Contains(id)).ToList();

                    foreach (var idPadreNuevo in idsNuevosPadres)
                    {
                        var padreNuevo = repositorioGrupos.BuscarGrupoPorId(idPadreNuevo);
                        if (padreNuevo != null)
                        {
                            padreNuevo.Subgrupos.Add(grupo);
                        }
                    }

                    repositorioGrupos.Modificar(grupo);
                }
            }
        }

        public void EliminarGrupo(int idGrupo)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                var grupo = repositorioGrupos.BuscarGrupoPorId(idGrupo);

                repositorioGrupos.Eliminar(grupo);
            }
        }

        public IReadOnlyCollection<Grupo> ListarGrupos()
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                return repositorioGrupos.Listar();
            }
        }

        public bool ValidarAccionEnUso(int idAccion)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                return repositorioGrupos.ValidarAccionEnUso(idAccion);
            }
        }

        public List<Accion> ObtenerAccionesEfectivas(List<int> idsGruposBase)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                return repositorioGrupos.ObtenerAccionesEfectivas(idsGruposBase);
            }
        }

        public List<Grupo> ObtenerPadresDeGrupo(int idGrupo)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                return repositorioGrupos.ObtenerPadresDeGrupo(idGrupo);
            }
        }

        public List<int> ObtenerIdHijosDeGrupo(int idGrupo)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                return repositorioGrupos.ObtenerIdsDescendientes(idGrupo);
            }
        }
    }
}
