using Entidades.Parámetros;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraTiposSangre
    {
        private static ControladoraTiposSangre instancia;

        public static ControladoraTiposSangre Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraTiposSangre();
                }

                return instancia;
            }
        }

        public void AgregarTipo(string grupo, string factor)
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);
                TipoSangre tipoNuevo = new TipoSangre();
                tipoNuevo.Grupo = grupo;
                tipoNuevo.Factor = factor;
                tipoNuevo.EstadoId = 1;

                repositorioTiposSangre.Agregar(tipoNuevo);
            }
        }

        public void ModificarTipo(int tipoId, string grupo, string factor, int idEstado)
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);
                var tipoExistente = repositorioTiposSangre.BuscarTipoSangrePorId(tipoId);

                tipoExistente.Grupo = grupo;
                tipoExistente.Factor = factor;
                tipoExistente.EstadoId = idEstado;

                repositorioTiposSangre.Modificar(tipoExistente);
            }

        }

        public void EliminarTipo(int idTipo)
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);
                var tipoSangre = repositorioTiposSangre.BuscarTipoSangrePorId(idTipo);

                repositorioTiposSangre.Eliminar(tipoSangre);
            }

        }

        public IReadOnlyCollection<TipoSangre> ListarTiposSanguineos()
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);
                return repositorioTiposSangre.Listar();
            }
        }

        public TipoSangre BuscarTipoSanguineoPorId(int idTipo)
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);
                return repositorioTiposSangre.BuscarTipoSangrePorId(idTipo);
            }

        }
    }
}
