using Controladora;
using Entidades.Parámetros;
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
using Vista;

namespace SistemaGestionTurnosClinica
{
    public partial class FormRegistrarTurnoPaciente : Form
    {
        Paciente pacienteSeleccionado;
        TimeOnly? horaSeleccionada;
        int? idMedicoSeleccionado;
        int? idEspecialidadSeleccionada;

        public FormRegistrarTurnoPaciente()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormRegistrarTurnoPaciente_Load(object sender, EventArgs e)
        {
            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.MaxDate = DateTime.Today.AddDays(configuracion.DiasHorizonteReserva);
            CargarCombobox();
            ConfigurarGrillaHoras();
            RefrescarGrilla();
        }

        private void ConfigurarGrillaHoras()
        {
            dgvHoras.AutoGenerateColumns = false;
            dgvHoras.Columns.Clear();

            dgvHoras.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MedicoNombre",
                HeaderText = "Médico",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvHoras.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EspecialidadNombre",
                HeaderText = "Especialidad",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvHoras.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hora",
                HeaderText = "Hora"
            });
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
                HeaderText = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = lista;
        }

        public void RefrescarGrilla()
        {
            var pacientes = ControladoraPacientes.Instancia.ListarPacientesActivos();
            CargarDataGridPacientes(pacientes.ToList());
        }

        public void CargarCombobox()
        {
            cmbEspecialidad.DataSource = null;
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadId";
            cmbEspecialidad.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidadesActivas();
            cmbEspecialidad.SelectedIndex = -1;

            cmbMedico.DataSource = null;
            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosActivosConEspecialidadActiva().Select(m => new
            {
                MedicoId = m.MedicoId,
                NombreCompleto = m.Persona?.NombreCompleto
            }).ToList();
            cmbMedico.SelectedIndex = -1;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Paciente> resultados = ControladoraPacientes.Instancia.ListarPacientesActivos();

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
                resultados = resultados.Where(p => p.Persona?.Telefono != null && p.Persona.Telefono.ToString().Contains(filtroTelefono));
            }

            pacienteSeleccionado = null;
            lblUsuarioPaciente.Text = "";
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
            lblUsuarioPaciente.Text = "";
            RefrescarGrilla();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            horaSeleccionada = null;
            idMedicoSeleccionado = null;
            idEspecialidadSeleccionada = null;

            DateOnly fechaElegida = DateOnly.FromDateTime(dtpFecha.Value);
            var filas = new List<(int MedicoId, int EspecialidadId, string MedicoNombre, string EspecialidadNombre, TimeOnly Hora)>();

            if (cmbMedico.SelectedIndex >= 0)
            {
                int idMedico = Convert.ToInt32(cmbMedico.SelectedValue);
                Medico medico = ControladoraMedicos.Instancia.BuscarMedicoPorId(idMedico);

                Especialidad especialidad = null;

                if (cmbEspecialidad.SelectedIndex >= 0)
                {
                    int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                    especialidad = medico.Especialidades.FirstOrDefault(esp => esp.EspecialidadId == idEspecialidad && esp.EstadoEspecialidadId == 1);
                }
                else
                {
                    especialidad = medico.Especialidades.FirstOrDefault(esp => esp.EstadoEspecialidadId == 1);
                }

                if (especialidad == null)
                {
                    MessageBox.Show("El médico seleccionado no posee una especialidad activa asignada", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var horasDisponibles = ControladoraTurnos.Instancia.ObtenerHorariosDisponibles(idMedico, fechaElegida);

                foreach (var hora in horasDisponibles)
                {
                    filas.Add((idMedico, especialidad.EspecialidadId, medico.Persona.NombreCompleto, especialidad.Nombre, hora));
                }
            }
            else if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                string nombreEspecialidad = cmbEspecialidad.Text;
                var medicosDeLaEspecialidad = ControladoraMedicos.Instancia.ListarMedicosActivosPorEspecialidad(idEspecialidad);

                foreach (var medico in medicosDeLaEspecialidad)
                {
                    var horasDisponibles = ControladoraTurnos.Instancia.ObtenerHorariosDisponibles(medico.MedicoId, fechaElegida);
                    foreach (var hora in horasDisponibles)
                    {
                        filas.Add((medico.MedicoId, idEspecialidad, medico.Persona.NombreCompleto, nombreEspecialidad, hora));
                    }
                }
            }
            else
            {
                MessageBox.Show("Recuerde seleccionar una especialidad o un médico para buscar turnos", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvHoras.Rows.Clear();

            if (filas.Count == 0)
            {
                string criterio = cmbMedico.SelectedIndex >= 0 ? "el médico seleccionado" : "la especialidad seleccionada";

                MessageBox.Show($"No hay horarios disponibles para {criterio} en la fecha elegida ({fechaElegida:dd/MM/yyyy}).", "Sin disponibilidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var item in filas.OrderBy(x => x.Hora))
            {
                int ind = dgvHoras.Rows.Add(item.MedicoNombre, item.EspecialidadNombre, item.Hora.ToString("HH:mm"));
                dgvHoras.Rows[ind].Tag = (item.MedicoId, item.EspecialidadId, item.Hora);
            }

            dgvHoras.ClearSelection();
        }

        private async void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnConfirmarTurno.Enabled = false;

                if (pacienteSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un paciente de la lista superior haciendo clic sobre él", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (horaSeleccionada == null || idMedicoSeleccionado == null || idEspecialidadSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario disponible de la lista inferior", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateOnly fecha = DateOnly.FromDateTime(dtpFecha.Value);
                TimeOnly hora = horaSeleccionada.Value;

                DateTime fechaHoraTurno = fecha.ToDateTime(hora);
                double horasAnticipacion = (fechaHoraTurno - DateTime.Now).TotalHours;

                var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();
                int horasConfirmacion = configuracion.HorasAnticipacionConfirmacion;

                if (horasAnticipacion < horasConfirmacion)
                {
                    DialogResult confirmacion = MessageBox.Show(
                        $"Está sacando un turno con menos de {horasConfirmacion} horas de antelación.\n\n" +
                        "El mismo quedará confirmado automáticamente.\n\n" +
                        "¿Desea continuar?", $"Turno con menos de {horasConfirmacion} horas de anticipación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confirmacion == DialogResult.No)
                    {
                        return;
                    }
                }

                await ControladoraTurnos.Instancia.RegistrarTurno(pacienteSeleccionado.PacienteId, idMedicoSeleccionado.Value, idEspecialidadSeleccionada.Value, fecha, horaSeleccionada.Value);

                MessageBox.Show($"¡Turno reservado con éxito para el paciente!\n\nFecha: {fecha:dd/MM/yyyy}\nHora: {horaSeleccionada.Value:HH:mm}", "Turno Confirmado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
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

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvHoras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoras.Rows[e.RowIndex].Tag is ValueTuple<int, int, TimeOnly> datos)
            {
                idMedicoSeleccionado = datos.Item1;
                idEspecialidadSeleccionada = datos.Item2;
                horaSeleccionada = datos.Item3;
            }
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecialidad.SelectedIndex >= 0 && cmbEspecialidad.SelectedValue is int idEspecialidad)
            {
                cmbMedico.DataSource = null;
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosActivosPorEspecialidad(idEspecialidad).Select(m => new
                {
                    MedicoId = m.MedicoId,
                    NombreCompleto = m.Persona?.NombreCompleto
                }).ToList();
                cmbMedico.SelectedIndex = -1;
            }
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente paciente)
            {
                pacienteSeleccionado = paciente;

                if (paciente.Persona != null)
                {
                    lblUsuarioPaciente.Text = $"{paciente.Persona.Nombre} {paciente.Persona.Apellido}";
                    txtNombre.Text = paciente.Persona.Nombre;
                    txtApellido.Text = paciente.Persona.Apellido;
                    txtUsuario.Text = paciente.Persona.Usuario?.NombreUsuario ?? "";
                    txtMail.Text = paciente.Persona.Mail ?? "";
                    txtTelefono.Text = paciente.Persona.Telefono?.ToString() ?? "";
                }
            }
        }

        private void btnAltaRapidaPaciente_Click(object sender, EventArgs e)
        {
            using (var formAlta = new FormAltaRapidaPaciente())
            {
                formAlta.ShowDialog();

                if (formAlta.pacienteCreado != null)
                {
                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtUsuario.Clear();
                    txtMail.Clear();
                    txtTelefono.Clear();
                    RefrescarGrilla();

                    var filaEncontrada = dgvPacientes.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(fila => fila.DataBoundItem is Paciente p && p.PacienteId == formAlta.pacienteCreado.PacienteId);

                    if (filaEncontrada != null)
                    {
                        filaEncontrada.Selected = true;
                        dgvPacientes.CurrentCell = filaEncontrada.Cells[0];
                        dgvPacientes_CellClick(dgvPacientes, new DataGridViewCellEventArgs(0, filaEncontrada.Index));
                    }
                }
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
    }
}