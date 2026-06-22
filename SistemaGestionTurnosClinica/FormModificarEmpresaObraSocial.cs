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
            CargarCombobox();
            RefrescarGrilla();
        }

        public void CargarCombobox()
        {
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
        }

        public void RefrescarGrilla()
        {
            dgvEmpresas.AutoGenerateColumns = false;
            dgvEmpresas.DataSource = null;

            var listaEmpresas = controladoraEmpresas.ListarEmpresas();

            dgvEmpresas.DataSource = listaEmpresas.Select(e => new
            {
                EmpresaId = e.EmpresaId,

                Nombre = e.Nombre,
                Estado = e.Estado.Nombre

            }).ToList();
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

                    var empresaRepetida = controladoraEmpresas.ListarEmpresas().Any(e => e.Nombre == txtNombre.Text && e.EmpresaId != empresaSeleccionada.EmpresaId);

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

                dynamic filaOculta = dgvEmpresas.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.EmpresaId;
                empresaSeleccionada = controladoraEmpresas.BuscarEmpresaPorId(idSeleccionado);

                txtNombre.Text = empresaSeleccionada.Nombre;
                cmbEstado.SelectedValue = empresaSeleccionada.EstadoId;
            }
        }
    }
}
