using Entidades.Core;
using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraEstadosTurno
    {
        private static ControladoraEstadosTurno instancia;

        public static ControladoraEstadosTurno Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosTurno();
                }

                return instancia;
            }
        }

        public void AgregarEstadoTurno(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosTurno = new RepositorioEstadosTurno(context);

                string nombreEstado = nombre.Trim();

                EstadoTurno nuevoEstado = new EstadoTurno();
                nuevoEstado.Nombre = nombreEstado;

                if (repositorioEstadosTurno.EstadoTurnoRepetido(nuevoEstado))
                {
                    throw new Exception($"Ya existe un estado de turno registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosTurno.Agregar(nuevoEstado);
            }
        }

        public void ModificarEstadoTurno(int idEstadoTurno, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosTurno = new RepositorioEstadosTurno(context);

                var existente = repositorioEstadosTurno.BuscarEstadoTurnoPorId(idEstadoTurno);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de turno seleccionado");
                }

                string nombreEstado = nombre.Trim();

                existente.Nombre = nombreEstado;

                if (repositorioEstadosTurno.EstadoTurnoRepetido(existente))
                {
                    throw new Exception($"Ya existe otro estado de turno registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosTurno.Modificar(existente);
            }
        }

        public void EliminarEstadoTurno(int idEstadoTurno)
        {
            using (var context = new Context())
            {
                var repositorioEstadosTurno = new RepositorioEstadosTurno(context);
                var repositorioTurnos = new RepositorioTurnos(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);

                var existente = repositorioEstadosTurno.BuscarEstadoTurnoPorId(idEstadoTurno);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de turno seleccionado");
                }

                if (repositorioTurnos.EstadoTurnoEnUso(idEstadoTurno))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene turnos asociados");
                }
                else if (repositorioAuditorias.EstadoTurnoEnUso(idEstadoTurno))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene registros de auditoría asociados");
                }

                if (idEstadoTurno >= 1 && idEstadoTurno <= 5)
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque es un estado base del sistema");
                }

                repositorioEstadosTurno.Eliminar(existente);
            }
        }

        public IReadOnlyCollection<EstadoTurno> ListarEstadosTurno()
        {
            using (var context = new Context())
            {
                var repositorioEstadosTurnos = new RepositorioEstadosTurno(context);
                return repositorioEstadosTurnos.Listar();
            }
        }

        public EstadoTurno BuscarEstadoTurnoPorId(int id)
        {
            using (var context = new Context())
            {
                var repoEstados = new RepositorioEstadosTurno(context);
                return repoEstados.BuscarEstadoTurnoPorId(id);
            }
        }

    }
}
