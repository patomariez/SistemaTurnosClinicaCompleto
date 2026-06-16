using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Usuario
    {
        public int UsuarioId { get; set;  }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Mail { get; set; }
        public int Telefono { get; set; }
        public string NombreUsuario {  get; set; }
        public string Contraseña { get; set; }
        public Estado Estado { get; set; }
        public int EstadoId { get; set; }
        public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();
        public virtual ICollection<Accion> Acciones { get; set; } = new List<Accion>();

        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }
    }
}
