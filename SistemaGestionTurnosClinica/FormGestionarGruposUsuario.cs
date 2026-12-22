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
    public partial class FormGestionarGruposUsuario : Form
    {
        public Usuario usuarioSeleccionado;

        public FormGestionarGruposUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarGruposUsuario_Load(object sender, EventArgs e)
        {
            CargarCheckedListBox();
            RefrescarGrilla();
        }

        public void CargarCheckedListBox()
        {
            clbGrupos.DataSource = null;
            clbGrupos.DisplayMember = "Nombre";
            clbGrupos.ValueMember = "GrupoId";
            clbGrupos.DataSource = ControladoraGrupos.Instancia.ListarGruposActivos();
        }

        private void MarcarGruposDelUsuario()
        {
            for (int i = 0; i < clbGrupos.Items.Count; i++)
            {
                clbGrupos.SetItemChecked(i, false);
            }

            if (usuarioSeleccionado != null && usuarioSeleccionado.Grupos != null)
            {
                for (int i = 0; i < clbGrupos.Items.Count; i++)
                {
                    Grupo grupoEnLista = (Grupo)clbGrupos.Items[i];

                    bool asignado = usuarioSeleccionado.Grupos.Any(g => g.GrupoId == grupoEnLista.GrupoId);

                    if (asignado)
                    {
                        clbGrupos.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void RefrescarGrilla()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreUsuario",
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
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un usuario", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<int> idsGruposSeleccionados = new List<int>();

                foreach (var item in clbGrupos.CheckedItems)
                {
                    Grupo grupo = (Grupo)item;
                    idsGruposSeleccionados.Add(grupo.GrupoId);
                }

                bool seQuitaronGrupos = usuarioSeleccionado.Grupos.Any(g => !idsGruposSeleccionados.Contains(g.GrupoId));

                if (seQuitaronGrupos && ControladoraUsuarios.Instancia.UsuarioTieneTurnosActivos(usuarioSeleccionado.UsuarioId))
                {
                    DialogResult confirmacion = MessageBox.Show(
                        "Este usuario posee un perfil clínico con turnos pendientes o confirmados.\n\n" +
                        "Quitarle grupos restringirá su acceso a las pantallas del sistema, pero sus turnos seguirán vigentes en la agenda.\n\n" +
                        "¿Desea guardar los cambios de todas formas?", "Advertencia de Permisos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confirmacion == DialogResult.No)
                    {
                        return;
                    }
                }

                ControladoraUsuarios.Instancia.GuardarGruposUsuario(usuarioSeleccionado.UsuarioId, idsGruposSeleccionados);
                MessageBox.Show("Grupos actualizados correctamente.\n\n" +
                                "Si modificó sus grupos, cierre sesión y vuelva a ingresar para aplicar los cambios en su menú", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
            txtNombre.Clear();
            txtApellido.Clear();
            txtUsuario.Clear();

            usuarioSeleccionado = null;
            MarcarGruposDelUsuario();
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

                MarcarGruposDelUsuario();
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
