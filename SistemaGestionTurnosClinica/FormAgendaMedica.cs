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
        int idMedico = Sesion.Instancia.UsuarioLogueado.UsuarioId;

        public FormAgendaMedica()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormAgendaMedica_Load(object sender, EventArgs e)
        {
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
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (turnoSeleccionado.EstadoTurnoId == 1)
            {
                MessageBox.Show("Solo se puede atender un turno si fue confirmado previamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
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
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (turnoSeleccionado.EstadoTurnoId != 2)
            {
                MessageBox.Show("Solo se puede marcar ausente un turno que se encuentre en estado Confirmado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ControladoraTurnos.Instancia.MarcarAsistencia(turnoSeleccionado.TurnoId, false);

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

        private async void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (turnoSeleccionado.EstadoTurnoId != 1)
            {
                MessageBox.Show("Solo se pueden confirmar turnos en estado Pendiente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await ControladoraTurnos.Instancia.ConfirmarTurno(turnoSeleccionado.TurnoId);
                MessageBox.Show("Turno confirmado correctamente para pruebas", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarGrilla(idMedico, dtpFecha.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al confirmar turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        e.Value = turno.Paciente?.Usuario?.NombreCompleto;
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
                            _ => "Desconocido"
                        };
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}
