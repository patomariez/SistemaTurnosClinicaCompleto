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
    public partial class FormModificarGrupos : Form
    {
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public ControladoraModulos controladoraModulos = new ControladoraModulos();
        public ControladoraAcciones controladoraAcciones = new ControladoraAcciones();
        public ControladoraFormularios controladoraFormularios = new ControladoraFormularios();
        public Grupo grupoSeleccionado;

        public FormModificarGrupos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarGrupos_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();
        }

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = controladoraModulos.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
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

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Accion> resultados = controladoraAcciones.ListarAcciones();

            if (cmbModulo.SelectedIndex >= 0)
            {
                Modulo filtroModulo = (Modulo)cmbModulo.SelectedItem;

                var formulariosModulo = controladoraFormularios.ListarFormulariosPorModulo(filtroModulo.ModuloId);
                List<int> idsFormulariosPermitidos = formulariosModulo.Select(f => f.FormularioId).ToList();
                resultados = resultados.Where(a => idsFormulariosPermitidos.Contains(a.FormularioId));
            }

            if (cmbFormulario.SelectedIndex >= 0)
            {
                Formulario filtroFormulario = (Formulario)cmbFormulario.SelectedItem;
                resultados = resultados.Where(a => a.FormularioId == filtroFormulario.FormularioId);
            }

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (grupoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un grupo para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    bool hayAccionTildada = false;

                    foreach (DataGridViewRow fila in dgvAcciones.Rows)
                    {
                        bool estaTildado = Convert.ToBoolean(fila.Cells["Estado"].Value);

                        if (estaTildado)
                        {
                            hayAccionTildada = true;
                            break;
                        }
                    }

                    if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || (cmbEstado.SelectedIndex == -1) || (!hayAccionTildada))
                    {
                        MessageBox.Show("Recuerde completar todos los campos y seleccionar al menos una acción", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var grupoRepetido = controladoraGrupos.ListarGrupos().Any(g => g.Nombre == txtNombre.Text);

                    if (grupoRepetido)
                    {
                        MessageBox.Show("Ya existe un grupo con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string nombre = txtNombre.Text;
                    string descripcion = txtDescripcion.Text;
                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    List<int> idsAccionesSeleccionadas = new List<int>();

                    foreach (DataGridViewRow fila in dgvAcciones.Rows)
                    {
                        object valorCelda = fila.Cells["Estado"].Value;

                        bool estaTildado = Convert.ToBoolean(valorCelda);

                        if (estaTildado)
                        {
                            Accion accion = (Accion)fila.DataBoundItem;
                            idsAccionesSeleccionadas.Add(accion.AccionId);
                        }
                    }

                    controladoraGrupos.ModificarGrupo(grupoSeleccionado.GrupoId, nombre, descripcion, idEstado, idsAccionesSeleccionadas);
                    MessageBox.Show("Grupo modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    txtDescripcion.Clear();
                    cmbEstado.SelectedIndex = -1;
                    grupoSeleccionado = null;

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

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModulo.SelectedItem is Modulo moduloSeleccionado)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DataSource = controladoraFormularios.ListarFormulariosPorModulo(moduloSeleccionado.ModuloId);
                cmbFormulario.DisplayMember = "Nombre";
            }
        }

        private void dgvGrupos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                grupoSeleccionado = (Grupo)dgvGrupos.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = grupoSeleccionado.Nombre;
                txtDescripcion.Text = grupoSeleccionado.Descripcion;
                cmbEstado.SelectedValue = grupoSeleccionado.EstadoId;

                foreach (DataGridViewRow fila in dgvAcciones.Rows)
                {
                    fila.Cells["Estado"].Value = false;
                }

                if (grupoSeleccionado != null && grupoSeleccionado.Acciones != null)
                {
                    foreach (DataGridViewRow fila in dgvAcciones.Rows)
                    {
                        Accion accionGrilla = (Accion)fila.DataBoundItem;

                        bool yaLaTiene = grupoSeleccionado.Acciones.Any(a => a.AccionId == accionGrilla.AccionId);

                        if (yaLaTiene)
                        {
                            fila.Cells["Estado"].Value = true;
                        }
                    }
                }
            }
        }
    }
}
