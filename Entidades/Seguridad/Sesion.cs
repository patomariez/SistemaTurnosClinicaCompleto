using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Seguridad
{
    public class Sesion
    {
        private static Sesion instancia;

        public Usuario UsuarioLogueado { get; private set; }

        private Sesion() { }

        public static Sesion Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new Sesion();
                }
                return instancia;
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

        public bool TieneAcceso(int idAccion)
        {
            return UsuarioLogueado.TieneAcceso(idAccion);
        }

        public bool TieneAccesoAFormulario(int formularioId)
        {
            return UsuarioLogueado.TieneAccesoAFormulario(formularioId);
        }
    }
}
