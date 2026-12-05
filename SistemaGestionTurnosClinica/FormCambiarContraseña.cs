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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormCambiarContraseña : Form
    {
        public FormCambiarContraseña()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string contraseñaActual = txtContraseñaActual.Text;
                string contraseñaNueva = txtContraseñaNueva.Text;
                string confirmarContraseña = txtConfirmarContraseña.Text;

                if (string.IsNullOrWhiteSpace(contraseñaActual) || string.IsNullOrWhiteSpace(contraseñaNueva) || string.IsNullOrWhiteSpace(confirmarContraseña))
                {
                    MessageBox.Show("Recuerde completar todos los campos", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Regex.IsMatch(contraseñaNueva, @"^[a-zA-Z0-9!@#$%^&*._-]{8,20}$"))
                {
                    MessageBox.Show("La nueva contraseña debe tener entre 8 y 20 caracteres y no contener espacios", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContraseñaNueva.Focus();
                    return;
                }

                if (contraseñaNueva != confirmarContraseña)
                {
                    MessageBox.Show("Las contraseñas nuevas no coinciden. Verifique y vuelva a intentar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int idUsuarioLogueado = Sesion.Instancia.UsuarioLogueado.UsuarioId;

                ControladoraUsuarios.Instancia.CambiarContraseña(idUsuarioLogueado, contraseñaActual, contraseñaNueva);
                MessageBox.Show("Contraseña modificada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
