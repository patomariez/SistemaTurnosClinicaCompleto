using Controladora;
using Entidades.Seguridad;
using Modelo;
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
    public partial class FormEliminarGrupo : Form
    {
        public Grupo grupoSeleccionado;

        public FormEliminarGrupo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarGrupo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        public void CargarCombobox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoGrupoId";
            cmbEstado.DataSource = ControladoraEstadosGrupo.Instancia.ListarEstados();
            cmbEstado.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            dgvGrupos.AutoGenerateColumns = false;
            dgvGrupos.Columns.Clear();
            dgvGrupos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvGrupos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción"
            });

            dgvGrupos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            var listaGrupos = ControladoraGrupos.Instancia.ListarGrupos();

            dgvGrupos.DataSource = null;
            dgvGrupos.DataSource = listaGrupos.Select(g => new
            {
                GrupoId = g.GrupoId,
                Nombre = g.Nombre,
                Descripcion = g.Descripcion,
                Estado = g.EstadoGrupo.Nombre
            }).ToList();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grupoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un grupo para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el grupo {grupoSeleccionado.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        ControladoraGrupos.Instancia.EliminarGrupo(grupoSeleccionado.GrupoId);
                        MessageBox.Show("Grupo eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        txtDescripcion.Clear();
                        grupoSeleccionado = null;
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

        private void dgvGrupos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvGrupos.Rows[e.RowIndex].DataBoundItem;
                int idGrupo = filaOculta.GrupoId;
                grupoSeleccionado = ControladoraGrupos.Instancia.BuscarGrupoPorId(idGrupo);

                if (grupoSeleccionado != null)
                {
                    txtNombre.Text = grupoSeleccionado.Nombre;
                    txtDescripcion.Text = grupoSeleccionado.Descripcion;
                    cmbEstado.SelectedValue = grupoSeleccionado.EstadoGrupoId;
                }
            }
        }
    }
}
