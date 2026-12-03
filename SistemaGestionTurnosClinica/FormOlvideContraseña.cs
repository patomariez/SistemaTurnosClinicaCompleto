using Controladora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormOlvideContraseña : Form
    {
        public FormOlvideContraseña()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private async void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnAceptar.Enabled = false;

                string usuario = txtUsuario.Text.Trim();
                string email = txtEmail.Text.Trim();

                if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Debe ingresar su usuario y correo electrónico", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ControladoraUsuarios.Instancia.RecuperarContraseña(usuario, email);

                MessageBox.Show("Si los datos son correctos, se ha enviado una nueva contraseña a su correo", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error al recuperar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnAceptar.Enabled = true;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
