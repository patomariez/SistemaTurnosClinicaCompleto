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
        private RepositorioTiposSangre repositorioTiposSangre = new RepositorioTiposSangre();
        private RepositorioEstados repositorioEstados = new RepositorioEstados();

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
            TipoSangre tipoNuevo = new TipoSangre();
            tipoNuevo.Grupo = grupo;
            tipoNuevo.Factor = factor;
            tipoNuevo.EstadoId = 1;

            repositorioTiposSangre.Agregar(tipoNuevo);
        }

        public void ModificarTipo(int tipoId, string grupo, string factor, int idEstado)
        {
            var tipoExistente = repositorioTiposSangre.BuscarTipoSangrePorId(tipoId);

            tipoExistente.Grupo = grupo;
            tipoExistente.Factor = factor;
            tipoExistente.EstadoId = idEstado;

            repositorioTiposSangre.Modificar(tipoExistente);
        }

        public void EliminarTipo(int idTipo)
        {
            var tipoSangre = repositorioTiposSangre.BuscarTipoSangrePorId(idTipo);

            repositorioTiposSangre.Eliminar(tipoSangre);
        }

        public IReadOnlyCollection<TipoSangre> ListarTiposSanguineos()
        {
            return repositorioTiposSangre.Listar();
        }

        public TipoSangre BuscarTipoSanguineoPorId(int idTipo)
        {
            return repositorioTiposSangre.BuscarTipoSangrePorId(idTipo);
        }
    }
}
