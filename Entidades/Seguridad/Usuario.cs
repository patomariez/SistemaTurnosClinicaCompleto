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
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Mail { get; set; }
        public long Telefono { get; set; }
        public string NombreUsuario {  get; set; }
        public string Contraseña { get; set; }
        public EstadoUsuario EstadoUsuario { get; set; }
        public int EstadoUsuarioId { get; set; }
        public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();
        public virtual ICollection<Accion> Acciones { get; set; } = new List<Accion>();

        [NotMapped]
        public List<Componente> Permisos { get; set; } = new List<Componente>();

        public bool TieneAcceso(string nombreFormulario)
        {
            return Permisos.Any(permiso => permiso.TieneAcceso(nombreFormulario));
        }

        /*public void ConstruirComposite()
        {
            Permisos.Clear();

            foreach (var accion in this.Acciones)
            {
                Permisos.Add(accion);
            }

            foreach (var grupo in this.Grupos)
            {
                grupo.Hijos.Clear();

                foreach (var accionGrupo in grupo.Acciones)
                {
                    grupo.Agregar(accionGrupo);
                }

                Permisos.Add(grupo);
            }
        }*/

        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }
    }
}
