using Controladora;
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
    public partial class FormAgregarGrupo : Form
    {
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();
        public ControladoraAcciones controladoraAcciones = new ControladoraAcciones();
        public ControladoraFormularios controladoraFormularios = new ControladoraFormularios();
        public ControladoraModulos controladoraModulos = new ControladoraModulos();

        public BindingList<Accion> listaAccionesGrupo = new BindingList<Accion>();
        public BindingList<Grupo> listaPadresGrupo = new BindingList<Grupo>();

        private bool ignorarEventosPadres = false;
        private bool ignorarEventosGrilla = false;

        public FormAgregarGrupo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgregarGrupo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        public void RefrescarGrilla()
        {
            dgvAcciones.AutoGenerateColumns = false;
            dgvAcciones.Columns.Clear();

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreAccion",
                DataPropertyName = "Nombre",
                HeaderText = "Acción Permiso"
            });

            dgvAcciones.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Estado",
                HeaderText = "Asignado"
            });

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = controladoraAcciones.ListarAcciones();

            lstAccionesGrupo.DataSource = listaAccionesGrupo;
            lstAccionesGrupo.DisplayMember = "Nombre";
            lstAccionesGrupo.ValueMember = "AccionId";

            dgvGruposPadre.AutoGenerateColumns = false;
            dgvGruposPadre.Columns.Clear();

            dgvGruposPadre.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombrePadre",
                DataPropertyName = "Nombre",
                HeaderText = "Grupo Superior"
            });

            dgvGruposPadre.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "EstadoPadre",
                HeaderText = "Asignar como Padre"
            });

            lstGruposPadre.DisplayMember = "Nombre";
            lstGruposPadre.ValueMember = "GrupoId";
            lstGruposPadre.DataSource = listaPadresGrupo;

            dgvGruposPadre.DataSource = controladoraGrupos.ListarGrupos().ToList();
        }


        public void CargarCombobox()
        {
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = controladoraModulos.ListarModulos();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Accion> resultados = controladoraAcciones.ListarAcciones();

            if (cmbModulo.SelectedIndex >= 0)
            {
                int filtroModulo = Convert.ToInt32(cmbModulo.SelectedValue);
                var formulariosModulo = controladoraFormularios.ListarFormulariosPorModulo(filtroModulo);
                List<int> idsFormularios = formulariosModulo.Select(f => f.FormularioId).ToList();
                resultados = resultados.Where(a => idsFormularios.Contains(a.FormularioId));
            }

            if (cmbFormulario.SelectedIndex >= 0)
            {
                int filtroFormulario = Convert.ToInt32(cmbFormulario.SelectedValue);
                resultados = resultados.Where(a => a.FormularioId == filtroFormulario);
            }

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = resultados.ToList();

            MarcarAccionesSeleccionadasEnGrilla();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
            cmbModulo.SelectedIndex = -1;
            cmbFormulario.DataSource = null;
            dgvAcciones.DataSource = null;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescripcion.Text))
                {
                    MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var nombreRepetido = controladoraGrupos.ListarGrupos().Any(g => g.Nombre == txtNombre.Text);

                if (nombreRepetido)
                {
                    MessageBox.Show("Ya existe un grupo con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;

                List<int> idsAccionesFinales = listaAccionesGrupo.Select(a => a.AccionId).ToList();

                List<int> idsPadres = listaPadresGrupo.Select(g => g.GrupoId).ToList();

                controladoraGrupos.AgregarGrupo(nombre, descripcion, idsAccionesFinales, idsPadres);
                MessageBox.Show("Grupo agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarcarAccionesSeleccionadasEnGrilla()
        {
            ignorarEventosGrilla = true;

            foreach (DataGridViewRow fila in dgvAcciones.Rows)
            {
                if (fila.IsNewRow) continue;

                Accion accionGrilla = (Accion)fila.DataBoundItem;
                if (accionGrilla != null)
                {
                    bool yaEstaSeleccionada = listaAccionesGrupo.Any(a => a.AccionId == accionGrilla.AccionId);
                    fila.Cells["Asignado"].Value = yaEstaSeleccionada;
                }
            }

            ignorarEventosGrilla = false;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbFormulario.DataSource = null;
            var idModulo = Convert.ToInt32(cmbModulo.SelectedValue);
            cmbFormulario.DataSource = controladoraFormularios.ListarFormulariosPorModulo(idModulo);
            cmbFormulario.DisplayMember = "Nombre";
            cmbFormulario.ValueMember = "FormularioId";
        }

        private void dgvAcciones_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvAcciones.IsCurrentCellDirty)
            {
                dgvAcciones.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvAcciones_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (ignorarEventosGrilla) return;

            if (e.RowIndex >= 0 && dgvAcciones.Columns[e.ColumnIndex].Name == "Estado")
            {
                bool estaTildado = Convert.ToBoolean(dgvAcciones.Rows[e.RowIndex].Cells["Estado"].Value);
                Accion accionModificada = (Accion)dgvAcciones.Rows[e.RowIndex].DataBoundItem;

                if (estaTildado)
                {
                    if (!listaAccionesGrupo.Any(a => a.AccionId == accionModificada.AccionId))
                    {
                        listaAccionesGrupo.Add(accionModificada);
                    }
                }
                else
                {
                    var accionAEliminar = listaAccionesGrupo.FirstOrDefault(a => a.AccionId == accionModificada.AccionId);
                    if (accionAEliminar != null)
                    {
                        listaAccionesGrupo.Remove(accionAEliminar);
                    }
                }
            }
        }

        private void dgvGruposPadre_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvGruposPadre.IsCurrentCellDirty)
            {
                dgvGruposPadre.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvGruposPadre_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (ignorarEventosPadres) return;

            if (e.RowIndex >= 0 && dgvGruposPadre.Columns[e.ColumnIndex].Name == "EstadoPadre")
            {
                bool estaTildado = Convert.ToBoolean(dgvGruposPadre.Rows[e.RowIndex].Cells["EstadoPadre"].Value);
                Grupo grupoSeleccionadoGrilla = (Grupo)dgvGruposPadre.Rows[e.RowIndex].DataBoundItem;

                if (estaTildado)
                {
                    if (!listaPadresGrupo.Any(g => g.GrupoId == grupoSeleccionadoGrilla.GrupoId))
                    {
                        listaPadresGrupo.Add(grupoSeleccionadoGrilla);
                    }
                }
                else
                {
                    var padreAEliminar = listaPadresGrupo.FirstOrDefault(g => g.GrupoId == grupoSeleccionadoGrilla.GrupoId);
                    if (padreAEliminar != null)
                    {
                        listaPadresGrupo.Remove(padreAEliminar);
                    }
                }
            }
        }
    }
}
