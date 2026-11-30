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
    public partial class FormModificarUsuario : Form
    {
        public Usuario usuarioSeleccionado;

        public FormModificarUsuario()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarUsuario_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            RefrescarGrilla();
        }

        private void CargarCombobox()
        {
            cmbEstado.DataSource = null;
            cmbEstado.DataSource = ControladoraEstadosUsuario.Instancia.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoUsuarioId";
            cmbEstado.SelectedIndex = -1;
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
                DataPropertyName = "EstadoUsuario",
                HeaderText = "Estado"
            });

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = ControladoraUsuarios.Instancia.ListarUsuarios();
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
                    if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                    {
                        MessageBox.Show("El nombre es obligatorio y no puede contener números ni símbolos (* / - +)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombre.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtApellido.Text) || !Regex.IsMatch(txtApellido.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                    {
                        MessageBox.Show("El apellido es obligatorio y no puede contener números ni símbolos (* / - +)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtApellido.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtUsuario.Text) || !Regex.IsMatch(txtUsuario.Text.Trim(), @"^[a-zA-Z0-9._]{4,20}$"))
                    {
                        MessageBox.Show("El nombre de usuario debe tener entre 4 y 20 caracteres y contener solo letras, números, puntos o guiones bajos", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtUsuario.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtTelefono.Text) || !Regex.IsMatch(txtTelefono.Text.Trim(), @"^\d{8,13}$"))
                    {
                        MessageBox.Show("Ingrese un número de teléfono válido (solo números, entre 8 y 13 dígitos, sin guiones ni símbolos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTelefono.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtMail.Text) || !Regex.IsMatch(txtMail.Text.Trim(), @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                    {
                        MessageBox.Show("Ingrese un correo electrónico válido (usuario@dominio.ext) y sin símbolos extraños", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMail.Focus();
                        return;
                    }

                    int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                    bool esAutoInactivacion = (Sesion.Instancia.UsuarioLogueado != null && usuarioSeleccionado.UsuarioId == Sesion.Instancia.UsuarioLogueado.UsuarioId && idEstado == 2);

                    if (esAutoInactivacion)
                    {
                        DialogResult respuesta = MessageBox.Show(
                            "Está a punto de cambiar su propio usuario a estado Inválido\n\n" +
                            "Si continúa, su sesión se cerrará inmediatamente y no podrá volver a ingresar hasta que otro administrador lo reactive\n\n" +
                            "¿Desea continuar de todas formas?",
                            "Advertencia de Auto-inactivación",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (respuesta == DialogResult.No)
                        {
                            return;
                        }
                    }

                    string usuario = txtUsuario.Text;
                    string nombre = txtNombre.Text;
                    string apellido = txtApellido.Text;
                    string mail = txtMail.Text;
                    long telefono = long.Parse(txtTelefono.Text);

                    ControladoraUsuarios.Instancia.ModificarUsuario(usuarioSeleccionado.UsuarioId, usuario, nombre, apellido, mail, telefono, idEstado);
                    MessageBox.Show("Usuario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (esAutoInactivacion)
                    {
                        ControladoraUsuarios.Instancia.CerrarSesion();
                        Application.Restart();
                        return;
                    }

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
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario usuario)
            {
                usuarioSeleccionado = usuario;

                txtNombre.Text = usuarioSeleccionado.Nombre;
                txtApellido.Text = usuarioSeleccionado.Apellido;
                txtMail.Text = usuarioSeleccionado.Mail;
                txtTelefono.Text = usuarioSeleccionado.Telefono.ToString();
                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoUsuarioId;
            }
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
            txtNombre.Clear();
            txtApellido.Clear();
            txtMail.Clear();
            txtTelefono.Clear();
            txtUsuario.Clear();
            cmbEstado.SelectedIndex = -1;

            usuarioSeleccionado = null;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Usuario> resultados = ControladoraUsuarios.Instancia.ListarUsuarios();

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
                resultados = resultados.Where(u => u.EstadoUsuarioId == filtroEstado);
            }

            usuarioSeleccionado = null;
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultados.ToList();
        }

        private void dgvUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario usuario && dgvUsuarios.Columns[e.ColumnIndex].Name == "Estado")
            {
                e.Value = usuario.EstadoUsuario.Nombre;
                e.FormattingApplied = true;
            }
        }
    }
}
