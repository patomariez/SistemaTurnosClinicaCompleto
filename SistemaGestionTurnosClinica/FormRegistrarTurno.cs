using Controladora;
using Entidades.Parámetros;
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
    public partial class FormRegistrarTurno : Form
    {
        int? idPacienteActual;
        TimeOnly? horaSeleccionada;
        int? idMedicoSeleccionado;
        int? idEspecialidadSeleccionada;

        public FormRegistrarTurno()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormRegistrarTurno_Load(object sender, EventArgs e)
        {
            var paciente = ControladoraPacientes.Instancia.BuscarPacientePorIdUsuario(Sesion.Instancia.UsuarioLogueado.UsuarioId);

            if (paciente != null)
            {
                idPacienteActual = paciente.PacienteId;
            }

            var configuracion = ControladoraConfiguracionClinica.Instancia.ObtenerConfiguracion();
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.MaxDate = DateTime.Today.AddDays(configuracion.DiasHorizonteReserva);
            CargarCombobox();
            ConfigurarGrillaHoras();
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

        private async void btnConfirmarTurno_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnConfirmarTurno.Enabled = false;

                if (idPacienteActual == null)
                {
                    MessageBox.Show("No se encontró el perfil clínico del paciente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (horaSeleccionada == null || idMedicoSeleccionado == null || idEspecialidadSeleccionada == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario disponible de la grilla", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                await ControladoraTurnos.Instancia.RegistrarTurno(idPacienteActual.Value, idMedicoSeleccionado.Value, idEspecialidadSeleccionada.Value, fecha, hora);

                MessageBox.Show($"¡Turno reservado con éxito!\n\nFecha: {fecha:dd/MM/yyyy}\nHora: {horaSeleccionada.Value:HH:mm}", "Turno Confirmado", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscarHorarios_Click(object sender, EventArgs e)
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
                    especialidad = medico.Especialidades.FirstOrDefault(e => e.EstadoEspecialidadId == 1);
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
                string criterio = "";
                if (cmbMedico.SelectedIndex >= 0)
                {
                    criterio = "el médico seleccionado";
                }
                else
                {
                    criterio = "la especialidad seleccionada";
                }
                MessageBox.Show($"No hay horarios disponibles para {criterio} en la fecha elegida ({fechaElegida:dd/MM/yyyy})", "Sin disponibilidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var item in filas.OrderBy(i => i.Hora))
            {
                int ind = dgvHoras.Rows.Add(item.MedicoNombre, item.EspecialidadNombre, item.Hora.ToString("HH:mm"));
                dgvHoras.Rows[ind].Tag = (item.MedicoId, item.EspecialidadId, item.Hora);
            }
        }

        private void dgvHoras_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoras.Rows[e.RowIndex].Tag is ValueTuple<int, int, TimeOnly> datos)
            {
                idMedicoSeleccionado = datos.Item1;
                idEspecialidadSeleccionada = datos.Item2;
                horaSeleccionada = datos.Item3;
            }
        }

        private void cmbEspecialidad_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbEspecialidad.SelectedIndex >= 0 && cmbEspecialidad.SelectedValue is int idEspecialidad)
            {
                var listaMedicos = ControladoraMedicos.Instancia.ListarMedicosActivosPorEspecialidad(idEspecialidad);

                cmbMedico.DataSource = null;
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.DataSource = listaMedicos.Select(m => new
                {
                    MedicoId = m.MedicoId,
                    NombreCompleto = m.Persona?.NombreCompleto
                }).ToList();
                cmbMedico.SelectedIndex = -1;
            }
        }
    }
}
