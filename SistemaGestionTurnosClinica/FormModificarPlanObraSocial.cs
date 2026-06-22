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
    public partial class FormModificarPlanObraSocial : Form
    {
        public ControladoraPlanes controladoraPlanes = new ControladoraPlanes();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();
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
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.SelectedIndex = -1;

            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "EmpresaId";
            cmbEmpresa.DataSource = null;
            cmbEmpresa.DataSource = controladoraEmpresas.ListarEmpresas();
            cmbEmpresa.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            dgvPlanes.AutoGenerateColumns = false;

            var listaPlanes = controladoraPlanes.ListarPlanes();
            dgvPlanes.DataSource = null;

            dgvPlanes.DataSource = listaPlanes.Select(p => new
            {
                PlanId = p.PlanId,

                Nombre = p.Nombre,
                Descuento = p.Descuento,

                NombreEmpresa = p.Empresa.Nombre,
                Estado = p.Estado.Nombre

            }).ToList();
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

            var resultadosAplanados = resultados.Select(p => new
            {
                PlanId = p.PlanId,

                Nombre = p.Nombre,
                Descuento = p.Descuento,

                NombreEmpresa = p.Empresa.Nombre,
                Estado = p.Estado.Nombre

            }).ToList();

            dgvPlanes.DataSource = null;
            dgvPlanes.DataSource = resultadosAplanados;
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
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
                    if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescuento.Text) || cmbEmpresa.SelectedIndex < 0 || cmbEstado.SelectedIndex < 0)
                    {
                        MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int idEmpresaSeleccionada = Convert.ToInt32(cmbEmpresa.SelectedValue);
                    var planRepetido = controladoraPlanes.ListarPlanes().Any(p => p.Nombre == txtNombre.Text && p.EmpresaId == idEmpresaSeleccionada && p.PlanId != planSeleccionado.PlanId);

                    if (planRepetido)
                    {
                        MessageBox.Show("Ya existe un plan con ese nombre en esa empresa", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string nombre = txtNombre.Text;
                    decimal descuento = decimal.Parse(txtDescuento.Text);
                    int idEmpresa = Convert.ToInt32(cmbEmpresa.SelectedValue);
                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    controladoraPlanes.ModificarPlan(planSeleccionado.PlanId, nombre, descuento, idEmpresa, idEstado);
                    MessageBox.Show("Plan modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    txtDescuento.Clear();
                    cmbEmpresa.SelectedIndex = -1;
                    cmbEstado.SelectedIndex = -1;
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
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvPlanes.Rows[e.RowIndex].DataBoundItem;

                int idSeleccionado = filaOculta.PlanId;
                planSeleccionado = controladoraPlanes.BuscarPlanPorId(idSeleccionado);
                
                txtNombre.Text = planSeleccionado.Nombre;
                txtDescuento.Text = planSeleccionado.Descuento.ToString();
                cmbEmpresa.SelectedValue = planSeleccionado.EmpresaId;
                cmbEstado.SelectedValue = planSeleccionado.EstadoId;
            }
        }
    }
}
