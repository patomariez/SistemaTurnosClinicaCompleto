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
    public partial class FormAgregarAccion : Form
    {
        public FormAgregarAccion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgregarAccion_Load(object sender, EventArgs e)
        {
            CargarCombobox();
        }

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.SelectedIndex = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]{3,80}$"))
                {
                    MessageBox.Show("Ingrese un nombre válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || !Regex.IsMatch(txtDescripcion.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.,:;]{3,150}$"))
                {
                    MessageBox.Show("Ingrese una descripción válida", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDescripcion.Focus();
                    return;
                }

                if (cmbFormulario.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde seleccionar un módulo y un formulario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbFormulario.Focus();
                    return;
                }

                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;
                int idFormulario = Convert.ToInt32(cmbFormulario.SelectedValue);

                ControladoraAcciones.Instancia.AgregarAccion(nombre, descripcion, idFormulario);
                MessageBox.Show("Acción agregada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtDescripcion.Clear();
                cmbFormulario.DataSource = null;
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

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModulo.SelectedValue is int idModulo)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DataSource = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(idModulo);
                cmbFormulario.DisplayMember = "Nombre";
                cmbFormulario.ValueMember = "FormularioId";
                cmbFormulario.SelectedIndex = -1;
            }

        }
    }
}
