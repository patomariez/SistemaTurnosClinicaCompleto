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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormAgregarAccion : Form
    {
        public ControladoraModulos controladoraModulos = new ControladoraModulos();
        public ControladoraFormularios controladoraFormularios = new ControladoraFormularios();
        public ControladoraAcciones controladoraAcciones = new ControladoraAcciones();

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
            cmbModulo.DataSource = controladoraModulos.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || cmbFormulario.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde completar los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var accionRepetida = controladoraAcciones.ListarAcciones().Any(a => a.Nombre == txtNombre.Text && a.Formulario.FormularioId == Convert.ToInt32(cmbFormulario.SelectedValue));

                if (accionRepetida)
                {
                    MessageBox.Show("Ya existe una acción con ese nombre en ese formulario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;
                int idFormulario = Convert.ToInt32(cmbFormulario.SelectedValue);

                controladoraAcciones.AgregarAccion(nombre, descripcion, idFormulario);
                MessageBox.Show("Acción agregada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModulo.SelectedItem is Modulo moduloSeleccionado)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DataSource = controladoraFormularios.ListarFormulariosPorModulo(moduloSeleccionado.ModuloId);
                cmbFormulario.DisplayMember = "Nombre";
                cmbFormulario.ValueMember = "FormularioId";
            }

        }
    }
}
