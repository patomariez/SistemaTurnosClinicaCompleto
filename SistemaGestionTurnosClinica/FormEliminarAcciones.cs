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
    public partial class FormEliminarAcciones : Form
    {
        public Accion accionSeleccionada;

        public FormEliminarAcciones()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarAcciones_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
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
            dgvAcciones.AutoGenerateColumns = false;
            dgvAcciones.Columns.Clear();
            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Formulario",
                DataPropertyName = "Formulario",
                HeaderText = "Formulario"
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Modulo",
                HeaderText = "Módulo"
            });

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = ControladoraAcciones.Instancia.ListarAcciones();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Accion> resultados = ControladoraAcciones.Instancia.ListarAcciones();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim();
                resultados = resultados.Where(a => a.Nombre.Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                string filtroDescripcion = txtDescripcion.Text.Trim().ToLower();
                resultados = resultados.Where(a => a.Descripcion.ToLower().Contains(filtroDescripcion));
            }

            if (cmbModulo.SelectedIndex >= 0)
            {
                int filtroModulo = Convert.ToInt32(cmbModulo.SelectedValue);
                resultados = resultados.Where(a => a.Formulario.Modulo.ModuloId == filtroModulo);
            }

            if (cmbFormulario.SelectedIndex >= 0)
            {
                int filtroFormulario = Convert.ToInt32(cmbFormulario.SelectedValue);
                resultados = resultados.Where(a => a.Formulario.FormularioId == filtroFormulario);
            }

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (accionSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una acción para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]{3,80}$"))
                    {
                        MessageBox.Show("Ingrese un nombre válido", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || !Regex.IsMatch(txtDescripcion.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.,:;]{3,150}$"))
                    {
                        MessageBox.Show("Ingrese una descripción válida", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtDescripcion.Focus();
                        return;
                    }

                    if (cmbFormulario.SelectedIndex < 0)
                    {
                        MessageBox.Show("Recuerde seleccionar un módulo y un formulario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cmbFormulario.Focus();
                        return;
                    }

                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar la acción {accionSeleccionada.Nombre} del formulario {accionSeleccionada.Formulario.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {

                        ControladoraAcciones.Instancia.EliminarAccion(accionSeleccionada.AccionId);
                        MessageBox.Show("Acción eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        txtDescripcion.Clear();
                        cmbFormulario.SelectedIndex = -1;
                        cmbModulo.SelectedIndex = -1;
                        accionSeleccionada = null;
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

        private void dgvAcciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                accionSeleccionada = (Accion)dgvAcciones.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = accionSeleccionada.Nombre;
                txtDescripcion.Text = accionSeleccionada.Descripcion;
                cmbModulo.SelectedValue = accionSeleccionada.Formulario.Modulo.ModuloId;
                cmbFormulario.SelectedValue = accionSeleccionada.Formulario.FormularioId;
            }
        }

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModulo.SelectedItem is Modulo moduloSeleccionado)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DataSource = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(moduloSeleccionado.ModuloId);
                cmbFormulario.DisplayMember = "Nombre";
                cmbFormulario.ValueMember = "FormularioId";
            }
        }

        private void dgvAcciones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAcciones.Rows[e.RowIndex].DataBoundItem is Accion accion)
            {
                if (dgvAcciones.Columns[e.ColumnIndex].Name == "Formulario")
                {
                    e.Value = accion.Formulario?.Nombre;
                    e.FormattingApplied = true;
                }
                else if (dgvAcciones.Columns[e.ColumnIndex].Name == "Modulo")
                {
                    e.Value = accion.Formulario?.Modulo?.Nombre;
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
