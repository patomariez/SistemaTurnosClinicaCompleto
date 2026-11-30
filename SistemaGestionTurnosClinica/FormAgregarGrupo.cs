using Controladora;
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
    public partial class FormAgregarGrupo : Form
    {
        public BindingList<Accion> listaAccionesGrupo = new BindingList<Accion>();
        public BindingList<Grupo> listaPadresGrupo = new BindingList<Grupo>();

        private bool ignorarEventosPadres = false;
        private bool ignorarEventosGrilla = false;

        private List<Accion> accionesActuales = new List<Accion>();
        private int paginaActual = 1;
        private const int tamañoPagina = 8;

        public FormAgregarGrupo()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgregarGrupo_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        public void RefrescarGrilla()
        {
            dgvAcciones.AutoGenerateColumns = false;
            dgvAcciones.Columns.Clear();

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Modulo",
                HeaderText = "Módulo",
                ReadOnly = true
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Formulario",
                HeaderText = "Formulario",
                ReadOnly = true
            });

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreAccion",
                DataPropertyName = "Nombre",
                HeaderText = "Acción Permiso",
                ReadOnly = true
            });

            dgvAcciones.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Estado",
                HeaderText = "Asignado"
            });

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

            dgvGruposPadre.DataSource = ControladoraGrupos.Instancia.ListarGruposActivos().ToList();
        }


        public void CargarCombobox()
        {
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.SelectedIndex = -1;
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            cmbFormulario.DataSource = null;
            cmbModulo.SelectedIndex = -1;

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]{3,50}$"))
                {
                    MessageBox.Show("Ingrese un nombre de grupo válido (entre 3 y 50 caracteres)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || !Regex.IsMatch(txtDescripcion.Text.Trim(), @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s.,:;]{3,150}$"))
                {
                    MessageBox.Show("Ingrese una descripción válida (entre 3 y 150 caracteres)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDescripcion.Focus();
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();

                List<int> idsAccionesFinales = listaAccionesGrupo.Select(a => a.AccionId).ToList();

                List<int> idsPadres = listaPadresGrupo.Select(g => g.GrupoId).ToList();

                ControladoraGrupos.Instancia.AgregarGrupo(nombre, descripcion, idsAccionesFinales, idsPadres);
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

                if (fila.DataBoundItem is Accion accionGrilla)
                {
                    bool yaEstaSeleccionada = listaAccionesGrupo.Any(a => a.AccionId == accionGrilla.AccionId);
                    fila.Cells["Estado"].Value = yaEstaSeleccionada;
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
            if (cmbModulo.SelectedValue is int idModulo)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DataSource = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(idModulo);
                cmbFormulario.DisplayMember = "Nombre";
                cmbFormulario.ValueMember = "FormularioId";
                cmbFormulario.SelectedIndex = -1;

                accionesActuales = ControladoraAcciones.Instancia.ListarAccionesPorModulo(idModulo).ToList();
                paginaActual = 1;
                MostrarPagina();
            }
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
                if (dgvAcciones.Rows[e.RowIndex].DataBoundItem is Accion accionModificada)
                {
                    bool estaTildado = Convert.ToBoolean(dgvAcciones.Rows[e.RowIndex].Cells["Estado"].Value);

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
                if (dgvGruposPadre.Rows[e.RowIndex].DataBoundItem is Grupo grupoSeleccionadoGrilla)
                {
                    bool estaTildado = Convert.ToBoolean(dgvGruposPadre.Rows[e.RowIndex].Cells["EstadoPadre"].Value);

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

        private void MostrarPagina()
        {
            int totalRegistros = accionesActuales.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / tamañoPagina);
            if (totalPaginas == 0) totalPaginas = 1;

            if (paginaActual > totalPaginas) paginaActual = totalPaginas;
            if (paginaActual < 1) paginaActual = 1;

            var pagina = accionesActuales
                .Skip((paginaActual - 1) * tamañoPagina)
                .Take(tamañoPagina)
                .ToList();

            dgvAcciones.DataSource = null;
            dgvAcciones.DataSource = pagina;

            MarcarAccionesSeleccionadasEnGrilla();

            lblPaginacion.Text = $"Página {paginaActual} / {totalPaginas}";
            btnAnterior.Enabled = paginaActual > 1;
            btnSiguiente.Enabled = paginaActual < totalPaginas;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            int totalPaginas = (int)Math.Ceiling((double)accionesActuales.Count / tamañoPagina);
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                MostrarPagina();
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                MostrarPagina();
            }
        }

        private void cmbFormulario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFormulario.SelectedValue is int idFormulario)
            {
                accionesActuales = ControladoraAcciones.Instancia.ListarAccionesPorFormulario(idFormulario).ToList();
                paginaActual = 1;
                MostrarPagina();
            }
        }

        private void dgvAcciones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvAcciones.Rows[e.RowIndex].DataBoundItem is Accion accion)
            {
                if (dgvAcciones.Columns[e.ColumnIndex].Name == "Modulo")
                {
                    e.Value = accion.Formulario?.Modulo?.Nombre;
                    e.FormattingApplied = true;
                }
                else if (dgvAcciones.Columns[e.ColumnIndex].Name == "Formulario")
                {
                    e.Value = accion.Formulario?.Nombre;
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
