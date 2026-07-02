using Entidades.Personas;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Parámetros
{
    public class Plan
    {
        public int PlanId { get; set; }
        public string Nombre { get; set; }
        public Empresa Empresa { get; set; }
        public int EmpresaId { get; set; }
        public decimal Descuento { get; set; }
        /*public Estado Estado { get; set; }
        public int EstadoId { get; set; }*/
        public virtual ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();

        public override string ToString() 
        { 
            return Nombre; 
        }
    }
}
