using Controladora;
using Entidades.Parámetros;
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
    public partial class FormModificarPlanObraSocial : Form
    {
        public Plan planSeleccionado;

        public FormModificarPlanObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarPlanObraSocial_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            RefrescarGrilla();
        }

        public void CargarCombobox()
        {
            cmbEmpresa.DataSource = null;
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = ControladoraEmpresas.Instancia.ListarEmpresas();
            cmbEmpresa.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            dgvPlanes.AutoGenerateColumns = false;
            dgvPlanes.Columns.Clear();

            dgvPlanes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Plan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPlanes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descuento",
                DataPropertyName = "Descuento",
                HeaderText = "Descuento (%)"
            });

            dgvPlanes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Empresa",
                HeaderText = "Empresa Obra Social"
            });

            dgvPlanes.DataSource = null;
            dgvPlanes.DataSource = ControladoraPlanes.Instancia.ListarPlanes();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Plan> resultados = ControladoraPlanes.Instancia.ListarPlanes();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
            {
                string filtroDescuento = txtDescuento.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Descuento.ToString().ToLower().Contains(filtroDescuento));
            }

            if (cmbEmpresa.SelectedIndex >= 0)
            {
                int filtroEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);
                resultados = resultados.Where(e => e.EmpresaId == filtroEmpresa);
            }

            planSeleccionado = null;
            dgvPlanes.DataSource = null;
            dgvPlanes.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDescuento.Clear();
            cmbEmpresa.SelectedIndex = -1;
            planSeleccionado = null;
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (planSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un plan para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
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

                    int idEmpresaSeleccionada = Convert.ToInt32(cmbEmpresa.SelectedValue);
                    string nombre = txtNombre.Text;
                    int idEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);

                    ControladoraPlanes.Instancia.ModificarPlan(planSeleccionado.PlanId, nombre, descuento, idEmpresa);
                    MessageBox.Show("Plan modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    txtDescuento.Clear();
                    cmbEmpresa.SelectedIndex = -1;
                    planSeleccionado = null;

                    RefrescarGrilla();
                }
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

        private void dgvPlanes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPlanes.Rows[e.RowIndex].DataBoundItem is Plan plan)
            {
                planSeleccionado = plan;

                txtNombre.Text = planSeleccionado.Nombre;
                txtDescuento.Text = planSeleccionado.Descuento.ToString();
                cmbEmpresa.SelectedValue = planSeleccionado.EmpresaId;
            }
        }

        private void dgvPlanes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPlanes.Rows[e.RowIndex].DataBoundItem is Plan plan)
            {
                if (dgvPlanes.Columns[e.ColumnIndex].Name == "Empresa")
                {
                    e.Value = plan.Empresa?.Nombre;
                    e.FormattingApplied = true;
                }
                else if (dgvPlanes.Columns[e.ColumnIndex].Name == "Descuento")
                {
                    e.Value = $"{plan.Descuento:0.##}%";
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
