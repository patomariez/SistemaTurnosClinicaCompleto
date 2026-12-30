using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Usuario
    {
        public int UsuarioId { get; set;  }
        public string NombreUsuario {  get; set; }
        public string Contraseña { get; set; }
        public EstadoUsuario EstadoUsuario { get; set; }
        public int EstadoUsuarioId { get; set; }

        public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();
        public virtual ICollection<Accion> Acciones { get; set; } = new List<Accion>();

        [NotMapped]
        public List<Componente> Permisos { get; set; } = new List<Componente>();

        public bool TieneAcceso(int idAccion)
        {
            return Permisos.Any(permiso => permiso.TieneAcceso(idAccion));
        }

        public bool TieneAccesoAFormulario(int formularioId)
        {
            return Permisos.Any(permisoItem => permisoItem.TieneAccesoAFormulario(formularioId));
        }
    }
}
