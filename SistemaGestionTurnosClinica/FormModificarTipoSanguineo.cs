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
    public partial class FormModificarTipoSanguineo : Form
    {
        public ControladoraTiposSangre controladoraTiposSangre = new ControladoraTiposSangre();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public TipoSangre tipoSanguineoSeleccionado;

        public FormModificarTipoSanguineo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarTipoSanguineo_Load(object sender, EventArgs e)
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
                HeaderText = "Grupo"
            });

            dgvTiposSanguineo.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Factor",
                HeaderText = "Factor"
            });

            dgvTiposSanguineo.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvTiposSanguineo.DataSource = null;
            dgvTiposSanguineo.DataSource = controladoraTiposSangre.ListarTiposSanguineos();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tipoSanguineoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un tipo sanguíneo para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrEmpty(txtGrupo.Text) || cmbFactor.SelectedIndex < 0 || cmbEstado.SelectedIndex < 0)
                    {
                        MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var tipoRepetido = controladoraTiposSangre.ListarTiposSanguineos().Any(t => t.Grupo == txtGrupo.Text && t.Factor == cmbFactor.SelectedItem.ToString());

                    if (tipoRepetido)
                    {
                        MessageBox.Show("Ya existe ese tipo sanguíneo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string grupo = txtGrupo.Text;
                    string factor = cmbFactor.SelectedItem.ToString();
                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    controladoraTiposSangre.ModificarTipo(tipoSanguineoSeleccionado.TipoSangreId, grupo, factor, idEstado);
                    MessageBox.Show("Tipo sanguíneo modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtGrupo.Clear();
                    cmbFactor.SelectedIndex = -1;
                    cmbEstado.SelectedIndex = -1;
                    tipoSanguineoSeleccionado = null;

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

        private void dgvTiposSanguineo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tipoSanguineoSeleccionado = (TipoSangre)dgvTiposSanguineo.Rows[e.RowIndex].DataBoundItem;

                txtGrupo.Text = tipoSanguineoSeleccionado.Grupo;
                cmbFactor.SelectedItem = tipoSanguineoSeleccionado.Factor;
                cmbEstado.SelectedValue = tipoSanguineoSeleccionado.EstadoId;
            }
        }
    }
}
