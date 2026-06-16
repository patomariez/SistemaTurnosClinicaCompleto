using Controladora;
using Entidades.Core;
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
    public partial class FormModificarHorarioAtencion : Form
    {
        public ControladoraHorariosAtencion controladoraHorarios = new ControladoraHorariosAtencion();
        int idMedico = Sesion.Instancia.UsuarioLogueado.UsuarioId;
        public HorarioAtencion horarioSeleccionado;

        public FormModificarHorarioAtencion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarHorarioAtencion_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            var misHorarios = controladoraHorarios.ListarHorarios().Where(h => h.MedicoId == idMedico).ToList();

            dgvHorariosAtencion.DataSource = misHorarios.Select(h => new
            {
                HorarioId = h.HorarioAtencionId,
                Dia = h.Dia,
                Inicio = h.HoraInicio.ToString("HH:mm"),
                Fin = h.HoraFin.ToString("HH:mm")
            }).ToList();

            if (dgvHorariosAtencion.Columns["HorarioId"] != null)
                dgvHorariosAtencion.Columns["HorarioId"].Visible = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (horarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario de la lista para modificar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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

                var horarioRepetido = controladoraHorarios.ListarHorarios().Any(h =>
                    h.MedicoId == idMedico &&
                    h.Dia == dia &&
                    h.HorarioAtencionId != horarioSeleccionado.HorarioAtencionId && (horaInicio < h.HoraFin && horaFin > h.HoraInicio)
                );

                if (horarioRepetido)
                {
                    MessageBox.Show("Esta modificación se superpone con otro horario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                controladoraHorarios.ModificarHorario(horarioSeleccionado.HorarioAtencionId, dia, horaInicio, horaFin);
                MessageBox.Show("Horario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarGrilla();
                horarioSeleccionado = null;
                cmbDia.SelectedIndex = -1;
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

        private void dgvHorariosAtencion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvHorariosAtencion.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.HorarioId;

                horarioSeleccionado = controladoraHorarios.BuscarHorarioPorId(idSeleccionado);

                if (horarioSeleccionado != null)
                {
                    cmbDia.Text = horarioSeleccionado.Dia;

                    DateTime fechaBase = DateTime.Today;
                    dtpHoraInicio.Value = fechaBase.Add(horarioSeleccionado.HoraInicio.ToTimeSpan());
                    dtpHoraFin.Value = fechaBase.Add(horarioSeleccionado.HoraFin.ToTimeSpan());
                }
            }
        }
    }
}
