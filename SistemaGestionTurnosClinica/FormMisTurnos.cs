using Controladora;
using Entidades.Core;
using Entidades.Parámetros;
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
    public partial class FormMisTurnos : Form
    {
        public Turno turnoSeleccionado;
        int? idPacienteActual;

        public FormMisTurnos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormMisTurnos_Load(object sender, EventArgs e)
        {
            var paciente = ControladoraPacientes.Instancia.BuscarPacientePorIdUsuario(Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (paciente != null)
            {
                idPacienteActual = paciente.PersonaId;
            }

            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today;
            dtpFechaDesde.MinDate = DateTime.Today;
            dtpFechaHasta.MinDate = DateTime.Today;

            RefrescarGrilla();
        }

        private void CargarDataGrid(List<Turno> lista)
        {
            dgvTurnos.AutoGenerateColumns = false;
            dgvTurnos.Columns.Clear();

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hora",
                HeaderText = "Hora"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Medico",
                HeaderText = "Medico",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Especialidad",
                HeaderText = "Especialidad",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado"
            });

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = lista;
        }

        public void RefrescarGrilla()
        {
            var misTurnos = ControladoraTurnos.Instancia.ListarTurnos().Where(t => t.PacienteId == idPacienteActual && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2)).ToList();
            CargarDataGrid(misTurnos);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (dtpFechaDesde.Value <= dtpFechaHasta.Value)
            {
                DateOnly fechaDesde = DateOnly.FromDateTime(dtpFechaDesde.Value);
                DateOnly fechaHasta = DateOnly.FromDateTime(dtpFechaHasta.Value);

                var resultados = ControladoraTurnos.Instancia.ListarTurnos()
                    .Where(t => t.PacienteId == idPacienteActual
                            && t.Fecha >= fechaDesde
                            && t.Fecha <= fechaHasta
                            && t.EstadoTurnoId == 1)
                    .ToList();

                turnoSeleccionado = null;
                CargarDataGrid(resultados);
            }
            else
            {
                MessageBox.Show("La fecha 'hasta' debe ser mayor a la fecha 'desde'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void btnReprogramarTurno_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno para reprogramar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                Form formularioReprogramarTurno = new FormReprogramarTurno(turnoSeleccionado);
                formularioReprogramarTurno.ShowDialog();

                turnoSeleccionado = null;
                RefrescarGrilla();
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTurnos.Rows[e.RowIndex].DataBoundItem is Turno turno)
            {
                turnoSeleccionado = turno;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today;
            turnoSeleccionado = null;
            RefrescarGrilla();
        }

        private void dgvTurnos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTurnos.Rows[e.RowIndex].DataBoundItem is Turno turno)
            {
                switch (dgvTurnos.Columns[e.ColumnIndex].Name)
                {
                    case "Fecha":
                        e.Value = turno.Fecha.ToString("dd/MM/yyyy");
                        e.FormattingApplied = true;
                        break;
                    case "Hora":
                        e.Value = turno.Hora.ToString("HH:mm");
                        e.FormattingApplied = true;
                        break;
                    case "Medico":
                        e.Value = turno.Medico?.Usuario?.NombreCompleto;
                        e.FormattingApplied = true;
                        break;
                    case "Especialidad":
                        e.Value = turno.Especialidad?.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Estado":
                        e.Value = turno.EstadoTurno?.Nombre;
                        e.FormattingApplied = true;
                        break;
                }
            }
        }

        private async void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnConfirmarTurno.Enabled = false;

                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno de la lista para confirmar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId == 2)
                {
                    MessageBox.Show("Su turno ya se encuentra confirmado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    $"¿Desea confirmar su asistencia al turno del {turnoSeleccionado.Fecha:dd/MM/yyyy} a las {turnoSeleccionado.Hora:HH:mm}?",
                    "Confirmar Asistencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    await ControladoraTurnos.Instancia.ConfirmarTurno(turnoSeleccionado.TurnoId);

                    MessageBox.Show("¡Turno confirmado exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    turnoSeleccionado = null;
                    RefrescarGrilla();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnConfirmarTurno.Enabled = true;
            }
        }
    }
}
