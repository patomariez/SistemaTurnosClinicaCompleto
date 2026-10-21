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
    public partial class FormEliminarEspecialidad : Form
    {
        public Especialidad especialidadSeleccionada;

        public FormEliminarEspecialidad()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarEspecialidad_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvEspecialidades.AutoGenerateColumns = false;
            dgvEspecialidades.Columns.Clear();
            dgvEspecialidades.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvEspecialidades.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvEspecialidades.DataSource = null;
            dgvEspecialidades.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidades();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = ControladoraEstadosEspecialidad.Instancia.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoEspecialidadId";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Especialidad> resultados = ControladoraEspecialidades.Instancia.ListarEspecialidades();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(e => e.Nombre.ToLower().Contains(filtroNombre));
            }

            dgvEspecialidades.DataSource = null;
            dgvEspecialidades.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (especialidadSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una especialidad para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    if (ControladoraMedicos.Instancia.ValidarEspecialidadEnUso(especialidadSeleccionada.EspecialidadId))
                    {
                        MessageBox.Show("No se puede eliminar la especialidad porque tiene médicos asignados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar la especialidad {especialidadSeleccionada.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        ControladoraEspecialidades.Instancia.EliminarEspecialidad(especialidadSeleccionada.EspecialidadId);
                        MessageBox.Show("Especialidad eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        cmbEstado.SelectedIndex = -1;
                        especialidadSeleccionada = null;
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

        private void dgvEspecialidades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                especialidadSeleccionada = (Especialidad)dgvEspecialidades.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = especialidadSeleccionada.Nombre;
                cmbEstado.SelectedValue = especialidadSeleccionada.EstadoEspecialidadId;
            }
        }
    }
}
