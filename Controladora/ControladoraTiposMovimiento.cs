using Entidades.Seguridad;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraTiposMovimiento
    {
        private static ControladoraTiposMovimiento instancia;

        public static ControladoraTiposMovimiento Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ControladoraTiposMovimiento();
                }

                return instancia;
            }
        }

        public void AgregarTipoMovimiento(string nombre)
        {
            using (var context = new Context())
            {
                var repositorioTiposMovimiento = new RepositorioTiposMovimiento(context);

                TipoMovimiento tipoNuevo = new TipoMovimiento();
                tipoNuevo.Nombre = nombre;

                if (repositorioTiposMovimiento.TipoMovimientoRepetido(tipoNuevo))
                {
                    throw new Exception($"Ya existe el tipo de movimiento '{tipoNuevo.Nombre}'");
                }

                repositorioTiposMovimiento.Agregar(tipoNuevo);
            }
        }

        public void ModificarTipoMovimiento(int id, string nombre)
        {
            using (var context = new Context())
            {
                var repositorioTiposMovimiento = new RepositorioTiposMovimiento(context);

                var tipoExistente = repositorioTiposMovimiento.BuscarTipoMovimientoPorId(id);

                if (tipoExistente == null)
                {
                    throw new Exception("No se encontró el tipo de movimiento seleccionado");
                }

                tipoExistente.Nombre = nombre.Trim().ToUpper();

                if (repositorioTiposMovimiento.TipoMovimientoRepetido(tipoExistente))
                {
                    throw new Exception($"Ya existe otro tipo de movimiento con el nombre '{tipoExistente.Nombre}'");
                }

                repositorioTiposMovimiento.Modificar(tipoExistente);
            }
        }

        public void EliminarTipoMovimiento(int idTipo)
        {
            using (var context = new Context())
            {
                var repositorioTiposMovimiento = new RepositorioTiposMovimiento(context);
                var repositorioAuditorias = new RepositorioAuditoriasTurno(context);
                var repositorioBitacoras = new RepositorioBitacoras(context);

                var tipoExistente = repositorioTiposMovimiento.BuscarTipoMovimientoPorId(idTipo);

                if (tipoExistente == null)
                {
                    throw new Exception("No se encontró el tipo de movimiento seleccionado");
                }

                if (repositorioAuditorias.TipoMovimientoEnUso(idTipo))
                {
                    throw new Exception("No se puede eliminar el tipo de movimiento porque tiene registros de auditoría asociados");
                }
                else if (repositorioBitacoras.TipoMovimientoEnUso(idTipo))
                {
                    throw new Exception("No se puede eliminar el tipo de movimiento porque tiene sesiones asociadas");
                }

                repositorioTiposMovimiento.Eliminar(tipoExistente);
            }
        }

        public IReadOnlyCollection<TipoMovimiento> ListarTiposMovimiento()
        {
            using (var context = new Context())
            {
                var repositorioTiposMovimiento = new RepositorioTiposMovimiento(context);

                return repositorioTiposMovimiento.Listar();
            }
        }

        public TipoMovimiento BuscarTipoMovimientoPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioTiposMovimiento = new RepositorioTiposMovimiento(context);

                return repositorioTiposMovimiento.BuscarTipoMovimientoPorId(id);
            }
        }
    }
}