using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioTiposMovimiento
    {
        private Context context;

        public RepositorioTiposMovimiento(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<TipoMovimiento> Listar()
        {
            return context.Tipos_Movimiento
                .ToList()
                .AsReadOnly();
        }

        public void Agregar(TipoMovimiento tipoMovimiento)
        {
            context.Tipos_Movimiento.Add(tipoMovimiento);
            context.SaveChanges();
        }

        public void Modificar(TipoMovimiento tipoMovimiento)
        {
            context.Tipos_Movimiento.Update(tipoMovimiento);
            context.SaveChanges();
        }

        public void Eliminar(TipoMovimiento tipoMovimiento)
        {
            context.Tipos_Movimiento.Remove(tipoMovimiento);
            context.SaveChanges();
        }

        public TipoMovimiento BuscarTipoMovimientoPorId(int id)
        {
            return context.Tipos_Movimiento.Find(id);
        }

        public bool TipoMovimientoRepetido(TipoMovimiento tipoMovimiento)
        {
            return context.Tipos_Movimiento.Any(t => t.Nombre.Trim() == tipoMovimiento.Nombre.Trim() && t.TipoMovimientoId != tipoMovimiento.TipoMovimientoId);
        }
    }
}
