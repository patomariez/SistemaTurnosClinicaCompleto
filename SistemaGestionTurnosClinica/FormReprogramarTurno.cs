using Controladora;
using Entidades.Core;
using Microsoft.IdentityModel.Tokens;
using Modelo;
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
    public partial class FormReprogramarTurno : Form
    {
        public ControladoraHorariosAtencion controladoraHorariosAtencion = new ControladoraHorariosAtencion();
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();
        private Turno turnoAReprogramar;
        public DateOnly fechaSeleccionada;
        public TimeOnly horaSeleccionada;

        public FormReprogramarTurno(Turno turnoSeleccionado)
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
            turnoAReprogramar = turnoSeleccionado;
        }

        private void FormReprogramarTurno_Load(object sender, EventArgs e)
        {
            lblFechaActual.Text = turnoAReprogramar.Fecha.ToString();
            lblHoraActual.Text = turnoAReprogramar.Hora.ToString();
            fechaSeleccionada = DateOnly.FromDateTime(dtpFecha.Value);
            CargarHoras();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            fechaSeleccionada = (DateOnly.FromDateTime(dtpFecha.Value));
            CargarHoras();    
        }

        public void CargarHoras()
        {
            List<TimeOnly> horariosDisponibles = controladoraTurnos.ObtenerHorariosDisponibles(turnoAReprogramar.MedicoId, fechaSeleccionada);

            if (!horariosDisponibles.Any())
            {
                MessageBox.Show("El médico no tiene turnos disponibles ese día.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvHoras.DataSource = null;
                return;
            }

            dgvHoras.DataSource = null;
            dgvHoras.DataSource = horariosDisponibles.Select(h => new
            {
                Hora = h.ToString("HH:mm")
            }).ToList();
        }

        private void dgvHoras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvHoras.Rows[e.RowIndex].DataBoundItem;
                horaSeleccionada = TimeOnly.Parse(filaOculta.Hora);
            }
        }

        private void btnConfirmarReprogramacion_Click(object sender, EventArgs e)
        {
            try
            {
                if (horaSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una hora de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime fechaHoraTurno = turnoAReprogramar.Fecha.ToDateTime(turnoAReprogramar.Hora);

                TimeSpan tiempoRestante = fechaHoraTurno - DateTime.Now;

                if (tiempoRestante.TotalHours < 24)
                {
                    MessageBox.Show("Lo sentimos, los turnos solo se pueden cancelar o reprogramar con al menos 24 horas de anticipación",
                                    "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                controladoraTurnos.ReprogramarTurno(turnoAReprogramar.TurnoId, fechaSeleccionada, horaSeleccionada);

                MessageBox.Show($"Turno reprogramado exitosamente para el {fechaSeleccionada:dd/MM/yyyy} a las {horaSeleccionada:HH:mm}.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
