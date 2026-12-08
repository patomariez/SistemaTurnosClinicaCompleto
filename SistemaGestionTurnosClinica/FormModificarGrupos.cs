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

        private bool ignorarEventosGrilla = false;
        private bool ignorarEventosGrillaPadres = false;

        private List<Accion> accionesActuales = new List<Accion>();
        private int paginaActual = 1;
        private const int tamañoPagina = 8;

        public FormModificarGrupos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarGrupos_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarCombobox();

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        public void CargarCombobox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.SelectedIndex = -1;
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
                Name = "NombreGrupo",
                DataPropertyName = "Nombre",
                HeaderText = "Grupo Padre",
                ReadOnly = true
            });

            dgvGruposPadre.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "EstadoPadre",
                HeaderText = "Asignar como Padre"
            });

            lstGruposPadre.DisplayMember = "Nombre";
            lstGruposPadre.ValueMember = "GrupoId";
            lstGruposPadre.DataSource = listaPadresSeleccionados;

            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoGrupoId";
            cmbEstado.DataSource = ControladoraEstadosGrupo.Instancia.ListarEstados();
            cmbEstado.SelectedIndex = -1;
        }

        private void MostrarPagina()
        {
            int totalRegistros = accionesActuales.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / tamañoPagina);
            if (totalPaginas == 0)
            {
                totalPaginas = 1;
            }

            if (paginaActual > totalPaginas)
            {
                paginaActual = totalPaginas;
            }

            if (paginaActual < 1)
            {
                paginaActual = 1;
            }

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

        private void MarcarAccionesSeleccionadasEnGrilla()
        {
            ignorarEventosGrilla = true;

            foreach (DataGridViewRow fila in dgvAcciones.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }

                Accion accionGrilla = (Accion)fila.DataBoundItem;
                if (accionGrilla != null)
                {
                    bool yaEstaSeleccionada = listaAccionesGrupo.Any(a => a.AccionId == accionGrilla.AccionId);
                    fila.Cells["Estado"].Value = yaEstaSeleccionada;
                }
            }

            ignorarEventosGrilla = false;
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            cmbFormulario.DataSource = null;
            cmbModulo.SelectedIndex = -1;

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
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
                MessageBox.Show("Grupo modificado exitosamente. \n\n" +
                                "Si pertenece a este grupo (o a un subgrupo del mismo), cierre sesión y vuelva a ingresar para aplicar los cambios en su menú", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtDescripcion.Clear();
                cmbEstado.SelectedIndex = -1;
                listaAccionesGrupo.Clear();
                listaPadresSeleccionados.Clear();
                dgvAcciones.DataSource = null;
                dgvGruposPadre.DataSource = null;
                grupoSeleccionado = null;

                RefrescarGrilla();
                accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
                paginaActual = 1;
                MostrarPagina();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarcarPadresEnGrilla()
        {
            ignorarEventosGrillaPadres = true;

            foreach (DataGridViewRow fila in dgvGruposPadre.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }

                Grupo grupoEnGrilla = (Grupo)fila.DataBoundItem;
                if (grupoEnGrilla != null)
                {
                    bool yaEsPadre = listaPadresSeleccionados.Any(p => p.GrupoId == grupoEnGrilla.GrupoId);
                    fila.Cells["EstadoPadre"].Value = yaEsPadre;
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
            if (cmbModulo.SelectedValue is int idModulo)
            {
                cmbFormulario.DataSource = null;
                cmbFormulario.DisplayMember = "Nombre";
                cmbFormulario.ValueMember = "FormularioId";
                cmbFormulario.DataSource = ControladoraFormularios.Instancia.ListarFormulariosPorModulo(idModulo);
                cmbFormulario.SelectedIndex = -1;

                accionesActuales = ControladoraAcciones.Instancia.ListarAccionesPorModulo(idModulo).ToList();
                paginaActual = 1;
                MostrarPagina();
            }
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

                    listaAccionesGrupo.Clear();
                    if (grupoSeleccionado.Acciones != null)
                    {
                        foreach (var accion in grupoSeleccionado.Acciones)
                        {
                            listaAccionesGrupo.Add(accion);
                        }
                    }
                    listaAccionesGrupo.ResetBindings();

                    var todosLosGruposActivos = ControladoraGrupos.Instancia.ListarGruposActivos();
                    List<int> idsProhibidos = ControladoraGrupos.Instancia.ObtenerIdHijosDeGrupo(grupoSeleccionado.GrupoId);
                    idsProhibidos.Add(grupoSeleccionado.GrupoId);
                    var posiblesPadres = todosLosGruposActivos.Where(g => !idsProhibidos.Contains(g.GrupoId)).ToList();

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
                    MarcarAccionesSeleccionadasEnGrilla();
                }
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
                if (dgvAcciones.Rows[e.RowIndex].DataBoundItem is Accion accionSeleccionada)
                {
                    bool estaTildado = Convert.ToBoolean(dgvAcciones.Rows[e.RowIndex].Cells["Estado"].Value);

                    if (estaTildado)
                    {
                        if (!listaAccionesGrupo.Any(a => a.AccionId == accionSeleccionada.AccionId))
                        {
                            listaAccionesGrupo.Add(accionSeleccionada);
                        }
                    }
                    else
                    {
                        var accionAEliminar = listaAccionesGrupo.FirstOrDefault(a => a.AccionId == accionSeleccionada.AccionId);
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
            if (ignorarEventosGrillaPadres)
            {
                return;
            }

            if (e.RowIndex >= 0 && dgvGruposPadre.Columns[e.ColumnIndex].Name == "EstadoPadre")
            {
                if (dgvGruposPadre.Rows[e.RowIndex].DataBoundItem is Grupo grupoSeleccionado)
                {
                    bool estaTildado = Convert.ToBoolean(dgvGruposPadre.Rows[e.RowIndex].Cells["EstadoPadre"].Value);

                    if (estaTildado)
                    {
                        if (!listaPadresSeleccionados.Any(p => p.GrupoId == grupoSeleccionado.GrupoId))
                        {
                            listaPadresSeleccionados.Add(grupoSeleccionado);
                        }
                    }
                    else
                    {
                        var padreAEliminar = listaPadresSeleccionados.FirstOrDefault(p => p.GrupoId == grupoSeleccionado.GrupoId);
                        if (padreAEliminar != null)
                        {
                            listaPadresSeleccionados.Remove(padreAEliminar);
                        }
                    }
                }

            }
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
