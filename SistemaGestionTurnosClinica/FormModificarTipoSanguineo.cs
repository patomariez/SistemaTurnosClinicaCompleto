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
    public partial class FormModificarTipoSanguineo : Form
    {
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
                    string grupo = txtGrupo.Text.Trim().ToUpper();

                    if (string.IsNullOrWhiteSpace(grupo) || !Regex.IsMatch(grupo, @"^(A|B|AB|O)$"))
                    {
                        MessageBox.Show("Ingrese un grupo sanguíneo válido (A, B, AB, O)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtGrupo.Focus();
                        return;
                    }

                    if (cmbFactor.SelectedIndex < 0)
                    {
                        MessageBox.Show("Seleccione un factor válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cmbFactor.Focus();
                        return;
                    }

                    string factor = cmbFactor.SelectedItem.ToString().Trim();

                    ControladoraTiposSangre.Instancia.ModificarTipo(tipoSanguineoSeleccionado.TipoSangreId, grupo, factor);
                    MessageBox.Show("Tipo sanguíneo modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtGrupo.Clear();
                    cmbFactor.SelectedIndex = -1;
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
            if (e.RowIndex >= 0 && dgvTiposSanguineo.Rows[e.RowIndex].DataBoundItem is TipoSangre tipo)
            {
                tipoSanguineoSeleccionado = tipo;

                txtGrupo.Text = tipoSanguineoSeleccionado.Grupo;
                cmbFactor.SelectedItem = tipoSanguineoSeleccionado.Factor;
            }
        }
    }
}
