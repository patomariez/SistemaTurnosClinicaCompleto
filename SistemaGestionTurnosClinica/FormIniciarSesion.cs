using Controladora;
using Entidades.Seguridad;
using SistemaGestionTurnosClinica;

namespace Vista
{
    public partial class FormIniciarSesion : Form
    {
        public ControladoraUsuarios controladoraUsuarios = new ControladoraUsuarios();
        public ControladoraGrupos controladoraGrupos = new ControladoraGrupos();

        public FormIniciarSesion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            Usuario usuarioALoguear = controladoraUsuarios.IniciarSesion(usuario, contraseña);

            if (usuarioALoguear == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Por favor, intente nuevamente", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                Sesion.Instancia.IniciarSesion(usuarioALoguear);

                FormPrincipal formPrincipal = new FormPrincipal();
                formPrincipal.FormClosed += (s, args) => this.Close();
                formPrincipal.Show();
                this.Hide();
            }
        }

        private void btnRegistrarme_Click(object sender, EventArgs e)
        {
            Form formRegistro = new FormAgregarUsuario();
            formRegistro.ShowDialog();
        }

        private void btnOlvideMiContraseña_Click(object sender, EventArgs e)
        {
            Form formOlvideContraseña = new FormOlvideContraseña();
            formOlvideContraseña.ShowDialog();
        }
    }
}
