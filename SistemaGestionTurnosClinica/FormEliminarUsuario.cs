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
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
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
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
            cmbEstado.SelectedIndex = -1;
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
                Telefono = u.Telefono,
                Mail = u.Mail,

                Estado = u.Estado.Nombre
            }).ToList();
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

                else
                {
                    DialogResult respuesta = MessageBox.Show($"¿Está seguro de que desea eliminar el usuario {usuarioSeleccionado.Nombre}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        controladoraUsuarios.EliminarUsuario(usuarioSeleccionado.UsuarioId);
                        MessageBox.Show("Usuario eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtNombre.Clear();
                        txtApellido.Clear();
                        txtUsuario.Clear();
                        txtTelefono.Clear();
                        txtMail.Clear();
                        usuarioSeleccionado = null;
                        RefrescarGrilla();
                    }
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

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(u => u.Telefono.ToString().Contains(filtroTelefono));
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int filtroEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(u => u.EstadoId == filtroEstado);
            }

            var resultadosAplanados = resultados.Select(u => new
            {
                UsuarioId = u.UsuarioId,

                Usuario = u.NombreUsuario,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Telefono = u.Telefono,
                Mail = u.Mail,

                Estado = u.Estado.Nombre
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
                int idUsuario = filaOculta.UsuarioId;
                usuarioSeleccionado = controladoraUsuarios.BuscarUsuarioPorId(idUsuario);

                txtNombre.Text = usuarioSeleccionado.Nombre;
                txtApellido.Text = usuarioSeleccionado.Apellido;
                txtMail.Text = usuarioSeleccionado.Mail;
                txtTelefono.Text = usuarioSeleccionado.Telefono.ToString();
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoId;
            }
        }


    }
}
