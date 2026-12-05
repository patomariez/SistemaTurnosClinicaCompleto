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
    public class ControladoraEstadosUsuario
    {
        private static ControladoraEstadosUsuario instancia;

        public static ControladoraEstadosUsuario Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraEstadosUsuario();
                }

                return instancia;
            }
        }

        public void AgregarEstadoUsuario(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosUsuario = new RepositorioEstadosUsuario(context);

                string nombreEstado = nombre.Trim();

                EstadoUsuario nuevoEstado = new EstadoUsuario();
                nuevoEstado.Nombre = nombreEstado;

                if (repositorioEstadosUsuario.EstadoUsuarioRepetido(nuevoEstado))
                {
                    throw new Exception($"Ya existe un estado de usuario registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosUsuario.Agregar(nuevoEstado);
            }
        }

        public void ModificarEstadoUsuario(int idEstadoUsuario, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioEstadosUsuario = new RepositorioEstadosUsuario(context);

                var existente = repositorioEstadosUsuario.BuscarEstadoPorId(idEstadoUsuario);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de usuario seleccionado");
                }

                string nombreEstado = nombre.Trim();

                existente.Nombre = nombreEstado;

                if (repositorioEstadosUsuario.EstadoUsuarioRepetido(existente))
                {
                    throw new Exception($"Ya existe otro estado de usuario registrado con el nombre '{nombreEstado}'");
                }

                repositorioEstadosUsuario.Modificar(existente);
            }
        }

        public void EliminarEstadoUsuario(int idEstadoUsuario)
        {
            using (var context = new Context())
            {
                var repositorioEstadosUsuario = new RepositorioEstadosUsuario(context);
                var repositorioUsuarios = new RepositorioUsuarios(context);

                var existente = repositorioEstadosUsuario.BuscarEstadoPorId(idEstadoUsuario);

                if (existente == null)
                {
                    throw new Exception("No se encontró el estado de usuario seleccionado");
                }

                if (idEstadoUsuario == 1 || idEstadoUsuario == 2)
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque es un estado base del sistema");
                }

                if (repositorioUsuarios.EstadoUsuarioEnUso(idEstadoUsuario))
                {
                    throw new Exception($"No se puede eliminar el estado '{existente.Nombre}' porque tiene usuarios asociados");
                }

                repositorioEstadosUsuario.Eliminar(existente);
            }
        }


        public IReadOnlyCollection<EstadoUsuario> ListarEstados()
        {
            using (var context = new Context())
            {
                var repositorioEstados = new RepositorioEstadosUsuario(context);
                return repositorioEstados.Listar();
            }
        }
    }
}
