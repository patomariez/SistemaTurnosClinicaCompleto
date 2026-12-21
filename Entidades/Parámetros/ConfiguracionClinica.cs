using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Parámetros
{
    public class ConfiguracionClinica
    {
        public int ConfiguracionClinicaId { get; set; }
        public string NombreClinica { get; set; } = "DocTurno Clínica Central";
        public string DireccionClinica { get; set; } = "Av. Pellegrini 1620";
        public string TelefonoClinica { get; set; } = "03462-434547";
        public int HorasAnticipacionConfirmacion { get; set; } = 24;
        public int HorasAnticipacionRecordatorio { get; set; } = 48;
        public bool CancelarNoConfirmadosAutomaticamente { get; set; } = false;
        public int DuracionTurnoPorDefectoMinutos { get; set; } = 15;
        public int DiasHorizonteReserva { get; set; } = 60;
        public int MinutosToleranciaAusencia { get; set; } = 30;
        public int IntervaloTimerMinutos { get; set; } = 5;
    }
}
