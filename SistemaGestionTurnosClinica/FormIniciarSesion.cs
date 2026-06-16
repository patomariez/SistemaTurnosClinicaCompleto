using Controladora;
using Entidades.Seguridad;
using SistemaGestionTurnosClinica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormIniciarSesion : Form
    {
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public FormIniciarSesion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Usuario usuario = controladoraUsuarios.BuscarUsuarioConPerfilYAcciones(txtUsuario.Text);
            Sesion.Instancia.IniciarSesion(usuario);
        }

        private void btnRegistrarme_Click(object sender, EventArgs e)
        {
            Form formRegistro = new FormAgregarUsuario();
            formRegistro.ShowDialog();
        }

        private void btnOlvideMiContraseña_Click(object sender, EventArgs e)
        {
            Form formOlvideContraseña = new FormOlvideContraseña();
            formOlvideContraseña.ShowDialog();
        }
    }
}
