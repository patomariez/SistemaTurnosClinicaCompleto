using Controladora;
using Entidades.Parámetros;
using Entidades.Seguridad;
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
    public partial class FormModificarEmpresaObraSocial : Form
    {
        public ControladoraEmpresas controladoraEmpresas = new ControladoraEmpresas();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public Empresa empresaSeleccionada;

        public FormModificarEmpresaObraSocial()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarEmpresaObraSocial_Load(object sender, EventArgs e)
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

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (empresaSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una empresa para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrEmpty(txtNombre.Text) || cmbEstado.SelectedIndex < 0)
                    {
                        MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var empresaRepetida = controladoraEmpresas.ListarEmpresas().Any(e => e.Nombre == txtNombre.Text);

                    if (empresaRepetida)
                    {
                        MessageBox.Show("Ya existe una empresa con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string nombre = txtNombre.Text;
                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    controladoraEmpresas.ModificarEmpresa(empresaSeleccionada.EmpresaId, nombre, idEstado);
                    MessageBox.Show("Empresa modificada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    cmbEstado.SelectedIndex = -1;
                    empresaSeleccionada = null;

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

        private void dgvEmpresas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                empresaSeleccionada = (Empresa)dgvEmpresas.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = empresaSeleccionada.Nombre;
                cmbEstado.SelectedValue = empresaSeleccionada.EstadoId;
            }
        }
    }
}
