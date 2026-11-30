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
    public partial class FormEliminarTipoMovimiento : Form
    {
        public TipoMovimiento tipoMovimientoSeleccionado;

        public FormEliminarTipoMovimiento()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarTipoMovimiento_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tipoMovimientoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un tipo de movimiento para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el tipo de movimiento {tipoMovimientoSeleccionado.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        ControladoraTiposMovimiento.Instancia.EliminarTipoMovimiento(tipoMovimientoSeleccionado.TipoMovimientoId);
                        MessageBox.Show("Tipo de Movimiento eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        tipoMovimientoSeleccionado = null;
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

        public void RefrescarGrilla()
        {
            dgvTiposMovimiento.AutoGenerateColumns = false;
            dgvTiposMovimiento.Columns.Clear();

            dgvTiposMovimiento.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTiposMovimiento.DataSource = null;
            dgvTiposMovimiento.DataSource = ControladoraTiposMovimiento.Instancia.ListarTiposMovimiento();
        }

        private void dgvTiposMovimiento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTiposMovimiento.Rows[e.RowIndex].DataBoundItem is TipoMovimiento tipoMovimiento)
            {
                tipoMovimientoSeleccionado = tipoMovimiento;

                txtNombre.Text = tipoMovimiento.Nombre;
            }
        }
    }
}
