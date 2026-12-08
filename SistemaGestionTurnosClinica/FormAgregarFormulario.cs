using Controladora;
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
    public partial class FormAgregarFormulario : Form
    {
        public FormAgregarFormulario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgregarFormulario_Load(object sender, EventArgs e)
        {
            CargarCombobox();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbModulo.SelectedIndex < 0)
                {
                    MessageBox.Show("Debe seleccionar un módulo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbModulo.Focus();
                    return;
                }

                string nombre = txtNombre.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre) || !Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ.\s]{3,60}$"))
                {
                    MessageBox.Show("El nombre del formulario es inválido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                int idModulo = Convert.ToInt32(cmbModulo.SelectedValue);

                ControladoraFormularios.Instancia.AgregarFormulario(nombre, idModulo);
                MessageBox.Show("Formulario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                cmbModulo.SelectedIndex = -1;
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

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.SelectedIndex = -1;
        }
    }
}
