using Controladora;
using Entidades.Seguridad;

namespace SistemaGestionTurnosClinica
{
    public partial class FormGestionarHorarios : Form
    {
        int idMedico;

        public FormGestionarHorarios()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarHorarios_Load(object sender, EventArgs e)
        {
            var medico = ControladoraMedicos.Instancia.BuscarMedicoPorIdUsuario(Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (medico == null)
            {
                MessageBox.Show("No se encontró el perfil médico asociado al usuario logueado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            idMedico = medico.MedicoId;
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

                string dia = cmbDia.Text.Trim();
                TimeOnly horaInicio = new TimeOnly(dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute);
                TimeOnly horaFin = new TimeOnly(dtpHoraFin.Value.Hour, dtpHoraFin.Value.Minute);
                int duracionMinutos = (int)numDuracionTurno.Value;

                if (horaInicio >= horaFin)
                {
                    MessageBox.Show("La hora de inicio debe ser anterior a la hora de fin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double duracionFranja = (horaFin - horaInicio).TotalMinutes;

                if (duracionMinutos > duracionFranja)
                {
                    MessageBox.Show("La duración del turno no puede superar la duración de la franja horaria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if ((horaFin - horaInicio).TotalMinutes < duracionMinutos)
                {
                    MessageBox.Show("La franja horaria es demasiado corta para al menos un turno con esa duración", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ControladoraHorariosAtencion.Instancia.AgregarHorario(idMedico, dia, horaInicio, horaFin, duracionMinutos);
                MessageBox.Show("Horario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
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
    }
}
