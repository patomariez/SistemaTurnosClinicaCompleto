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
            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today.AddMonths(1);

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
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Persona != null && p.Persona.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Persona != null && p.Persona.Apellido.ToLower().Contains(filtroApellido));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(p => p.Persona?.Usuario != null && p.Persona.Usuario.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(p => !string.IsNullOrWhiteSpace(p.Persona?.Mail) && p.Persona.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(p => p.Persona != null && p.Persona.Telefono.ToString().Contains(filtroTelefono));
            }

            pacienteSeleccionado = null;
            turnoSeleccionado = null;
            CargarDataGridPacientes(resultados.ToList());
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
                    .Where(t => t.PacienteId == pacienteSeleccionado.PacienteId && t.Fecha >= fechaDesde && t.Fecha <= fechaHasta && (t.EstadoTurnoId == 1 || t.EstadoTurnoId == 2))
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
            if (pacienteSeleccionado != null)
            {
                var turnosDelPaciente = ControladoraTurnos.Instancia.ListarTurnosPendientesPorPaciente(pacienteSeleccionado.PacienteId);
                CargarDataGridTurnos(turnosDelPaciente);
            }
        }

        private void CargarDataGridTurnos(IReadOnlyCollection<Turno> lista)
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
            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today.AddMonths(1);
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
                txtNombre.Text = paciente.Persona.Nombre;
                txtApellido.Text = paciente.Persona.Apellido;
                txtMail.Text = paciente.Persona.Mail ?? "";
                txtUsuario.Text = paciente.Persona.Usuario?.NombreUsuario ?? "";
                txtTelefono.Text = paciente.Persona.Telefono?.ToString() ?? "";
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

            if (dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente && paciente.Persona != null)
            {
                switch (dgvPacientes.Columns[e.ColumnIndex].Name)
                {
                    case "Usuario":
                        e.Value = paciente.Persona.Usuario?.NombreUsuario ?? "Sin usuario";
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = paciente.Persona.Nombre;
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = paciente.Persona.Apellido;
                        e.FormattingApplied = true;
                        break;
                    case "Telefono":
                        e.Value = paciente.Persona.Telefono.ToString();
                        e.FormattingApplied = true;
                        break;
                    case "Email":
                        e.Value = paciente.Persona.Mail;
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
                        e.Value = turno.Medico?.Persona?.NombreCompleto;
                        e.FormattingApplied = true;
                        break;
                    case "Especialidad":
                        e.Value = turno.Especialidad?.Nombre;
                        e.FormattingApplied = true;
                        break;
                }
            }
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
    }
}
