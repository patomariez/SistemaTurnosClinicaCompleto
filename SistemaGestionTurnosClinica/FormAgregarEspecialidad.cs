using Controladora;
using Entidades.Seguridad;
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
    public partial class FormAgregarEspecialidad : Form
    {
        public ControladoraEspecialidades controladoraEspecialidades = new ControladoraEspecialidades();

        public FormAgregarEspecialidad()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("Recuerde completar el campo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var nombreRepetido = controladoraEspecialidades.ListarEspecialidades().Any(e => e.Nombre == txtNombre.Text);

                if (nombreRepetido)
                {
                    MessageBox.Show("Ya existe una especialidad con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;

                controladoraEspecialidades.AgregarEspecialidad(nombre);
                MessageBox.Show("Especialidad agregada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
