using Entidades.Core;
using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosGrupo
    {
        private static ControladoraEstadosGrupo instancia;

        public static ControladoraEstadosGrupo Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosGrupo();
                }

                return instancia;
            }
        }

        public void AgregarEstadoGrupo(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosGrupo = new RepositorioEstadosGrupo(context);

                string nombreEstado = nombre.Trim();

                EstadoGrupo nuevoEstado = new EstadoGrupo();
                nuevoEstado.Nombre = nombreEstado;

                if (repositorioEstadosGrupo.EstadoGrupoRepetido(nuevoEstado))
                {
                    throw new Exception($"Ya existe un estado de grupo registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosGrupo.Agregar(nuevoEstado);
            }
        }

        public void ModificarEstadoGrupo(int idEstadoGrupo, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosGrupo = new RepositorioEstadosGrupo(context);

                var existente = repositorioEstadosGrupo.BuscarEstadoGrupoPorId(idEstadoGrupo);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de grupo seleccionado");
                }

                string nombreEstado = nombre.Trim();

                existente.Nombre = nombreEstado;

                if (repositorioEstadosGrupo.EstadoGrupoRepetido(existente))
                {
                    throw new Exception($"Ya existe otro estado de grupo registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosGrupo.Modificar(existente);
            }
        }

        public void EliminarEstadoGrupo(int idEstadoGrupo)
        {
            using (var context = new Context())
            {
                var repositorioEstadosGrupo = new RepositorioEstadosGrupo(context);
                var repositorioGrupos = new RepositorioGrupos(context);

                var existente = repositorioEstadosGrupo.BuscarEstadoGrupoPorId(idEstadoGrupo);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de grupo seleccionado");
                }

                if (idEstadoGrupo == 1 || idEstadoGrupo == 2)
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque es un estado base del sistema");
                }

                if (repositorioGrupos.EstadoGrupoEnUso(idEstadoGrupo))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene grupos asociados");
                }

                repositorioEstadosGrupo.Eliminar(existente);
            }
        }

        public IReadOnlyCollection<EstadoGrupo> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosGrupo(context);
                return repositorioEstados.Listar();
            }
        }
    }
}
