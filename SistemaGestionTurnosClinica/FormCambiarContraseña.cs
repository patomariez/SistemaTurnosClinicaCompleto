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
    public partial class FormCambiarContraseña : Form
    {
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();

        public FormCambiarContraseña()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string contraseñaActual = txtContraseñaActual.Text;
            string contraseñaNueva = txtContraseñaNueva.Text;
            string confirmarContraseña = txtConfirmarContraseña.Text;

            if (string.IsNullOrWhiteSpace(contraseñaActual) || string.IsNullOrWhiteSpace(contraseñaNueva) || string.IsNullOrWhiteSpace(confirmarContraseña))
            {
                MessageBox.Show("Recuerde completar todos los campos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (contraseñaNueva != confirmarContraseña)
            {
                MessageBox.Show("Las contraseñas nuevas no coinciden. Verifique y vuelva a intentar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int idUsuarioLogueado = Sesion.Instancia.UsuarioLogueado.UsuarioId;

                controladoraUsuarios.CambiarContraseña(idUsuarioLogueado, contraseñaActual, contraseñaNueva);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cambiar contraseña", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
