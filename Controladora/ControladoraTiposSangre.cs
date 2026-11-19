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

                var tipoRepetido = repositorioTiposSangre.TipoRepetido(tipoNuevo);
                if (tipoRepetido)
                {
                    throw new Exception($"El tipo sanguíneo '{grupo.Trim().ToUpper()}{factor.Trim()}' ya se encuentra registrado");
                }

                repositorioTiposSangre.Agregar(tipoNuevo);
            }
        }

        public void ModificarTipo(int tipoId, string grupo, string factor)
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);

                var tipoExistente = repositorioTiposSangre.BuscarTipoSangrePorId(tipoId);

                if (tipoExistente == null)
                {
                    throw new Exception("No se encontró el tipo sanguíneo seleccionado");
                }

                tipoExistente.Grupo = grupo;
                tipoExistente.Factor = factor;

                var tipoRepetido = repositorioTiposSangre.TipoRepetido(tipoExistente);
                if (tipoRepetido)
                {
                    throw new Exception($"El tipo sanguíneo '{grupo.Trim().ToUpper()}{factor.Trim()}' ya se encuentra registrado");
                }


                repositorioTiposSangre.Modificar(tipoExistente);
            }

        }

        public void EliminarTipo(int idTipo)
        {
            using (var context = new Context())
            {
                var repositorioTiposSangre = new RepositorioTiposSangre(context);
                var repositorioPacientes = new RepositorioPacientes(context);

                var tipoSangre = repositorioTiposSangre.BuscarTipoSangrePorId(idTipo);

                if (tipoSangre == null)
                {
                    throw new Exception("No se encontró el tipo sanguíneo seleccionado");
                }

                if (repositorioPacientes.TipoSangreTienePacientes(idTipo))
                {
                    throw new Exception($"No se puede eliminar el tipo sanguíneo '{tipoSangre.Grupo}{tipoSangre.Factor}' porque tiene pacientes asignados");
                }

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
