using Controladora;
using Entidades.Core;
using Entidades.Personas;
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
            var sesion = Sesion.Instancia;

            btnConfirmarTurno.Visible = sesion.TieneAcceso(66);  
            btnRegistrarCheckIn.Visible = sesion.TieneAcceso(78);  
            btnReprogramarTurno.Visible = sesion.TieneAcceso(38);  
            btnRetiradoSinAtencion.Visible = sesion.TieneAcceso(79); 
            btnCancelarTurno.Visible = sesion.TieneAcceso(40);     

            dtpFechaDesde.Value = DateTime.Today;
            dtpFechaHasta.Value = DateTime.Today.AddMonths(1);
            dtpFechaDesde.MinDate = DateTime.Today;
            dtpFechaHasta.MinDate = DateTime.Today;

            RefrescarGrillaPacientes();
        }

        public void RefrescarGrillaPacientes()
        {
            var pacientes = ControladoraPacientes.Instancia.ListarPacientesActivos();
            CargarDataGridPacientes(pacientes.ToList());
        }

        private void CargarDataGridPacientes(List<Paciente> lista)
        {
            dgvPacientes.AutoGenerateColumns = false;
            dgvPacientes.Columns.Clear();

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Dni",
                HeaderText = "DNI"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "Teléfono"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                AutoSizeMode= DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = lista;

            dgvTurnos.DataSource = null;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Paciente> resultados = ControladoraPacientes.Instancia.ListarPacientesActivos();

            if (!string.IsNullOrWhiteSpace(txtDni.Text))
            {
                string filtroDni = txtDni.Text.Trim();
                resultados = resultados.Where(p => p.Persona != null && p.Persona.Dni.ToString().Contains(filtroDni));
            }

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
                string filtroTel = txtTelefono.Text.Trim();
                resultados = resultados.Where(p => p.Persona?.Telefono != null && p.Persona.Telefono.ToString()!.Contains(filtroTel));
            }

            pacienteSeleccionado = null;
            lblNombreCompletoPaciente.Text = "Ninguno";
            turnoSeleccionado = null;
            CargarDataGridPacientes(resultados.ToList());
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtDni.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtUsuario.Clear();
            txtMail.Clear();
            txtTelefono.Clear();
            pacienteSeleccionado = null;
            lblNombreCompletoPaciente.Text = "Ninguno";
            turnoSeleccionado = null;
            RefrescarGrillaPacientes();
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
                HeaderText = "Médico",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Especialidad",
                HeaderText = "Especialidad",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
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

                var resultados = ControladoraTurnos.Instancia.ListarTurnosPendientesPorPaciente(pacienteSeleccionado.PacienteId)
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
                SeleccionarPaciente(paciente);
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

            if (dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente && paciente.Persona != null)
            {
                switch (dgvPacientes.Columns[e.ColumnIndex].Name)
                {
                    case "Dni":
                        e.Value = paciente.Persona.Dni != 0 ? paciente.Persona.Dni.ToString() : "-";
                        e.FormattingApplied = true;
                        break;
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
                        e.Value = paciente.Persona.Telefono?.ToString() ?? "-";
                        e.FormattingApplied = true;
                        break;
                    case "Email":
                        e.Value = string.IsNullOrWhiteSpace(paciente.Persona.Mail) ? "-" : paciente.Persona.Mail;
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

                turnoSeleccionado = null;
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
                    $"¿Está seguro que desea cancelar el turno del {turnoSeleccionado.Fecha:dd/MM/yyyy} a las {turnoSeleccionado.Hora:HH:mm}?",
                    "Confirmar Cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    await ControladoraTurnos.Instancia.CancelarTurno(turnoSeleccionado.TurnoId);
                    MessageBox.Show("Turno cancelado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    turnoSeleccionado = null;
                    RefrescarGrillaTurnos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnCancelarTurno.Enabled = true;
            }
        }

        private void btnRegistrarCheckIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno de la lista inferior para registrar el Check-In", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId != 1 && turnoSeleccionado.EstadoTurnoId != 2)
                {
                    MessageBox.Show("Solo se puede registrar el Check-In de un turno en estado Pendiente o Confirmado", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.Fecha != DateOnly.FromDateTime(DateTime.Today))
                {
                    MessageBox.Show("Solo se puede registrar el Check-In para turnos correspondientes al día de hoy", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si el paciente tiene datos obligatorios de admisión pendientes
                var paciente = turnoSeleccionado.Paciente;
                var persona = paciente?.Persona;

                bool faltaDireccion = string.IsNullOrWhiteSpace(paciente?.Direccion);
                bool faltaTelefono = persona?.Telefono == null || persona.Telefono == 0;

                int idTurno = turnoSeleccionado.TurnoId;
                if (faltaDireccion || faltaTelefono)
                {
                    MessageBox.Show(
                        "El paciente posee datos de admisión pendientes (Dirección y/o Teléfono).\nPor favor, completelos en ventanilla antes de registrar su ingreso.",
                        "Admisión Incompleta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    using (var formDatos = new FormGestionarDatosPacienteVISTASUPERIOR(paciente))
                    {
                        if (formDatos.ShowDialog() != DialogResult.OK)
                        {
                            return;
                        }
                    }

                    RefrescarGrillaPacientes();

                    var pacienteActualizado = ControladoraPacientes.Instancia.BuscarPacientePorId(paciente!.PacienteId);
                    if (pacienteActualizado != null)
                    {
                        SeleccionarPaciente(pacienteActualizado);
                    }
                }

                ControladoraTurnos.Instancia.RegistrarCheckIn(idTurno);
                MessageBox.Show("Check-In registrado correctamente. El paciente se encuentra En Recepción", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                turnoSeleccionado = null;
                RefrescarGrillaTurnos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar Check-In: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRetiradoSinAtencion_Click(object sender, EventArgs e)
        {
            try
            {
                if (turnoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un turno", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (turnoSeleccionado.EstadoTurnoId != 6)
                {
                    MessageBox.Show("Solo se puede marcar como 'Retirado sin atención' un turno que se encuentre En Recepción", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Confirma que el paciente realizó el Check-In pero se retiró de la sala sin ser atendido?",
                    "Retirado sin Atención",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    ControladoraTurnos.Instancia.MarcarRetiradoSinAtencion(turnoSeleccionado.TurnoId);
                    MessageBox.Show("El turno fue marcado como Retirado sin atención", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    turnoSeleccionado = null;
                    RefrescarGrillaTurnos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar retiro sin atención: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarPaciente(Paciente paciente)
        {
            pacienteSeleccionado = paciente;
            lblNombreCompletoPaciente.Text = paciente.Persona.NombreCompleto;
            txtNombre.Text = paciente.Persona.Nombre;
            txtApellido.Text = paciente.Persona.Apellido;
            txtUsuario.Text = paciente.Persona.Usuario?.NombreUsuario ?? "Sin usuario";
            txtMail.Text = paciente.Persona.Mail ?? "";
            txtTelefono.Text = paciente.Persona.Telefono?.ToString() ?? "";

            turnoSeleccionado = null;
            RefrescarGrillaTurnos();
        }
    }
}
