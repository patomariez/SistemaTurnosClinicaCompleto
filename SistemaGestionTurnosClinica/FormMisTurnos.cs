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
            var paciente = ControladoraPacientes.Instancia.ListarPacientesConUsuario().FirstOrDefault(p => p.UsuarioId == Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (paciente != null)
            {
                idPacienteActual = paciente.PersonaId;
            }

            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaDesde.MinDate = DateTime.Today;
            dtpFechaHasta.MinDate = DateTime.Today;

            RefrescarGrilla();
        }

        public void RefrescarGrilla()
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
                HeaderText = "Medico"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Especialidad",
                HeaderText = "Especialidad"
            });

            var misTurnos = ControladoraTurnos.Instancia.ListarTurnos().Where(t => t.PacienteId == idPacienteActual && t.EstadoTurnoId == 1).ToList();

            dgvTurnos.DataSource = null;

            dgvTurnos.DataSource = misTurnos.Select(t => new
            {
                TurnoId = t.TurnoId,
                Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                Hora = t.Hora.ToString("HH:mm"),
                Medico = t.Medico.Usuario.NombreCompleto,
                Especialidad = t.Especialidad.Nombre
            }).ToList();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (dtpFechaDesde.Value <= dtpFechaHasta.Value)
            {
                DateOnly fechaDesde = DateOnly.FromDateTime(dtpFechaDesde.Value);
                DateOnly fechaHasta = DateOnly.FromDateTime(dtpFechaHasta.Value);

                var resultados = ControladoraTurnos.Instancia.ListarTurnos().Where(t => t.PacienteId == idPacienteActual && t.Fecha >= fechaDesde && t.Fecha <= fechaHasta && t.EstadoTurnoId == 1)
                .ToList();

                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = resultados.ToList();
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
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvTurnos.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.TurnoId;
                turnoSeleccionado = ControladoraTurnos.Instancia.BuscarTurnoPorId(idSeleccionado);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }
    }
}
