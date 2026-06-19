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
        public BindingList<Accion> listaAccionesGrupo = new BindingList<Accion>();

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
            dgvGrupos.DataSource = controladoraGrupos.ListarGrupos();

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

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";

            lstAccionesGrupo.DataSource = listaAccionesGrupo;
            lstAccionesGrupo.DisplayMember = "Nombre";
            lstAccionesGrupo.ValueMember = "AccionId";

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

                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || (cmbEstado.SelectedIndex == -1))
                {
                    MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var grupoRepetido = controladoraGrupos.ListarGrupos().Any(g => g.Nombre == txtNombre.Text && g.GrupoId != grupoSeleccionado.GrupoId);

                if (grupoRepetido)
                {
                    MessageBox.Show("Ya existe un grupo con ese nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;
                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                List<int> idsAccionesFinales = listaAccionesGrupo.Select(a => a.AccionId).ToList();

                controladoraGrupos.ModificarGrupo(grupoSeleccionado.GrupoId, nombre, descripcion, idEstado, idsAccionesFinales);
                MessageBox.Show("Grupo modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtDescripcion.Clear();
                cmbEstado.SelectedIndex = -1;
                dgvAcciones.DataSource = null;
                grupoSeleccionado = null;

                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                string mensajeError = "--- EL ERROR ---\n" + ex.Message;

                if (ex.InnerException != null)
                {
                    mensajeError += "\n\n--- INNER EXCEPTION ---\n" + ex.InnerException.Message;
                }

                // ESTA ES LA CLAVE: Nos va a decir el archivo y la línea exacta
                mensajeError += "\n\n--- LUGAR EXACTO DE LA EXPLOSIÓN ---\n" + ex.StackTrace;

                MessageBox.Show(mensajeError, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            /*catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/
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

                listaAccionesGrupo.Clear(); // Limpiamos el listbox del grupo anterior

                if (grupoSeleccionado != null && grupoSeleccionado.Acciones != null)
                {
                    foreach (var accion in grupoSeleccionado.Acciones)
                    {
                        listaAccionesGrupo.Add(accion);
                    }
                }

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
                    // Si lo destildó, lo buscamos en el ListBox y lo volamos
                    var accionAEliminar = listaAccionesGrupo.FirstOrDefault(a => a.AccionId == accionModificada.AccionId);
                    if (accionAEliminar != null)
                    {
                        listaAccionesGrupo.Remove(accionAEliminar);
                    }
                }
            }
        }
    }
}
