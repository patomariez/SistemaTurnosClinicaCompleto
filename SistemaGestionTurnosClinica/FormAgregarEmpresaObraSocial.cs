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
    public partial class FormAgregarEmpresaObraSocial : Form
    {
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();

        public FormAgregarEmpresaObraSocial()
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

                var nombreRepetido = controladoraEmpresas.ListarEmpresas().Any(e => e.Nombre == txtNombre.Text);

                if (nombreRepetido)
                {
                    MessageBox.Show("Ya existe una empresa con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;

                controladoraEmpresas.AgregarEmpresa(nombre);
                MessageBox.Show("Empresa agregada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
