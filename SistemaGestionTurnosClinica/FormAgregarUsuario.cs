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
using System.Text.RegularExpressions;

namespace SistemaGestionTurnosClinica
{
    public partial class FormAgregarUsuario : Form
    {
        public FormAgregarUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnRegistrar.Enabled = false;

                if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                {
                    MessageBox.Show("El nombre es obligatorio y no puede contener números ni símbolos (* / - +)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtApellido.Text) || !Regex.IsMatch(txtApellido.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                {
                    MessageBox.Show("El apellido es obligatorio y no puede contener números ni símbolos (* / - +)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtApellido.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUsuario.Text) || !Regex.IsMatch(txtUsuario.Text.Trim(), @"^[a-zA-Z0-9._]{4,20}$"))
                {
                    MessageBox.Show("El nombre de usuario debe tener entre 4 y 20 caracteres y contener solo letras, números, puntos o guiones bajos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsuario.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTelefono.Text) || !Regex.IsMatch(txtTelefono.Text.Trim(), @"^\d{8,13}$"))
                {
                    MessageBox.Show("Ingrese un número de teléfono válido (solo números, entre 8 y 13 dígitos, sin guiones ni símbolos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMail.Text) || !Regex.IsMatch(txtMail.Text.Trim(), @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                {
                    MessageBox.Show("Ingrese un correo electrónico válido (usuario@dominio.ext) y sin símbolos extraños", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMail.Focus();
                    return;
                }

                string usuario = txtUsuario.Text;
                int dni = int.Parse(txtDni.Text);
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                string mail = txtMail.Text;
                long telefono = long.Parse(txtTelefono.Text);

                await ControladoraUsuarios.Instancia.AgregarUsuario(usuario, dni, nombre, apellido, mail, telefono);
                MessageBox.Show("Usuario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnRegistrar.Enabled = true;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
