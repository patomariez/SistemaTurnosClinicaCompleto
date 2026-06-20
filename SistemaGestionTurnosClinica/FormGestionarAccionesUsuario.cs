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
    public partial class FormGestionarAccionesUsuario : Form
    {
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraAcciones controladoraAcciones = new ControladoraAcciones();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public ControladoraModulos controladoraModulos = new ControladoraModulos();
        public ControladoraFormularios controladoraFormularios = new ControladoraFormularios();
        public Usuario usuarioSeleccionado;

        public BindingList<Accion> listaAccionesUsuario = new BindingList<Accion>();

        private bool ignorarEventosGrilla = false;

        public FormGestionarAccionesUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarAccionesUsuario_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarComboBox();
        }

        public void CargarComboBox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DataSource = controladoraModulos.ListarModulos();
            cmbModulo.DisplayMember = "Nombre";
        }

        public void RefrescarGrilla()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreUsuario",
                HeaderText = "Usuario"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Apellido",
                HeaderText = "Apellido"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Grupos",
                HeaderText = "Grupos"
            });

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = controladoraUsuarios.ListarUsuarios();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";

            lstAccionesAsignadas.DisplayMember = "Nombre";
            lstAccionesAsignadas.ValueMember = "AccionId";
            lstAccionesAsignadas.DataSource = listaAccionesUsuario;

            dgvAcciones.AutoGenerateColumns = false;
            dgvAcciones.Columns.Clear();

            dgvAcciones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreAccion",
                DataPropertyName = "Nombre",
                HeaderText = "Acción / Permiso",
                ReadOnly = true
            });

            dgvAcciones.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Estado",
                HeaderText = "Asignar"
            });
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Usuario> resultados = controladoraUsuarios.ListarUsuarios();

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim();
                resultados = resultados.Where(u => u.NombreUsuario.Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.Apellido.ToLower().Contains(filtroApellido));
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(u => u.EstadoId == filtroEstado);
            }

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un usuario de la lista principal", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Extraemos los IDs directamente desde el ListBox mágico
                List<int> idsAccionesFinales = listaAccionesUsuario.Select(a => a.AccionId).ToList();

                // Le mandamos todo a la controladora
                controladoraUsuarios.GuardarAccionesUsuario(usuarioSeleccionado.UsuarioId, idsAccionesFinales);

                MessageBox.Show("Acciones actualizadas correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refrescamos la grilla principal por si queremos ver los cambios
                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                usuarioSeleccionado = (Usuario)dgvUsuarios.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = usuarioSeleccionado.Nombre;
                txtApellido.Text = usuarioSeleccionado.Apellido;
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoId;

                listaAccionesUsuario.Clear();

                if (usuarioSeleccionado.Acciones != null)
                {
                    foreach (var accion in usuarioSeleccionado.Acciones)
                    {
                        listaAccionesUsuario.Add(accion);
                    }
                }

                MarcarAccionesEnGrilla();
                listaAccionesUsuario.ResetBindings();
            }
        }

        private void MarcarAccionesEnGrilla()
        {
            ignorarEventosGrilla = true; // Apagamos el motorcito para que no duplique

            foreach (DataGridViewRow fila in dgvAcciones.Rows)
            {
                if (fila.IsNewRow) continue;

                Accion accionGrilla = (Accion)fila.DataBoundItem;
                if (accionGrilla != null)
                {
                    // Si la acción de la grilla existe en nuestra lista mágica, la tildamos
                    bool yaEstaSeleccionada = listaAccionesUsuario.Any(a => a.AccionId == accionGrilla.AccionId);
                    fila.Cells["Estado"].Value = yaEstaSeleccionada;
                }
            }

            ignorarEventosGrilla = false; // Prendemos el motorcito de nuevo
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
                    if (!listaAccionesUsuario.Any(a => a.AccionId == accionModificada.AccionId))
                    {
                        listaAccionesUsuario.Add(accionModificada);
                    }
                }
                else
                {
                    var accionAEliminar = listaAccionesUsuario.FirstOrDefault(a => a.AccionId == accionModificada.AccionId);
                    if (accionAEliminar != null)
                    {
                        listaAccionesUsuario.Remove(accionAEliminar);
                    }
                }
            }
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
            

        private void cmbFormulario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFormulario.SelectedItem is Formulario formularioSeleccionado)
            {
                dgvAcciones.DataSource = null;
                dgvAcciones.DataSource = controladoraAcciones.ListarAccionesPorFormulario(formularioSeleccionado.FormularioId);

                MarcarAccionesEnGrilla();
            }
        }
    }
}