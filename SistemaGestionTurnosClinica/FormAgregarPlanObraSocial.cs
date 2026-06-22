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
    public partial class FormAgregarPlanObraSocial : Form
    {
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();
        public ControladoraPlanes controladoraPlanes = new ControladoraPlanes();

        public FormAgregarPlanObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgregarPlanObraSocial_Load(object sender, EventArgs e)
        {
            CargarCombobox();
        }

        public void CargarCombobox()
        {
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = null;
            cmbEmpresa.DataSource = controladoraEmpresas.ListarEmpresas();
            cmbEmpresa.SelectedIndex = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescuento.Text) || cmbEmpresa.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde completar los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var nombreRepetido = controladoraPlanes.ListarPlanes().Any(p => p.Nombre == txtNombre.Text);

                if (nombreRepetido)
                {
                    MessageBox.Show("Ya existe un plan con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;
                decimal descuento = decimal.Parse(txtDescuento.Text);
                int idEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);

                controladoraPlanes.AgregarPlan(nombre, descuento, idEmpresa);
                MessageBox.Show("Plan agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
