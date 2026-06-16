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
        public ControladoraPlanes controladoraPlanes = new ControladoraPlanes();
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public ControladoraPacientes controladoraPacientes = new ControladoraPacientes();
        public Plan planSeleccionado;

        public FormEliminarPlanObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarPlanObraSocial_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvPlanes.AutoGenerateColumns = false;
            dgvPlanes.Columns.Clear();
            dgvPlanes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvPlanes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descuento",
                HeaderText = "Descuento"
            });

            dgvPlanes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreEmpresa",
                HeaderText = "Empresa"
            });

            dgvPlanes.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            var listaPlanes = controladoraPlanes.ListarPlanes();
            dgvPlanes.DataSource = null;
            dgvPlanes.DataSource = listaPlanes;

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }


        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Plan> resultados = controladoraPlanes.ListarPlanes();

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

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(e => e.EstadoId == filtroEstado);
            }

            dgvPlanes.DataSource = null;
            dgvPlanes.DataSource = resultados.ToList();

        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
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
                    if (controladoraPacientes.ValidarPlanEnUso(planSeleccionado.PlanId))
                    {
                        MessageBox.Show("No se puede eliminar el plan porque tiene pacientes asignados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el plan {planSeleccionado.Nombre} de la empresa {planSeleccionado.Empresa.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        controladoraPlanes.EliminarPlan(planSeleccionado.PlanId);
                        MessageBox.Show("Plan eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        txtDescuento.Clear();
                        cmbEmpresa.SelectedIndex = -1;
                        cmbEstado.SelectedIndex = -1;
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
            if (e.RowIndex >= 0)
            {
                planSeleccionado = (Plan)dgvPlanes.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = planSeleccionado.Nombre;
                txtDescuento.Text = planSeleccionado.Descuento.ToString();
                cmbEmpresa.SelectedValue = planSeleccionado.EmpresaId;
                cmbEstado.SelectedValue = planSeleccionado.EstadoId;
            }
        }
    }
}
