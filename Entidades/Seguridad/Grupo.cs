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
        public virtual ICollection<Accion> Acciones { get; set; } = new List<Accion>();
        public virtual ICollection<Grupo> Subgrupos { get; set; } = new List<Grupo>();

        [NotMapped]
        public List<Componente> Hijos { get; set; } = new List<Componente>();

        public void AgregarHijo(Componente componente)
        {
            Hijos.Add(componente);
        }

        public override bool TieneAcceso(int idAccion)
        {
            return Hijos.Any(hijo => hijo.TieneAcceso(idAccion));
        }

        public override bool TieneAccesoAFormulario(int formularioId)
        {
            return Hijos.Any(hijo => hijo.TieneAccesoAFormulario(formularioId));
        }
    }
}
