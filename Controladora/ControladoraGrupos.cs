using Entidades.Seguridad;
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
        private RepositorioGrupos repositorioGrupos = new RepositorioGrupos();
        private RepositorioAcciones repositorioAcciones = new RepositorioAcciones();
        private RepositorioEstados repositorioEstados = new RepositorioEstados();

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

        public void ModificarGrupo(int grupoId, string nombre, string descripcion, int estado, List<int> idsAccionesSeleccionadas)
        {
            var grupoExistente = repositorioGrupos.BuscarGrupoPorId(grupoId);

            grupoExistente.Nombre = nombre;
            grupoExistente.Descripcion = descripcion;
            grupoExistente.EstadoId = estado;

            grupoExistente.Acciones.Clear();

            foreach (var id in idsAccionesSeleccionadas)
            {
                var accion = repositorioAcciones.BuscarAccionPorId(id);
                grupoExistente.Acciones.Add(accion);
            }

            repositorioGrupos.Modificar(grupoExistente);
        }

        public void EliminarGrupo(int idGrupo)
        {
            var grupo = repositorioGrupos.BuscarGrupoPorId(idGrupo);

            repositorioGrupos.Eliminar(grupo);
        }

        public IReadOnlyCollection<Grupo> ListarGrupos()
        {
            return repositorioGrupos.Listar();
        }

        public bool ValidarAccionEnUso(int idAccion)
        {
            return repositorioGrupos.ValidarAccionEnUso(idAccion);
        }
    }
}
