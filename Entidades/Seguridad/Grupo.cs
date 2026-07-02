using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Grupo : Componente
    {
        public int GrupoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public EstadoGrupo EstadoGrupo { get; set; }
        public int EstadoGrupoId { get; set; }
        public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public virtual ICollection<Accion> Acciones { get; set; } = new List<Accion>();
        public virtual ICollection<Grupo> Subgrupos { get; set; } = new List<Grupo>();

        [NotMapped]
        public List<Componente> Hijos { get; set; } = new List<Componente>();

        public void AgregarHijo(Componente componente)
        {
            Hijos.Add(componente);
        }

        public void QuitarHijo(Componente componente)
        {
            Hijos.Remove(componente);
        }

        public override bool TieneAcceso(string nombreFormulario)
        {
            return Hijos.Any(hijo => hijo.TieneAcceso(nombreFormulario));
        }

    }
}
