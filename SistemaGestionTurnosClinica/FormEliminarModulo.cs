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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormEliminarModulo : Form
    {
        public Modulo moduloSeleccionado;

        public FormEliminarModulo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarModulo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (moduloSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un módulo para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el módulo {moduloSeleccionado.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        ControladoraModulos.Instancia.EliminarModulo(moduloSeleccionado.ModuloId);
                        MessageBox.Show("Módulo eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        moduloSeleccionado = null;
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

        public void RefrescarGrilla()
        {
            dgvModulos.AutoGenerateColumns = false;
            dgvModulos.Columns.Clear();

            dgvModulos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvModulos.DataSource = null;
            dgvModulos.DataSource = ControladoraModulos.Instancia.ListarModulos();
        }

        private void dgvTiposMovimiento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvModulos.Rows[e.RowIndex].DataBoundItem is Modulo modulo)
            {
                moduloSeleccionado = modulo;

                txtNombre.Text = moduloSeleccionado.Nombre;
            }
        }
    }
}
