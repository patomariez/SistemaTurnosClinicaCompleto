using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Core
{
    public class ReporteFranjaHorariaDTO
    {
        public int Orden { get; set; }
        public string FranjaHoraria { get; set; }
        public int TotalTurnos { get; set; }
        public int Atendidos { get; set; }
        public int Ausentes { get; set; }
        public int Cancelados { get; set; }
        public int PendientesOConfirmados { get; set; }
        public double PorcentajeDemanda { get; set; }
        public double PorcentajeEfectividad { get; set; }
        public double PorcentajeAusentismo { get; set; }
    }
}
