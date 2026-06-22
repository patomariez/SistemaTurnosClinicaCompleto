using Controladora;
using Entidades.Seguridad;

namespace SistemaGestionTurnosClinica
{
    public partial class FormGestionarHorarios : Form
    {
        public ControladoraHorariosAtencion controladoraHorarios = new ControladoraHorariosAtencion();
        int idMedico = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        public FormGestionarHorarios()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbDia.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde seleccionar el día", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string dia = cmbDia.Text;
                TimeOnly horaInicio = TimeOnly.FromDateTime(dtpHoraInicio.Value);
                TimeOnly horaFin = TimeOnly.FromDateTime(dtpHoraFin.Value);

                if (horaInicio >= horaFin)
                {
                    MessageBox.Show("La hora de inicio debe ser anterior a la hora de fin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var horarioRepetido = controladoraHorarios.ListarHorarios().Any(h => h.MedicoId == idMedico && h.Dia == dia && (horaInicio < h.HoraFin && horaFin > h.HoraInicio));

                if (horarioRepetido)
                {
                    MessageBox.Show("Ya tenés un horario en esa franja ese día", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                controladoraHorarios.AgregarHorario(idMedico, dia, horaInicio, horaFin);
                MessageBox.Show("Horario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                // Vamos a escarbar para sacar el error real de la base de datos
                string errorReal = ex.Message;

                if (ex.InnerException != null)
                {
                    errorReal = ex.InnerException.Message;
                }

                MessageBox.Show("El verdadero error de la base de datos es:\n\n" + errorReal, "Error Revelado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
