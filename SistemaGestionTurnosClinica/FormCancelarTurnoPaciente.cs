using Controladora;
using Entidades.Core;
using Entidades.Personas;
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
    public partial class FormCancelarTurnoPaciente : Form
    {
        public Paciente pacienteSeleccionado;
        public Turno turnoSeleccionado;

        public FormCancelarTurnoPaciente()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormCancelarTurnoPaciente_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFechaHasta.Value = DateTime.Now.AddMonths(1);

            RefrescarGrillaPacientes();
        }

        public void RefrescarGrillaPacientes()
        {
            var pacientes = ControladoraPacientes.Instancia.ListarPacientesConUsuario();
            CargarDataGridPacientes(pacientes.ToList());
        }

        private void CargarDataGridPacientes(List<Paciente> lista)
        {
            dgvPacientes.AutoGenerateColumns = false;
            dgvPacientes.Columns.Clear();

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "Teléfono"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email"
            });

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = lista;

            dgvTurnos.DataSource = null;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Paciente> resultados = ControladoraPacientes.Instancia.ListarPacientesConUsuario();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Nombre.ToLower().Contains(txtNombre.Text.Trim().ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Apellido.ToLower().Contains(txtApellido.Text.Trim().ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.NombreUsuario.ToLower().Contains(txtUsuario.Text.Trim().ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Mail.ToLower().Contains(txtMail.Text.Trim().ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Telefono.ToString().Contains(txtTelefono.Text.Trim()));
            }

            pacienteSeleccionado = null;
            turnoSeleccionado = null;
            CargarDataGridPacientes(resultados.ToList());
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtUsuario.Clear();
            txtMail.Clear();
            txtTelefono.Clear();
            pacienteSeleccionado = null;
            turnoSeleccionado = null;
            RefrescarGrillaPacientes();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (pacienteSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un paciente de la lista superior", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaDesde.Value <= dtpFechaHasta.Value)
            {
                DateOnly fechaDesde = DateOnly.FromDateTime(dtpFechaDesde.Value);
                DateOnly fechaHasta = DateOnly.FromDateTime(dtpFechaHasta.Value);

                var resultados = ControladoraTurnos.Instancia.ListarTurnos()
                    .Where(t => t.PacienteId == pacienteSeleccionado.PersonaId
                             && t.Fecha >= fechaDesde
                             && t.Fecha <= fechaHasta
                             && t.EstadoTurnoId != 5)
                    .ToList();

                CargarDataGridTurnos(resultados);
            }
            else
            {
                MessageBox.Show("La fecha 'hasta' debe ser mayor a la fecha 'desde'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void RefrescarGrillaTurnos()
        {
            if (pacienteSeleccionado == null)
            {
                return;
            }

            var turnosDelPaciente = ControladoraTurnos.Instancia.ListarTurnosPendientesPorPaciente(pacienteSeleccionado.PersonaId);

            CargarDataGridTurnos(turnosDelPaciente);
        }

        private void CargarDataGridTurnos(List<Turno> lista)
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
                HeaderText = "Médico"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Especialidad",
                HeaderText = "Especialidad"
            });

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = lista;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFechaHasta.Value = DateTime.Now.AddMonths(1);
            turnoSeleccionado = null;
            RefrescarGrillaTurnos();
        }

        private async void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnCancelarTurno.Enabled = false;

                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno de la lista inferior para cancelar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    $"¿Está seguro de que desea cancelar el turno del {turnoSeleccionado.Fecha:dd/MM/yyyy} a las {turnoSeleccionado.Hora:HH:mm}?",
                    "Confirmar Cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    await ControladoraTurnos.Instancia.CancelarTurno(turnoSeleccionado.TurnoId);
                    MessageBox.Show("Turno cancelado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    turnoSeleccionado = null;
                    RefrescarGrillaTurnos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnCancelarTurno.Enabled = true;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente)
            {
                pacienteSeleccionado = paciente;
                txtNombre.Text = paciente.Usuario.Nombre;
                txtApellido.Text = paciente.Usuario.Apellido;
                txtMail.Text = paciente.Usuario.Mail;
                txtUsuario.Text = paciente.Usuario.NombreUsuario;
                txtTelefono.Text = paciente.Usuario.Telefono.ToString();
                turnoSeleccionado = null;
                RefrescarGrillaTurnos();
            }
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTurnos.Rows[e.RowIndex].DataBoundItem is Turno turno)
            {
                turnoSeleccionado = turno;
            }
        }

        private void dgvPacientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente && paciente.Usuario != null)
            {
                switch (dgvPacientes.Columns[e.ColumnIndex].Name)
                {
                    case "Usuario":
                        e.Value = paciente.Usuario.NombreUsuario;
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = paciente.Usuario.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = paciente.Usuario.Apellido;
                        e.FormattingApplied = true;
                        break;
                    case "Telefono":
                        e.Value = paciente.Usuario.Telefono.ToString();
                        e.FormattingApplied = true;
                        break;
                    case "Email":
                        e.Value = paciente.Usuario.Mail;
                        e.FormattingApplied = true;
                        break;
                }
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
                    case "Medico":
                        e.Value = turno.Medico?.Usuario?.NombreCompleto;
                        e.FormattingApplied = true;
                        break;
                    case "Especialidad":
                        e.Value = turno.Especialidad?.Nombre;
                        e.FormattingApplied = true;
                        break;
                }
            }
        }
    }
}
