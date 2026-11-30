using Controladora;
using Entidades.Parámetros;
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
    public partial class FormEliminarPlanObraSocial : Form
    {
        public Plan planSeleccionado;

        public FormEliminarPlanObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarPlanObraSocial_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            RefrescarGrilla();
        }

        public void CargarCombobox()
        {
            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = null;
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
                string filtroDescuento = txtDescuento.Text.Trim();
                resultados = resultados.Where(p => p.Descuento.ToString().Contains(filtroDescuento));
            }

            if (cmbEmpresa.SelectedIndex >= 0 && cmbEmpresa.SelectedValue is int filtroEmpresa)
            {
                resultados = resultados.Where(p => p.EmpresaId == filtroEmpresa);
            }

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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (planSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un plan para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el plan {planSeleccionado.Nombre} de la empresa {planSeleccionado.Empresa.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        ControladoraPlanes.Instancia.EliminarPlan(planSeleccionado.PlanId);
                        MessageBox.Show("Plan eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        txtDescuento.Clear();
                        cmbEmpresa.SelectedIndex = -1;
                        planSeleccionado = null;
                        RefrescarGrilla();
                    }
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
