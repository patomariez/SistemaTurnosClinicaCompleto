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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormModificarEspecialidad : Form
    {
        public Especialidad especialidadSeleccionada;

        public FormModificarEspecialidad()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarEspecialidad_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        public void RefrescarGrilla()
        {
            dgvEspecialidades.AutoGenerateColumns = false;
            dgvEspecialidades.Columns.Clear();

            dgvEspecialidades.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEspecialidades.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvEspecialidades.DataSource = null;
            dgvEspecialidades.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidades();
        }

        public void CargarCombobox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoEspecialidadId";
            cmbEstado.DataSource = ControladoraEstadosEspecialidad.Instancia.ListarEstados();
            cmbEstado.SelectedIndex = -1;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Especialidad> resultados = ControladoraEspecialidades.Instancia.ListarEspecialidades();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(e => e.Nombre.ToLower().Contains(filtroNombre));
            }
            if (cmbEstado.SelectedIndex >= 0 && cmbEstado.SelectedValue is int filtroEstado)
            {
                resultados = resultados.Where(e => e.EstadoEspecialidadId == filtroEstado);
            }

            especialidadSeleccionada = null;
            dgvEspecialidades.DataSource = null;
            dgvEspecialidades.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cmbEstado.SelectedIndex = -1;
            especialidadSeleccionada = null;
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (especialidadSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una especialidad para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{3,60}$"))
                    {
                        MessageBox.Show("Ingrese un nombre de especialidad válido (entre 3 y 60 letras, sin números ni símbolos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    if (cmbEstado.SelectedIndex < 0)
                    {
                        MessageBox.Show("Recuerde seleccionar un estado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string nombre = txtNombre.Text;
                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    ControladoraEspecialidades.Instancia.ModificarEspecialidad(especialidadSeleccionada.EspecialidadId, nombre, idEstado);
                    MessageBox.Show("Especialidad modificada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    cmbEstado.SelectedIndex = -1;
                    especialidadSeleccionada = null;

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

        private void dgvEspecialidades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEspecialidades.Rows[e.RowIndex].DataBoundItem is Especialidad especialidad)
            {
                especialidadSeleccionada = especialidad;

                txtNombre.Text = especialidadSeleccionada.Nombre;
                cmbEstado.SelectedValue = especialidadSeleccionada.EstadoEspecialidadId;
            }
        }

        private void dgvEspecialidades_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvEspecialidades.Rows[e.RowIndex].DataBoundItem is Especialidad especialidad && dgvEspecialidades.Columns[e.ColumnIndex].Name == "Estado")
            {
                e.Value = especialidad.Estado.Nombre;
                e.FormattingApplied = true;
            }
        }
    }
}
