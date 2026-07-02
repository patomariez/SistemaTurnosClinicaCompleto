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
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraEstadosUsuario controladoraEstados = new ControladoraEstadosUsuario();
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();
        public Usuario usuarioSeleccionado;

        public FormGestionarGruposUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarGruposUsuario_Load(object sender, EventArgs e)
        {
            CargarComboboxyCheckedListBox();
            RefrescarGrilla();
        }

        public void CargarComboboxyCheckedListBox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
            cmbEstado.SelectedIndex = -1;

            clbGrupos.DataSource = null;
            clbGrupos.DataSource = controladoraGrupos.ListarGrupos();
            clbGrupos.DisplayMember = "Nombre";
            clbGrupos.ValueMember = "GrupoId";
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
            dgvUsuarios.DataSource = null;
            var listaUsuarios = controladoraUsuarios.ListarUsuarios();

            dgvUsuarios.DataSource = listaUsuarios.Select(u => new
            {
                UsuarioId = u.UsuarioId,

                Usuario = u.NombreUsuario,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Estado = u.EstadoUsuario.Nombre

            }).ToList();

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

                controladoraUsuarios.GuardarGruposUsuario(usuarioSeleccionado.UsuarioId, idsGruposSeleccionados);

                MessageBox.Show("Grupos actualizados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                resultados = resultados.Where(u => u.EstadoUsuarioId == filtroEstado);
            }

            var resultadosAplanados = resultados.Select(u => new
            {
                UsuarioId = u.UsuarioId,

                Usuario = u.NombreUsuario,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Telefono = u.Telefono,
                Mail = u.Mail,

                Estado = u.EstadoUsuario.Nombre
            }).ToList();

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultadosAplanados;

        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvUsuarios.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.UsuarioId;
                usuarioSeleccionado = controladoraUsuarios.BuscarUsuarioPorId(idSeleccionado);

                txtNombre.Text = usuarioSeleccionado.Nombre;
                txtApellido.Text = usuarioSeleccionado.Apellido;
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoUsuarioId;

                MarcarGruposDelUsuario();
            }
        }
    }
}
