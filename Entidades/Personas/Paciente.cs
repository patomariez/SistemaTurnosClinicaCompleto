using Entidades.Parámetros;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Personas
{
    public class Paciente : Persona
    {
        public int PacienteId { get; set; }
        public int DNI { get; set; }
        public DateOnly FechaNacimiento { get; set; }
        public string Direccion {  get; set; }
        public TipoSangre TipoSangre { get; set; }
        public int TipoSangreId { get; set; }
        public Plan PlanObraSocial { get; set; }
        public int? PlanObraSocialId { get; set; }
        public string HistorialMedico { get; set; }
    }
}
