using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Sesion
    {
        private static Sesion _instancia;

        public Usuario UsuarioLogueado { get; private set; }
        public List<Accion> PermisosEfectivos { get; set; }

        private Sesion() { }

        public static Sesion Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    _instancia = new Sesion();
                }
                return _instancia;
            }
        }

        public void IniciarSesion(Usuario usuario)
        {
            UsuarioLogueado = usuario;
        }

        public void CerrarSesion()
        {
            UsuarioLogueado = null;
        }
    }
}
