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
    public partial class FormEliminarHorarioAtencion : Form
    {
        int idMedico;
        public HorarioAtencion horarioSeleccionado;

        public FormEliminarHorarioAtencion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarHorarioAtencion_Load(object sender, EventArgs e)
        {
            var medico = ControladoraMedicos.Instancia.BuscarMedicoPorIdUsuario(Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (medico == null)
            {
                MessageBox.Show("No se encontró el perfil médico asociado al usuario logueado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            idMedico = medico.MedicoId;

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

            dgvHorariosAtencion.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DuracionMinutos",
                HeaderText = "Duración (min)"
            });

            dgvHorariosAtencion.DataSource = null;
            dgvHorariosAtencion.DataSource = ControladoraHorariosAtencion.Instancia.ListarHorariosPorIdMedico(idMedico);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (horarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario de la lista para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar el horario del día {horarioSeleccionado.Dia} ({horarioSeleccionado.HoraInicio:HH:mm} a {horarioSeleccionado.HoraFin:HH:mm}, turnos de {horarioSeleccionado.DuracionMinutos} min)?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    ControladoraHorariosAtencion.Instancia.EliminarHorario(horarioSeleccionado.HorarioAtencionId);
                    MessageBox.Show("Horario eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarGrilla();
                    horarioSeleccionado = null;
                    cmbDia.SelectedIndex = -1;
                }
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
                numDuracionTurno.Value = horarioSeleccionado.DuracionMinutos;
            }
        }

        private void dgvHorariosAtencion_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvHorariosAtencion.Rows[e.RowIndex].DataBoundItem is HorarioAtencion horario)
            {
                switch (dgvHorariosAtencion.Columns[e.ColumnIndex].Name)
                {
                    case "Inicio":
                        e.Value = horario.HoraInicio.ToString("HH:mm");
                        e.FormattingApplied = true;
                        break;
                    case "Fin":
                        e.Value = horario.HoraFin.ToString("HH:mm");
                        e.FormattingApplied = true;
                        break;
                    case "DuracionMinutos":
                        e.Value = horario.DuracionMinutos.ToString();
                        e.FormattingApplied = true;
                        break;
                }
            }
        }

        private void FormEliminarHorarioAtencion_Shown(object sender, EventArgs e)
        {
            if (dgvHorariosAtencion.RowCount <= 0)
            {
                MessageBox.Show("Usted no cuenta con horarios de atención cargados", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
