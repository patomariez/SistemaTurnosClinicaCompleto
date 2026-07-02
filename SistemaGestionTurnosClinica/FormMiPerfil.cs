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
    public partial class FormMiPerfil : Form
    {
        public ControladoraEstadosUsuario controladoraEstados = new ControladoraEstadosUsuario();
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public Usuario usuario;

        public FormMiPerfil()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormMiPerfil_Load(object sender, EventArgs e)
        {
            usuario = Sesion.Instancia.UsuarioLogueado;

            txtUsuario.Text = usuario.NombreUsuario;
            txtNombre.Text = usuario.Nombre;
            txtApellido.Text = usuario.Apellido;
            txtEmail.Text = usuario.Mail;
            txtTelefono.Text = usuario.Telefono.ToString();

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstados();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoId";
            cmbEstado.SelectedValue = usuario.EstadoUsuarioId;

            CargarGrupos();
            CargarAcciones();
        }

        private void CargarGrupos()
        {
            cbAdministrador.Enabled = false;
            cbMedico.Enabled = false;
            cbPaciente.Enabled = false;
            cbRecepcionista.Enabled = false;

            cbPaciente.Checked = usuario.Grupos.Any(g => g.Nombre == "Paciente");
            cbMedico.Checked = usuario.Grupos.Any(g => g.Nombre == "Medico");
            cbRecepcionista.Checked = usuario.Grupos.Any(g => g.Nombre == "Recepcionista");
            cbAdministrador.Checked = usuario.Grupos.Any(g => g.Nombre == "Administrador");
        }

        private void CargarAcciones()
        {
            treeViewAcciones.Nodes.Clear();

            TreeNode nodoRaiz = new TreeNode("Mis Permisos Asignados");

            var acciones = usuario.Permisos
                .OfType<Accion>()
                .Union(
                    usuario.Permisos.OfType<Grupo>()
                    .SelectMany(g => g.Hijos.OfType<Accion>())
                )
                .Select(a => a.Nombre)
                .Distinct()
                .ToList();

            foreach (string accion in acciones)
            {
                nodoRaiz.Nodes.Add(new TreeNode(accion));
            }

            treeViewAcciones.Nodes.Add(nodoRaiz);
            treeViewAcciones.ExpandAll();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Recuerde completar todos los campos obligatorios.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string usuarioUsuario = txtUsuario.Text;
                string nombreUsuario = txtNombre.Text;
                string apellidoUsuario = txtApellido.Text;
                string emailUsuario = txtEmail.Text;
                int telefono = Convert.ToInt32(txtTelefono.Text);
                int estadoId = (int)cmbEstado.SelectedValue;

                controladoraUsuarios.ModificarUsuario(usuario.UsuarioId, usuarioUsuario, nombreUsuario, apellidoUsuario, emailUsuario, telefono, estadoId);

                usuario.NombreUsuario = txtUsuario.Text;
                usuario.Nombre = txtNombre.Text;
                usuario.Apellido = txtApellido.Text;
                usuario.Mail = txtEmail.Text;
                usuario.Telefono = Convert.ToInt32(txtTelefono.Text);

                MessageBox.Show("Tus datos personales fueron actualizados con éxito", "Perfil Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
