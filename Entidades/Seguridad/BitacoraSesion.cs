using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class BitacoraSesion
    {
        public int BitacoraSesionId { get; set; }
        public Usuario Usuario { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
        public int TipoMovimientoId { get; set; }
    }
}
