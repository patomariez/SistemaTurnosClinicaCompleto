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
    public partial class FormAgregarTipoSanguineo : Form
    {
        public ControladoraTiposSangre controladoraTiposSangre = new ControladoraTiposSangre();

        public FormAgregarTipoSanguineo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtGrupo.Text) || cmbFactor.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var tipoRepetido = controladoraTiposSangre.ListarTiposSanguineos().Any(t => t.Grupo == txtGrupo.Text && t.Factor == cmbFactor.SelectedItem.ToString());

                if (tipoRepetido)
                {
                    MessageBox.Show("Ya existe ese tipo sanguíneo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string grupo = txtGrupo.Text;
                string factor = cmbFactor.SelectedItem.ToString();

                controladoraTiposSangre.AgregarTipo(grupo, factor);
                MessageBox.Show("Tipo sanguíneo agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
