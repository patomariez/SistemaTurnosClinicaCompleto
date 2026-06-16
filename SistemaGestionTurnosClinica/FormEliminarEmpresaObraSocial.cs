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
    public partial class FormEliminarEmpresaObraSocial : Form
    {
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();
        public ControladoraPlanes controladoraPlanes = new ControladoraPlanes();
        public Empresa empresaSeleccionada;

        public FormEliminarEmpresaObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarEmpresaObraSocial_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvEmpresas.AutoGenerateColumns = false;
            dgvEmpresas.Columns.Clear();
            dgvEmpresas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvEmpresas.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvEmpresas.DataSource = null;
            dgvEmpresas.DataSource = controladoraEmpresas.ListarEmpresas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (empresaSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una empresa para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    if (controladoraPlanes.ValidarEmpresaEnUso(empresaSeleccionada.EmpresaId))
                    {
                        MessageBox.Show("No se puede eliminar la empresa porque tiene planes asignados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar la empresa {empresaSeleccionada.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        controladoraEmpresas.EliminarEmpresa(empresaSeleccionada.EmpresaId);
                        MessageBox.Show("Empresa eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        empresaSeleccionada = null;
                        RefrescarGrilla();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvEmpresas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                empresaSeleccionada = (Empresa)dgvEmpresas.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = empresaSeleccionada.Nombre;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
