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
    public partial class FormCancelarTurno : Form
    {
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();
        int idPacienteActual = Sesion.Instancia.UsuarioLogueado.UsuarioId;
        public Turno turnoSeleccionado;

        public FormCancelarTurno()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormCancelarTurno_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFechaHasta.Value = DateTime.Now.AddMonths(1);

            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            var misTurnos = controladoraTurnos.ListarTurnos()
                .Where(t => t.PacienteId == idPacienteActual && t.EstadoLogico is not TurnoPendiente)
                .ToList();

            CargarDataGrid(misTurnos);
        }

        private void CargarDataGrid(List<Turno> lista)
        {
            dgvTurnos.AutoGenerateColumns = false;
            dgvTurnos.Columns.Clear();

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Fecha",
                HeaderText = "Fecha"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Hora",
                HeaderText = "Hora"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Medico",
                HeaderText = "Médico"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Especialidad",
                HeaderText = "Especialidad"
            });

            var listaAplanada = lista.Select(t => new
            {
                TurnoId = t.TurnoId,
                Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                Hora = t.Hora.ToString("HH:mm"),
                Medico = t.Medico.Usuario.NombreCompleto,
                Especialidad = t.Especialidad.Nombre
            }).ToList();

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = listaAplanada;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (dtpFechaDesde.Value <= dtpFechaHasta.Value)
            {
                DateOnly fechaDesde = DateOnly.FromDateTime(dtpFechaDesde.Value);
                DateOnly fechaHasta = DateOnly.FromDateTime(dtpFechaHasta.Value);

                var resultados = controladoraTurnos.ListarTurnos()
                    .Where(t => t.PacienteId == idPacienteActual
                             && t.Fecha >= fechaDesde
                             && t.Fecha <= fechaHasta
                             && t.EstadoTurno.Nombre == "Pendiente")
                    .ToList();

                CargarDataGrid(resultados);
            }
            else
            {
                MessageBox.Show("La fecha 'hasta' debe ser mayor a la fecha 'desde'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno de la lista para cancelar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime fechaHoraTurno = turnoSeleccionado.Fecha.ToDateTime(turnoSeleccionado.Hora);

                TimeSpan tiempoRestante = fechaHoraTurno - DateTime.Now;

                if (tiempoRestante.TotalHours < 24)
                {
                    MessageBox.Show("Lo sentimos, los turnos solo se pueden cancelar o reprogramar con al menos 24 horas de anticipación",
                                    "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    $"¿Está seguro de que desea cancelar su turno del {turnoSeleccionado.Fecha:dd/MM/yyyy} a las {turnoSeleccionado.Hora:HH:mm}?",
                    "Confirmar Cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    controladoraTurnos.CancelarTurno(turnoSeleccionado.TurnoId);

                    MessageBox.Show("Turno cancelado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarGrilla();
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

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvTurnos.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.TurnoId;

                turnoSeleccionado = controladoraTurnos.BuscarTurnoPorId(idSeleccionado);
            }
        }
    }
}
