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
    public partial class FormModificarGrupos : Form
    {
        public Grupo grupoSeleccionado;

        public BindingList<Accion> listaAccionesGrupo = new BindingList<Accion>();

        private BindingList<Grupo> listaPadresSeleccionados = new BindingList<Grupo>();
        private bool ignorarEventosGrillaPadres = false;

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
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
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

            dgvGrupos.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Estado",
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvGrupos.DataSource = null;
            dgvGrupos.DataSource = ControladoraGrupos.Instancia.ListarGrupos();

            dgvAcciones.AutoGenerateColumns = false;
            dgvAcciones.Columns.Clear(); // Limpiamos si había algo antes

            // Columna para mostrar el nombre de la acción (Lectura)
            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreAccion", // Su DNI interno
                DataPropertyName = "Nombre", // Propiedad de tu clase Accion
                HeaderText = "Acción Permiso" // Lo que lee el usuario
            });

            // Columna CheckBox para tildar/destildar (La que usa el foreach)
            dgvAcciones.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Estado", // ¡EL DNI CLAVE PARA QUE NO EXPLOTE EL FOREACH!
                HeaderText = "Asignado"
            });

            lstGruposPadre.DisplayMember = "Nombre";
            lstGruposPadre.ValueMember = "GrupoId";
            lstGruposPadre.DataSource = listaPadresSeleccionados;

            // 2. Configuramos la grilla de selección de padres
            dgvGruposPadre.AutoGenerateColumns = false;
            dgvGruposPadre.Columns.Clear();

            dgvGruposPadre.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreGrupo",
                DataPropertyName = "Nombre",
                HeaderText = "Grupo Padre",
            });

            dgvGruposPadre.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Asignar",
                HeaderText = "Asignar"
            });

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = ControladoraEstadosGrupo.Instancia.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoGrupoId";

            lstAccionesGrupo.DataSource = listaAccionesGrupo;
            lstAccionesGrupo.DisplayMember = "Nombre";
            lstAccionesGrupo.ValueMember = "AccionId";

        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Accion> resultados = ControladoraAcciones.Instancia.ListarAcciones();

            if (cmbModulo.SelectedIndex >= 0)
            {
                Modulo filtroModulo = (Modulo)cmbModulo.SelectedItem;

                var formulariosModulo = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(filtroModulo.ModuloId);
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

            MarcarAccionesDelGrupoEnGrilla();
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

                if (cmbEstado.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un estado para el grupo", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbEstado.Focus();
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                List<int> idsAccionesFinales = listaAccionesGrupo.Select(a => a.AccionId).ToList();
                List<int> idsPadresFinales = listaPadresSeleccionados.Select(p => p.GrupoId).ToList();

                ControladoraGrupos.Instancia.ModificarGrupo(grupoSeleccionado.GrupoId, nombre, descripcion, idEstado, idsAccionesFinales, idsPadresFinales);
                MessageBox.Show("Grupo modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtDescripcion.Clear();
                cmbEstado.SelectedIndex = -1;
                listaAccionesGrupo.Clear();
                listaPadresSeleccionados.Clear();
                dgvAcciones.DataSource = null;
                dgvGruposPadre.DataSource = null;
                grupoSeleccionado = null;

                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarcarAccionesDelGrupoEnGrilla()
        {
            if (grupoSeleccionado == null || grupoSeleccionado.Acciones == null) return;

            foreach (DataGridViewRow fila in dgvAcciones.Rows)
            {
                // Si es la fila en blanco del final, pasamos a la siguiente iteración
                if (fila.IsNewRow) continue;

                Accion accionGrilla = (Accion)fila.DataBoundItem;

                // Por las dudas, doble validación
                if (accionGrilla != null)
                {
                    bool yaLaTiene = grupoSeleccionado.Acciones.Any(a => a.AccionId == accionGrilla.AccionId);
                    fila.Cells["Estado"].Value = yaLaTiene;
                }
            }
        }

        private void MarcarPadresEnGrilla()
        {
            ignorarEventosGrillaPadres = true;

            foreach (DataGridViewRow fila in dgvGruposPadre.Rows)
            {
                if (fila.IsNewRow) continue;

                Grupo grupoEnGrilla = (Grupo)fila.DataBoundItem;
                if (grupoEnGrilla != null)
                {
                    bool yaEsPadre = listaPadresSeleccionados.Any(p => p.GrupoId == grupoEnGrilla.GrupoId);
                    fila.Cells["Asignar"].Value = yaEsPadre;
                }
            }

            ignorarEventosGrillaPadres = false;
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
                cmbFormulario.DataSource = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(moduloSeleccionado.ModuloId);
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
                cmbEstado.SelectedValue = grupoSeleccionado.EstadoGrupoId;

                listaAccionesGrupo.Clear();

                if (grupoSeleccionado != null && grupoSeleccionado.Acciones != null)
                {
                    foreach (var accion in grupoSeleccionado.Acciones)
                    {
                        listaAccionesGrupo.Add(accion);
                    }
                }

                var todosLosGrupos = ControladoraGrupos.Instancia.ListarGrupos();

                List<int> idsProhibidos = ControladoraGrupos.Instancia.ObtenerIdHijosDeGrupo(grupoSeleccionado.GrupoId);
                idsProhibidos.Add(grupoSeleccionado.GrupoId);
                var posiblesPadres = todosLosGrupos.Where(g =>!idsProhibidos.Contains(g.GrupoId)).ToList();

                dgvGruposPadre.DataSource = null;
                dgvGruposPadre.DataSource = posiblesPadres;

                listaPadresSeleccionados.Clear();
                var padresActuales = ControladoraGrupos.Instancia.ObtenerPadresDeGrupo(grupoSeleccionado.GrupoId);

                foreach (var padre in padresActuales)
                {
                    listaPadresSeleccionados.Add(padre);
                }
                listaPadresSeleccionados.ResetBindings();

                MarcarPadresEnGrilla();

                MarcarAccionesDelGrupoEnGrilla();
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
            if (ignorarEventosGrillaPadres) return;

            if (e.RowIndex >= 0 && dgvGruposPadre.Columns[e.ColumnIndex].Name == "Asignar")
            {
                bool estaTildado = Convert.ToBoolean(dgvGruposPadre.Rows[e.RowIndex].Cells["Asignar"].Value);
                Grupo grupoModificado = (Grupo)dgvGruposPadre.Rows[e.RowIndex].DataBoundItem;

                if (estaTildado)
                {
                    if (!listaPadresSeleccionados.Any(p => p.GrupoId == grupoModificado.GrupoId))
                    {
                        listaPadresSeleccionados.Add(grupoModificado);
                    }
                }
                else
                {
                    var padreAEliminar = listaPadresSeleccionados.FirstOrDefault(p => p.GrupoId == grupoModificado.GrupoId);
                    if (padreAEliminar != null)
                    {
                        listaPadresSeleccionados.Remove(padreAEliminar);
                    }
                }
            }
        }
    }
}
