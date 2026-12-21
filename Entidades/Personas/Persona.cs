using Entidades.Seguridad;
using MimeKit.Tnef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Personas
{
    public class Persona
    {
        public int PersonaId { get; set; }
        public int Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string? Mail { get; set; }
        public long? Telefono { get; set; }

        public Usuario? Usuario { get; set; }
        public int? UsuarioId { get; set; }

        public Paciente? Paciente { get; set; }
        public int? PacienteId { get; set; }

        public Medico? Medico { get; set; }
        public int? MedicoId { get; set; }

        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
