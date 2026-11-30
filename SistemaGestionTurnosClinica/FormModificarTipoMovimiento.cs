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
    public partial class FormModificarTipoMovimiento : Form
    {
        public TipoMovimiento tipoMovimientoSeleccionado;

        public FormModificarTipoMovimiento()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarTipoMovimiento_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tipoMovimientoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un tipo de movimiento para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{3,60}$"))
                    {
                        MessageBox.Show("Ingrese un nombre válido (entre 3 y 60 letras, sin números ni símbolos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    string nombre = txtNombre.Text;

                    ControladoraTiposMovimiento.Instancia.ModificarTipoMovimiento(tipoMovimientoSeleccionado.TipoMovimientoId, nombre);
                    MessageBox.Show("Tipo de movimiento modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    tipoMovimientoSeleccionado = null;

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
