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
using Vista;

namespace SistemaGestionTurnosClinica
{
    public partial class FormAgendaMedica : Form
    {
        public Turno turnoSeleccionado;
        int idMedico;

        public FormAgendaMedica()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgendaMedica_Load(object sender, EventArgs e)
        {
            var medico = ControladoraMedicos.Instancia.BuscarMedicoPorIdUsuario(Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (medico == null)
            {
                MessageBox.Show("Debe completar sus datos profesionales de médico antes de consultar la agenda", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            idMedico = medico.MedicoId;

            var sesion = Sesion.Instancia;
            btnMarcarAtendido.Visible = sesion.TieneAcceso(80);
            btnMarcarAusente.Visible = sesion.TieneAcceso(81);
            btnCancelarTurno.Visible = sesion.TieneAcceso(82); 

            dtpFecha.Value = DateTime.Now;
            ConfigurarGrilla();
            RefrescarGrilla(idMedico, DateTime.Today);
        }

        private void ConfigurarGrilla()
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
                Name = "Paciente",
                HeaderText = "Paciente",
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
        }

        public void RefrescarGrilla(int idMedico, DateTime fechaElegida)
        {
            turnoSeleccionado = null;
            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = ControladoraTurnos.Instancia.ObtenerAgendaPorFecha(idMedico, fechaElegida).ToList();
        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Today;
            RefrescarGrilla(idMedico, DateTime.Today);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaElegida = dtpFecha.Value;
                RefrescarGrilla(idMedico, fechaElegida);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la agenda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMarcarAtendido_Click(object sender, EventArgs e)
        {
            try
            {
                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId != 6 && turnoSeleccionado.EstadoTurnoId != 7)
                {
                    MessageBox.Show("Solo se puede iniciar o continuar la atención de un turno que se encuentre En Recepción o En Atención", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime fechaHoraTurno = turnoSeleccionado.Fecha.ToDateTime(turnoSeleccionado.Hora);
                if (fechaHoraTurno > DateTime.Now && turnoSeleccionado.EstadoTurnoId == 6) //Valido esto aca asi no espera a completar toda la evolución para decirle que no se puede
                {
                    MessageBox.Show("No se puede iniciar la atención de un turno futuro", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId == 6)
                {
                    ControladoraTurnos.Instancia.IniciarAtencion(turnoSeleccionado.TurnoId);
                }

                var formularioAtencion = new FormHistoriaClinica(turnoSeleccionado.TurnoId);
                formularioAtencion.ShowDialog();

                RefrescarGrilla(idMedico, dtpFecha.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnMarcarAusente_Click(object sender, EventArgs e)
        {
            try
            {
                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId != 1 && turnoSeleccionado.EstadoTurnoId != 2)
                {
                    MessageBox.Show("Solo se puede marcar ausente un turno en estado Pendiente o Confirmado (sin check-in en recepción)", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ControladoraTurnos.Instancia.MarcarAsistencia(turnoSeleccionado.TurnoId, false);
                MessageBox.Show("El turno fue marcado como ausente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarGrilla(idMedico, dtpFecha.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al marcar ausente: {ex.Message}", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTurnos.Rows[e.RowIndex].DataBoundItem is Turno turno)
            {
                turnoSeleccionado = turno;
            }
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
                    case "Paciente":
                        e.Value = turno.Paciente?.Persona?.NombreCompleto;
                        e.FormattingApplied = true;
                        break;
                    case "Especialidad":
                        e.Value = turno.Especialidad?.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Estado":
                        e.Value = turno.EstadoTurno?.Nombre ?? turno.EstadoTurnoId switch
                        {
                            1 => "Pendiente",
                            2 => "Confirmado",
                            3 => "Atendido",
                            4 => "Ausente",
                            5 => "Cancelado",
                            6 => "En Recepción",
                            7 => "En Atención",
                            8 => "Retirado sin atención",
                            9 => "Cancelado por profesional",
                            _ => "Desconocido"
                        };
                        e.FormattingApplied = true;
                        break;
                }
            }
        }

        private async void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnCancelarTurno.Enabled = false;

                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno para cancelar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId != 1 && turnoSeleccionado.EstadoTurnoId != 2 && turnoSeleccionado.EstadoTurnoId != 6)
                {
                    MessageBox.Show("Solo se pueden cancelar turnos en estado Pendiente, Confirmado o En Recepción", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    $"¿Confirma la cancelación por parte del profesional del turno de {turnoSeleccionado.Paciente?.Persona?.NombreCompleto} ({turnoSeleccionado.Fecha:dd/MM/yyyy} {turnoSeleccionado.Hora:HH:mm})?",
                    "Cancelar Turno por Profesional",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    await ControladoraTurnos.Instancia.CancelarTurnoPorProfesional(turnoSeleccionado.TurnoId);

                    MessageBox.Show("El turno fue cancelado por el profesional", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarGrilla(idMedico, dtpFecha.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cancelar el turno: {ex.Message}", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnCancelarTurno.Enabled = true;
            }
        }
    }
}
