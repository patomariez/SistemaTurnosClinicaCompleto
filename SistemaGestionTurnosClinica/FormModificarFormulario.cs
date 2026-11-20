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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormModificarFormulario : Form
    {
        public Formulario formularioSeleccionado;

        public FormModificarFormulario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarFormulario_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Formulario> resultados = ControladoraFormularios.Instancia.ListarFormularios();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(f => f.Nombre.ToLower().Contains(filtroNombre));
            }

            if (cmbModulo.SelectedIndex >= 0)
            {
                int idModulo = Convert.ToInt32(cmbModulo.SelectedValue);
                resultados = resultados.Where(f => f.ModuloId == idModulo);
            }

            dgvFormularios.DataSource = null;
            dgvFormularios.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cmbModulo.SelectedIndex = -1;
            formularioSeleccionado = null;
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (formularioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un formulario para modificar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nombre = txtNombre.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre) || !Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{3,60}$"))
                {
                    MessageBox.Show("Ingrese un nombre de formulario válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (cmbModulo.SelectedIndex < 0)
                {
                    MessageBox.Show("Debe seleccionar un módulo", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbModulo.Focus();
                    return;
                }

                int idModulo = Convert.ToInt32(cmbModulo.SelectedValue);

                ControladoraFormularios.Instancia.ModificarFormulario(formularioSeleccionado.FormularioId, nombre, idModulo);
                MessageBox.Show("Formulario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                cmbModulo.SelectedIndex = -1;
                formularioSeleccionado = null;

                RefrescarGrilla();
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

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            dgvFormularios.AutoGenerateColumns = false;
            dgvFormularios.Columns.Clear();

            dgvFormularios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvFormularios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Modulo",
                DataPropertyName = "Modulo",
                HeaderText = "Módulo"
            });

            dgvFormularios.DataSource = null;
            dgvFormularios.DataSource = ControladoraFormularios.Instancia.ListarFormularios();
        }

        private void dgvFormularios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvFormularios.Columns[e.ColumnIndex].Name == "Modulo")
            {
                if (e.Value is Modulo modulo)
                {
                    e.Value = modulo.Nombre;
                    e.FormattingApplied = true;
                }
            }
        }

        private void dgvFormularios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                formularioSeleccionado = (Formulario)dgvFormularios.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = formularioSeleccionado.Nombre;
                cmbModulo.SelectedValue = formularioSeleccionado.ModuloId;
            }
        }
    }
}
