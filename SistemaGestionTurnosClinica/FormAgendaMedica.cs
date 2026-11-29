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
            dgvTurnos.AutoGenerateColumns = false;
            dgvTurnos.Columns.Clear();

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TurnoId",
                DataPropertyName = "TurnoId",
                HeaderText = "TurnoId"
            });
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
                DataPropertyName = "Paciente",
                HeaderText = "Paciente"
            });
            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Especialidad",
                HeaderText = "Especialidad"
            });
            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Estado"
            });

            dgvTurnos.Columns["TurnoId"].Visible = false;

            RefrescarGrilla(idMedico, DateTime.Today);
        }

        public void RefrescarGrilla(int idMedico, DateTime fechaElegida)
        {
            var datosParaGrilla = ControladoraTurnos.Instancia.ObtenerAgendaPorFecha(idMedico, fechaElegida).Select(t => new
            {
                TurnoId = t.TurnoId,
                Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                Hora = t.Hora.ToString("HH:mm"),
                Paciente = t.Paciente.Usuario.NombreCompleto,
                Especialidad = t.Especialidad.Nombre,
                Estado = t.EstadoTurno.Nombre,
            }).ToList();

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = datosParaGrilla;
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

            try
            {
                ControladoraTurnos.Instancia.MarcarAsistencia(turnoSeleccionado.TurnoId, false);

                DateTime fechaElegida = dtpFecha.Value;
                RefrescarGrilla(idMedico, fechaElegida);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al marcar ausente: {ex.Message}", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idTurno = Convert.ToInt32(dgvTurnos.Rows[e.RowIndex].Cells["TurnoId"].Value);

                turnoSeleccionado = ControladoraTurnos.Instancia.BuscarTurnoPorId(idTurno);
            }
        }

        private async void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Cambiamos el estado en la base de datos
                await ControladoraTurnos.Instancia.ConfirmarTurno(turnoSeleccionado.TurnoId);

                MessageBox.Show("Turno confirmado correctamente para pruebas", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. Actualizamos la grilla para reflejar el estado "Confirmado"
                DateTime fechaElegida = dtpFecha.Value;
                RefrescarGrilla(idMedico, fechaElegida);

                // 3. Reseteamos la selección actual
                turnoSeleccionado = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al confirmar turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
