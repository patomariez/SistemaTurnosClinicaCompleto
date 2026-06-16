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
    public partial class FormAgregarUsuario : Form
    {
        public ControladoraUsuarios controladora = new ControladoraUsuarios();

        public FormAgregarUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtApellido.Text) || string.IsNullOrEmpty(txtMail.Text) || string.IsNullOrEmpty(txtTelefono.Text) || string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtContraseña.Text) || string.IsNullOrEmpty(txtConfirmarContraseña.Text)
                {
                    MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var usuarioRepetido = controladora.ListarUsuarios().Any(u => u.NombreUsuario == txtUsuario.Text);
                var mailRepetido = controladora.ListarUsuarios().Any(u => u.Mail == txtMail.Text);

                if (usuarioRepetido)
                {
                    MessageBox.Show("Ya existe un usuario con ese usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (mailRepetido)
                {
                    MessageBox.Show("Ya existe un usuario con ese mail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (txtContraseña.Text != txtConfirmarContraseña.Text)
                {
                    MessageBox.Show("Las contraseñas ingresadas no coinciden", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string usuario = txtUsuario.Text;
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                string mail = txtMail.Text;
                int telefono = int.Parse(txtTelefono.Text);
                string contraseña = txtContraseña.Text;

                controladora.AgregarUsuario(usuario, nombre, apellido, mail, telefono, contraseña);
                MessageBox.Show("Usuario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
