using Entidades.Core;
using Entidades.Seguridad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioBitacoras
    {
        private Context context;

        public RepositorioBitacoras(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(BitacoraSesion bitacora)
        {
            context.Bitacoras_Sesiones.Add(bitacora);
            context.SaveChanges();
        }

        public bool TipoMovimientoEnUso(int idTipoMovimiento)
        {
            return context.Bitacoras_Sesiones.Any(b => b.TipoMovimientoId == idTipoMovimiento);
        }

        public bool UsuarioTieneSesiones(int usuarioId)
        {
            return context.Bitacoras_Sesiones.Any(b => b.UsuarioId == usuarioId);
        }

        public List<BitacoraSesion> ObtenerBitacorasPorRango(DateTime fechaInicio, DateTime fechaFin, int? idUsuario, int? idTipoMovimiento)
        {
            // El bot SISTEMA_IMAP (idUsuario == -1) no inicia ni cierra sesión
            if (idUsuario.HasValue && idUsuario.Value == -1)
            {
                return new List<BitacoraSesion>();
            }

            var query = context.Bitacoras_Sesiones
                .Include(b => b.Usuario)
                .Include(b => b.TipoMovimiento)
                .Where(b => b.FechaMovimiento >= fechaInicio && b.FechaMovimiento <= fechaFin)
                .AsQueryable();

            if (idUsuario.HasValue && idUsuario.Value > 0)
            {
                query = query.Where(b => b.UsuarioId == idUsuario.Value);
            }

            if (idTipoMovimiento.HasValue && idTipoMovimiento.Value > 0)
            {
                query = query.Where(b => b.TipoMovimientoId == idTipoMovimiento.Value);
            }

            return query.ToList();
        }

    }
}
