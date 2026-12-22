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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (usuarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un usuario para modificar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDni.Text) || !Regex.IsMatch(txtDni.Text.Trim(), @"^\d{7,8}$"))
                {
                    MessageBox.Show("Ingrese un DNI válido (7 u 8 dígitos numéricos)", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDni.Focus();
                    return;
                }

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

                if (cmbEstado.SelectedIndex < 0)
                {
                    MessageBox.Show("Debe seleccionar un estado", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbEstado.Focus();
                    return;
                }

                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                string usuario = txtUsuario.Text.Trim();
                int dni = int.Parse(txtDni.Text.Trim());
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim();
                string mail = txtMail.Text.Trim();
                long telefono = long.Parse(txtTelefono.Text.Trim());

                ControladoraUsuarios.Instancia.ModificarUsuario(usuarioSeleccionado.UsuarioId, usuario, dni, nombre, apellido, mail, telefono, idEstado);
                MessageBox.Show("Usuario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtDni.Clear();
                txtUsuario.Clear();
                txtTelefono.Clear();
                txtNombre.Clear();
                txtApellido.Clear();
                txtMail.Clear();
                cmbEstado.SelectedIndex = -1;
                usuarioSeleccionado = null;

                RefrescarGrilla();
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

                txtUsuario.Text = usuarioSeleccionado.NombreUsuario;
                cmbEstado.SelectedValue = usuarioSeleccionado.EstadoUsuarioId;

                var persona = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(usuarioSeleccionado.UsuarioId);
                if (persona != null)
                {
                    txtDni.Text = persona.Dni != 0 ? persona.Dni.ToString() : "";
                    txtNombre.Text = persona.Nombre;
                    txtApellido.Text = persona.Apellido;
                    txtMail.Text = persona.Mail ?? "";
                    txtTelefono.Text = persona.Telefono?.ToString() ?? "";
                }
                else
                {
                    txtDni.Clear();
                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtMail.Clear();
                    txtTelefono.Clear();
                }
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
            txtDni.Clear();
            cmbEstado.SelectedIndex = -1;

            usuarioSeleccionado = null;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Usuario> resultados = ControladoraUsuarios.Instancia.ListarUsuarios();

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(u => u.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtDni.Text))
            {
                string filtroDni = txtDni.Text.Trim();
                resultados = resultados.Where(u =>
                {
                    var p = ControladoraPersonas.Instancia.BuscarPersonaPorUsuarioId(u.UsuarioId);
                    return p != null && p.Dni.ToString().Contains(filtroDni);
                });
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
