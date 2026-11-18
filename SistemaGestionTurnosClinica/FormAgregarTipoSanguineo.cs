using Controladora;
using Entidades.Seguridad;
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

namespace SistemaGestionTurnosClinica
{
    public partial class FormAgregarTipoSanguineo : Form
    {
        public FormAgregarTipoSanguineo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string grupo = txtGrupo.Text.Trim().ToUpper();
                if (string.IsNullOrWhiteSpace(grupo) || !Regex.IsMatch(grupo, @"^(A|B|AB|O)$"))
                {
                    MessageBox.Show("Ingrese un grupo sanguíneo válido (A, B, AB, O)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGrupo.Focus();
                    return;
                }

                if (cmbFactor.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un factor válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbFactor.Focus();
                    return;
                }

                string factor = cmbFactor.SelectedItem.ToString().Trim();

                ControladoraTiposSangre.Instancia.AgregarTipo(grupo, factor);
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
