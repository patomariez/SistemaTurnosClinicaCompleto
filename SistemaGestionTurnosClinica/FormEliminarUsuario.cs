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
    public partial class FormEliminarUsuario : Form
    {
        public Usuario usuarioSeleccionado;

        public FormEliminarUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarUsuario_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            RefrescarGrilla();
        }

        private void CargarCombobox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoUsuarioId";
            cmbEstado.DataSource = ControladoraEstadosUsuario.Instancia.ListarEstados();
            cmbEstado.SelectedIndex = -1;
        }

        private void RefrescarGrilla()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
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
            dgvUsuarios.DataSource = ControladoraUsuarios.Instancia.ListarUsuarios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (usuarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un usuario para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuarioSeleccionado.UsuarioId);
                string nombreMostrar = persona != null ? persona.NombreCompleto : usuarioSeleccionado.NombreUsuario;

                DialogResult respuesta = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar el usuario {nombreMostrar}?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    ControladoraUsuarios.Instancia.EliminarUsuario(usuarioSeleccionado.UsuarioId);
                    MessageBox.Show("Usuario eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtUsuario.Clear();
                    txtTelefono.Clear();
                    txtMail.Clear();
                    cmbEstado.SelectedIndex = -1;
                    usuarioSeleccionado = null;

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

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Usuario> resultados = ControladoraUsuarios.Instancia.ListarUsuarios();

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

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(u =>
                {
                    var p = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(u.UsuarioId);
                    return p != null && !string.IsNullOrWhiteSpace(p.Mail) && p.Mail.ToLower().Contains(filtroMail);
                });
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(u =>
                {
                    var p = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(u.UsuarioId);
                    return p != null && p.Telefono.ToString().Contains(filtroTelefono);
                });
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(u => u.EstadoUsuarioId == filtroEstado);
            }

            usuarioSeleccionado = null;
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
            txtUsuario.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtMail.Clear();
            txtTelefono.Clear();
            cmbEstado.SelectedIndex = -1;

            usuarioSeleccionado = null;
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario usuario)
            {
                usuarioSeleccionado = usuario;

                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoUsuarioId;

                var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuarioSeleccionado.UsuarioId);
                if (persona != null)
                {
                    txtNombre.Text = persona.Nombre;
                    txtApellido.Text = persona.Apellido;
                    txtMail.Text = persona.Mail ?? "";
                    txtTelefono.Text = persona.Telefono.ToString();
                }
                else
                {
                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtMail.Clear();
                    txtTelefono.Clear();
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
