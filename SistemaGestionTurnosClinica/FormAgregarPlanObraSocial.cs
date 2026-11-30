using Controladora;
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
    public partial class FormAgregarPlanObraSocial : Form
    {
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
            cmbEmpresa.DataSource = null;
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = ControladoraEmpresas.Instancia.ListarEmpresas();
            cmbEmpresa.SelectedIndex = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmpresa.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione una empresa de obra social", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbEmpresa.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]{2,60}$"))
                {
                    MessageBox.Show("Ingrese un nombre de plan válido (entre 2 y 60 caracteres, solo letras, números y espacios)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescuento.Text) || !decimal.TryParse(txtDescuento.Text.Trim(), out decimal descuento))
                {
                    MessageBox.Show("Ingrese un valor numérico válido para el descuento", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDescuento.Focus();
                    return;
                }

                if (descuento < 0 || descuento > 100)
                {
                    MessageBox.Show("El porcentaje de descuento debe estar comprendido entre 0 y 100", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDescuento.Focus();
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                int idEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);

                ControladoraPlanes.Instancia.AgregarPlan(nombre, descuento, idEmpresa);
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
