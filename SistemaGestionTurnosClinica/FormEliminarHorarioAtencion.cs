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
        public ControladoraHorariosAtencion controladoraHorarios = new ControladoraHorariosAtencion();
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();
        int idMedico = Sesion.Instancia.UsuarioLogueado.UsuarioId;
        public HorarioAtencion horarioSeleccionado;

        public FormEliminarHorarioAtencion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormEliminarHorarioAtencion_Load(object sender, EventArgs e)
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (horarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario de la lista para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool turnoEnHorario = controladoraTurnos.TurnoEnHorario(horarioSeleccionado.HorarioAtencionId);

                if (turnoEnHorario)
                {
                    MessageBox.Show("No se puede eliminar el horario porque contiene turnos pendientes de atender", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                controladoraHorarios.EliminarHorario(horarioSeleccionado.HorarioAtencionId);
                MessageBox.Show("Horario eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
