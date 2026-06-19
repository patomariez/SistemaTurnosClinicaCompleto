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
using Entidades.Seguridad;

namespace SistemaGestionTurnosClinica
{
    public partial class FormModificarUsuario : Form
    {
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraEstados controladoraEstados = new ControladoraEstados();
        public Usuario usuarioSeleccionado;

        public FormModificarUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarUsuario_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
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
                DataPropertyName = "Telefono",
                HeaderText = "Teléfono"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Mail",
                HeaderText = "Mail"
            });

            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descripcion",
                HeaderText = "Estado"
            });

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = controladoraUsuarios.ListarUsuarios();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (usuarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un usuario para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtApellido.Text) || string.IsNullOrEmpty(txtMail.Text) || string.IsNullOrEmpty(txtTelefono.Text) || string.IsNullOrEmpty(txtUsuario.Text))
                    {
                        MessageBox.Show("Recuerde completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var usuarioRepetido = controladoraUsuarios.ListarUsuarios().Any(u => u.NombreUsuario == txtUsuario.Text && u.UsuarioId != usuarioSeleccionado.UsuarioId);
                    var mailRepetido = controladoraUsuarios.ListarUsuarios().Any(u => u.Mail == txtMail.Text && u.UsuarioId != usuarioSeleccionado.UsuarioId);

                    if (usuarioRepetido)
                    {
                        MessageBox.Show("Ya existe un usuario con ese usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else if (mailRepetido)
                    {
                        MessageBox.Show("Ya existe un usuario con ese mail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string usuario = txtUsuario.Text;
                    string nombre = txtNombre.Text;
                    string apellido = txtApellido.Text;
                    string mail = txtMail.Text;
                    int telefono = int.Parse(txtTelefono.Text);
                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    controladoraUsuarios.ModificarUsuario(usuarioSeleccionado.UsuarioId, usuario, nombre, apellido, mail, telefono, idEstado);
                    MessageBox.Show("Usuario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtUsuario.Clear();
                    txtTelefono.Clear();
                    txtNombre.Clear();
                    txtApellido.Clear();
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

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                usuarioSeleccionado = (Usuario)dgvUsuarios.Rows[e.RowIndex].DataBoundItem;

                txtNombre.Text = usuarioSeleccionado.Nombre;
                txtApellido.Text = usuarioSeleccionado.Apellido;
                txtMail.Text = usuarioSeleccionado.Mail;
                txtTelefono.Text = usuarioSeleccionado.Telefono.ToString();
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoId;
            }
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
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

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();
        }


    }
}
