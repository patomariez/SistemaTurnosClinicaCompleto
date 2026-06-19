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

        public void AgregarGrupo(string nombre, string descripcion, List<int> idsAccionesSeleccionadas, List<int> idsSubgrupos)
        {
            using (var context = new Context())
            {
                var repositorioGrupos = new RepositorioGrupos(context);
                var repositorioAcciones = new RepositorioAcciones(context);

                Grupo grupoNuevo = new Grupo();
                grupoNuevo.Nombre = nombre;
                grupoNuevo.Descripcion = descripcion;
                grupoNuevo.EstadoId = 1;

                foreach (var id in idsAccionesSeleccionadas)
                {
                    var accion = repositorioAcciones.BuscarAccionPorId(id);
                    grupoNuevo.Acciones.Add(accion);
                }

                foreach (var id in idsSubgrupos)
                {
                    var subgrupo = repositorioGrupos.BuscarGrupoPorId(id);
                    grupoNuevo.Subgrupos.Add(subgrupo);
                }

                repositorioGrupos.Agregar(grupoNuevo);
            }

        }

        public void ModificarGrupo(int idGrupo, string nombre, string descripcion, int idEstado, List<int> idsAccionesFinales)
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
                    grupo.EstadoId = idEstado;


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
    }
}
