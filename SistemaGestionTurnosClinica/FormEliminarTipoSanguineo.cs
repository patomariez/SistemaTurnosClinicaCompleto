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
    public partial class FormEliminarTipoSanguineo : Form
    {
        public TipoSangre tipoSangreSeleccionado;

        public FormEliminarTipoSanguineo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarTipoSanguineo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvTiposSanguineo.AutoGenerateColumns = false;
            dgvTiposSanguineo.Columns.Clear();

            dgvTiposSanguineo.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Grupo",
                HeaderText = "Grupo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTiposSanguineo.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Factor",
                HeaderText = "Factor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTiposSanguineo.DataSource = null;
            dgvTiposSanguineo.DataSource = ControladoraTiposSangre.Instancia.ListarTiposSanguineos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tipoSangreSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un tipo sanguíneo para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el tipo sanguíneo {tipoSangreSeleccionado.Grupo}{tipoSangreSeleccionado.Factor}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        ControladoraTiposSangre.Instancia.EliminarTipo(tipoSangreSeleccionado.TipoSangreId);
                        MessageBox.Show("Tipo sanguíneo eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtGrupo.Clear();
                        cmbFactor.SelectedIndex = -1;
                        tipoSangreSeleccionado = null;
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

        private void dgvTiposSanguineo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTiposSanguineo.Rows[e.RowIndex].DataBoundItem is TipoSangre tipo)
            {
                tipoSangreSeleccionado = tipo;

                txtGrupo.Text = tipoSangreSeleccionado.Grupo;
                cmbFactor.SelectedItem = tipoSangreSeleccionado.Factor;
            }
        }
    }
}
