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
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraEstadosUsuario controladoraEstados = new ControladoraEstadosUsuario();
        public Grupo grupoSeleccionado;

        public FormEliminarGrupo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarGrupo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvGrupos.AutoGenerateColumns = false;
            dgvGrupos.Columns.Clear();
            dgvGrupos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvGrupos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción"
            });

            dgvGrupos.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvGrupos.DataSource = null;
            dgvGrupos.DataSource = controladoraGrupos.ListarGrupos();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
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
                    if (controladoraUsuarios.ValidarGrupoEnUso(grupoSeleccionado.GrupoId))
                    {
                        MessageBox.Show("No se puede eliminar el grupo porque tiene usuarios asignados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el grupo {grupoSeleccionado.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        controladoraGrupos.EliminarGrupo(grupoSeleccionado.GrupoId);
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
    }
}
