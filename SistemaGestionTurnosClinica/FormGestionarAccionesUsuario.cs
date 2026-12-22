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
        public Usuario usuarioSeleccionado;
        public BindingList<Accion> listaAccionesUsuario = new BindingList<Accion>();
        private bool ignorarEventosGrilla = false;
        private List<Accion> accionesActuales = new List<Accion>();
        private int paginaActual = 1;
        private const int tamañoPagina = 8;

        public FormGestionarAccionesUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarAccionesUsuario_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
            CargarComboBox();

            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
        }

        public void CargarComboBox()
        {
            cmbModulo.DataSource = null;
            cmbModulo.DisplayMember = "Nombre";
            cmbModulo.ValueMember = "ModuloId";
            cmbModulo.DataSource = ControladoraModulos.Instancia.ListarModulos();
            cmbModulo.SelectedIndex = -1;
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
                Name = "Nombre",
                HeaderText = "Nombre"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado"
            });

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = ControladoraUsuarios.Instancia.ListarUsuariosActivos();

            lstAccionesAsignadas.DisplayMember = "Nombre";
            lstAccionesAsignadas.ValueMember = "AccionId";
            lstAccionesAsignadas.DataSource = listaAccionesUsuario;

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
            IEnumerable<Usuario> resultados = ControladoraUsuarios.Instancia.ListarUsuariosActivos();

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(u =>
                {
                    var p = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(u.UsuarioId);
                    return p != null && p.Nombre.ToLower().Contains(filtroNombre);
                });
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(u =>
                {
                    var p = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(u.UsuarioId);
                    return p != null && p.Apellido.ToLower().Contains(filtroApellido);
                });
            }

            usuarioSeleccionado = null;
            listaAccionesUsuario.Clear();
            MarcarAccionesEnGrilla();

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
            txtUsuario.Clear();
            txtNombre.Clear();
            txtApellido.Clear();

            usuarioSeleccionado = null;
            listaAccionesUsuario.Clear();
            MarcarAccionesEnGrilla();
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
                List<int> idsAccionesFinales = listaAccionesUsuario.Select(a => a.AccionId).ToList();
                ControladoraUsuarios.Instancia.GuardarAccionesUsuario(usuarioSeleccionado.UsuarioId, idsAccionesFinales);

                MessageBox.Show("Acciones actualizadas correctamente. \n\n" +
                                "Si modificó sus acciones, cierre sesión y vuelva a ingresar para aplicar los cambios en su menú", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario usuario)
            {
                usuarioSeleccionado = usuario;

                var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuarioSeleccionado.UsuarioId);
                txtNombre.Text = persona?.Nombre ?? "";
                txtApellido.Text = persona?.Apellido ?? "";
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;

                listaAccionesUsuario.Clear();

                if (usuarioSeleccionado.Acciones != null)
                {
                    foreach (var accion in usuarioSeleccionado.Acciones)
                    {
                        listaAccionesUsuario.Add(accion);
                    }
                }

                MarcarAccionesEnGrilla();

                accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
                paginaActual = 1;
                MostrarPagina();
                listaAccionesUsuario.ResetBindings();
            }
        }

        private void MarcarAccionesEnGrilla()
        {
            ignorarEventosGrilla = true; // Apagamos el motorcito para que no duplique

            foreach (DataGridViewRow fila in dgvAcciones.Rows)
            {
                if (fila.IsNewRow) continue;

                if (fila.DataBoundItem is Accion accionGrilla)
                {
                    if (accionGrilla != null)
                    {
                        // Si la acción de la grilla está en la lista, la tildamos
                        bool yaEstaSeleccionada = listaAccionesUsuario.Any(a => a.AccionId == accionGrilla.AccionId);
                        fila.Cells["Estado"].Value = yaEstaSeleccionada;
                    }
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


        private void cmbFormulario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFormulario.SelectedValue is int idFormulario)
            {
                accionesActuales = ControladoraAcciones.Instancia.ListarAccionesPorFormulario(idFormulario).ToList();
                paginaActual = 1;
                MostrarPagina();
            }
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

            MarcarAccionesEnGrilla();

            lblPaginacion.Text = $"Página {paginaActual} / {totalPaginas}";
            btnAnterior.Enabled = paginaActual > 1;
            btnSiguiente.Enabled = paginaActual < totalPaginas;
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                MostrarPagina();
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

        private void btnTodosAcciones_Click(object sender, EventArgs e)
        {
            cmbFormulario.DataSource = null;
            cmbModulo.SelectedIndex = -1;
            accionesActuales = ControladoraAcciones.Instancia.ListarAcciones().ToList();
            paginaActual = 1;
            MostrarPagina();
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

        private void dgvUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario usuario)
            {
                switch (dgvUsuarios.Columns[e.ColumnIndex].Name)
                {
                    case "Nombre":
                        e.Value = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuario.UsuarioId)?.Nombre ?? "";
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuario.UsuarioId)?.Apellido ?? "";
                        e.FormattingApplied = true;
                        break;
                    case "Estado":
                        e.Value = usuario.EstadoUsuario?.Nombre ?? "";
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}