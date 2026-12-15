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
    public partial class FormTurnosPacientes : Form
    {
        public Paciente pacienteSeleccionado;
        public Turno turnoSeleccionado;

        public FormTurnosPacientes()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormTurnosPacientes_Load(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today.AddMonths(1);
            dtpFechaDesde.MinDate = DateTime.Today;
            dtpFechaHasta.MinDate = DateTime.Today;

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

        public void RefrescarGrillaTurnos()
        {
            if (pacienteSeleccionado != null)
            {
                var turnosDelPaciente = ControladoraTurnos.Instancia.ListarTurnosPendientesPorPaciente(pacienteSeleccionado.PersonaId);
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

                var resultados = ControladoraTurnos.Instancia.ListarTurnosPendientesPorPaciente(pacienteSeleccionado.PersonaId)
                    .Where(t => t.Fecha >= fechaDesde && t.Fecha <= fechaHasta)
                    .ToList();

                CargarDataGridTurnos(resultados);
            }
            else
            {
                MessageBox.Show("La fecha 'hasta' debe ser mayor a 'desde'", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today.AddMonths(1);
            turnoSeleccionado = null;
            RefrescarGrillaTurnos();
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
                txtUsuario.Text = paciente.Usuario.NombreUsuario;
                txtMail.Text = paciente.Usuario.Mail;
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

        private void btnReprogramarTurno_Click(object sender, EventArgs e)
        {
            if (turnoSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un turno de la lista inferior para reprogramar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form formularioReprogramar = new FormReprogramarTurno(turnoSeleccionado);
            formularioReprogramar.ShowDialog();

            turnoSeleccionado = null;
            RefrescarGrillaTurnos();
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

        private async void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnConfirmarTurno.Enabled = false;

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

                await ControladoraTurnos.Instancia.ConfirmarTurno(turnoSeleccionado.TurnoId);
                MessageBox.Show("Turno confirmado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarGrillaTurnos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al confirmar turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnConfirmarTurno.Enabled = true;
            }
        }
    }
}
