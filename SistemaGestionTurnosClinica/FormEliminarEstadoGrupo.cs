using Controladora;
using Entidades.Core;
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
    public partial class FormEliminarEstadoGrupo : Form
    {
        private EstadoGrupo estadoSeleccionado;

        public FormEliminarEstadoGrupo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarEstadoGrupo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (estadoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un estado para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el estado {estadoSeleccionado.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        ControladoraEstadosGrupo.Instancia.EliminarEstadoGrupo(estadoSeleccionado.EstadoGrupoId);
                        MessageBox.Show("Estado de grupo eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        estadoSeleccionado = null;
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
            dgvEstados.AutoGenerateColumns = false;
            dgvEstados.Columns.Clear();

            dgvEstados.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEstados.DataSource = null;
            dgvEstados.DataSource = ControladoraEstadosGrupo.Instancia.ListarEstados();
        }

        private void dgvEstados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEstados.Rows[e.RowIndex].DataBoundItem is EstadoGrupo estado)
            {
                estadoSeleccionado = estado;
                txtNombre.Text = estadoSeleccionado.Nombre;
            }
        }
    }
}
