using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class ReporteAuditoriaDTO
    {
        public DateTime FechaHoraMovimiento { get; set; }
        public string Modulo { get; set; } // Turno o Sesión
        public string TipoMovimiento { get; set; }  
        public string Usuario { get; set; } 
        public string Detalle { get; set; }
    }
}
