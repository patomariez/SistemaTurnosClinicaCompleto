using Controladora;
using Entidades.Seguridad;
using SistemaGestionTurnosClinica;

namespace Vista
{
    public partial class FormIniciarSesion : Form
    {
        public FormIniciarSesion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnIniciarSesion.Enabled = false;

                string usuario = txtUsuario.Text;
                string contraseña = txtContraseña.Text;

                Usuario usuarioALoguear = ControladoraUsuarios.Instancia.IniciarSesion(usuario, contraseña);

                if (usuarioALoguear == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos. Por favor, intente nuevamente", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    FormPrincipal formPrincipal = new FormPrincipal();
                    formPrincipal.FormClosed += (s, args) => this.Close();
                    formPrincipal.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnIniciarSesion.Enabled = true;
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
