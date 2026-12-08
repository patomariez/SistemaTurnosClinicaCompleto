using Controladora;
using Entidades.Core;
using Microsoft.IdentityModel.Tokens;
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
        private Turno turnoAReprogramar;
        public DateOnly? fechaSeleccionada;
        public TimeOnly? horaSeleccionada;

        public FormReprogramarTurno(Turno turnoSeleccionado)
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
            turnoAReprogramar = turnoSeleccionado;
        }

        private void FormReprogramarTurno_Load(object sender, EventArgs e)
        {
            dtpFecha.MinDate = DateTime.Today;

            lblFechaHoraActual.Text = $"{turnoAReprogramar.Fecha:dd/MM/yyyy} — {turnoAReprogramar.Hora:HH:mm} hs";
            lblProfesionalActual.Text = $"Dr/a. {turnoAReprogramar.Medico.Usuario.Apellido}, {turnoAReprogramar.Medico.Usuario.Nombre} - {turnoAReprogramar.Especialidad.Nombre}";

            fechaSeleccionada = DateOnly.FromDateTime(dtpFecha.Value);
            CargarHoras(false);
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            horaSeleccionada = null;
            fechaSeleccionada = DateOnly.FromDateTime(dtpFecha.Value);
            CargarHoras(true);
        }

        public void CargarHoras(bool mostrarAviso)
        {
            dgvHoras.AutoGenerateColumns = false;
            dgvHoras.Columns.Clear();

            dgvHoras.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hora",
                HeaderText = "Horario Disponible",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            List<TimeOnly> horariosDisponibles = ControladoraTurnos.Instancia.ObtenerHorariosDisponibles(turnoAReprogramar.MedicoId, fechaSeleccionada.Value);

            if (!horariosDisponibles.Any())
            {
                if (mostrarAviso)
                {
                    MessageBox.Show("El médico no tiene turnos disponibles ese día", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvHoras.Rows.Clear();
                return;
            }

            dgvHoras.Rows.Clear();
            foreach (var hora in horariosDisponibles)
            {
                int ind = dgvHoras.Rows.Add(hora.ToString("HH:mm"));
                dgvHoras.Rows[ind].Tag = hora;
            }

            dgvHoras.ClearSelection();
        }

        private void dgvHoras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoras.Rows[e.RowIndex].Tag is TimeOnly hora)
            {
                horaSeleccionada = hora;
            }
        }

        private async void btnConfirmarReprogramacion_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnConfirmarReprogramacion.Enabled = false;

                if (horaSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar una hora de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ControladoraTurnos.Instancia.ReprogramarTurno(turnoAReprogramar.TurnoId, fechaSeleccionada.Value, horaSeleccionada.Value);
                MessageBox.Show($"Turno reprogramado exitosamente para el {fechaSeleccionada.Value:dd/MM/yyyy} a las {horaSeleccionada.Value:HH:mm}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnConfirmarReprogramacion.Enabled = true;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
