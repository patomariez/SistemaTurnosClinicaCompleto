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
        int idMedico;
        public HorarioAtencion horarioSeleccionado;

        public FormModificarHorarioAtencion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormModificarHorarioAtencion_Load(object sender, EventArgs e)
        {
            var medico = ControladoraMedicos.Instancia.BuscarMedicoPorIdUsuario(Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (medico == null)
            {
                MessageBox.Show("No se encontró el perfil médico asociado al usuario logueado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            idMedico = medico.PersonaId;

            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            dgvHorariosAtencion.AutoGenerateColumns = false;
            dgvHorariosAtencion.Columns.Clear();

            dgvHorariosAtencion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Dia",
                DataPropertyName = "Dia",
                HeaderText = "Día",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvHorariosAtencion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Inicio",
                HeaderText = "Hora Inicio"
            });

            dgvHorariosAtencion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fin",
                HeaderText = "Hora Fin"
            });

            dgvHorariosAtencion.DataSource = null;
            dgvHorariosAtencion.DataSource = ControladoraHorariosAtencion.Instancia.ListarHorariosPorIdUsuarioMedico(idMedico);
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

                string dia = cmbDia.Text.Trim();
                TimeOnly horaInicio = new TimeOnly(dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute);
                TimeOnly horaFin = new TimeOnly(dtpHoraFin.Value.Hour, dtpHoraFin.Value.Minute);

                if (horaInicio >= horaFin)
                {
                    MessageBox.Show("La hora de inicio debe ser anterior a la hora de fin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ControladoraHorariosAtencion.Instancia.ModificarHorario(horarioSeleccionado.HorarioAtencionId, dia, horaInicio, horaFin);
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
            if (e.RowIndex >= 0 && dgvHorariosAtencion.Rows[e.RowIndex].DataBoundItem is HorarioAtencion horario)
            {
                horarioSeleccionado = horario;

                cmbDia.Text = horarioSeleccionado.Dia;
                DateTime fechaBase = DateTime.Today;
                dtpHoraInicio.Value = fechaBase.Add(horarioSeleccionado.HoraInicio.ToTimeSpan());
                dtpHoraFin.Value = fechaBase.Add(horarioSeleccionado.HoraFin.ToTimeSpan());
            }
        }

        private void dgvHorariosAtencion_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvHorariosAtencion.Rows[e.RowIndex].DataBoundItem is HorarioAtencion horario)
            {
                if (dgvHorariosAtencion.Columns[e.ColumnIndex].Name == "Inicio")
                {
                    e.Value = horario.HoraInicio.ToString("HH:mm");
                    e.FormattingApplied = true;
                }
                else if (dgvHorariosAtencion.Columns[e.ColumnIndex].Name == "Fin")
                {
                    e.Value = horario.HoraFin.ToString("HH:mm");
                    e.FormattingApplied = true;
                }
            }
        }

        private void FormModificarHorarioAtencion_Shown(object sender, EventArgs e)
        {
            if (dgvHorariosAtencion.RowCount <= 0)
            {
                MessageBox.Show("Usted no cuenta con horarios de atención cargados", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
