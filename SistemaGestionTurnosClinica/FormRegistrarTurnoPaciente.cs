using Controladora;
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
    public partial class FormRegistrarTurnoPaciente : Form
    {
        public ControladoraPacientes controladoraPacientes = new ControladoraPacientes();
        public ControladoraEspecialidades controladoraEspecialidades = new ControladoraEspecialidades();
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();

        int idPacienteSeleccionado;
        TimeOnly horaSeleccionada;
        int idMedicoSeleccionado;
        int idEspecialidadSeleccionada;

        public FormRegistrarTurnoPaciente()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormRegistrarTurnoPaciente_Load(object sender, EventArgs e)
        {
            dtpFecha.MinDate = DateTime.Today;
            RefrescarGrilla();
            CargarCombobox();
        }

        private void CargarDataGridPacientes(List<Paciente> lista)
        {
            dgvPacientes.AutoGenerateColumns = false;
            dgvPacientes.Columns.Clear();

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Usuario",
                HeaderText = "Usuario"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Apellido",
                HeaderText = "Apellido"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefono",
                HeaderText = "Teléfono"
            });

            dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email"
            });

            var listaAplanada = lista.Select(p => new
            {
                PacienteId = p.PacienteId,
                Usuario = p.Usuario != null ? p.Usuario.NombreUsuario : "",
                Nombre = p.Usuario != null ? p.Usuario.Nombre : "",
                Apellido = p.Usuario != null ? p.Usuario.Apellido : "",
                Telefono = p.Usuario != null ? p.Usuario.Telefono.ToString() : "",
                Email = p.Usuario != null ? p.Usuario.Mail : ""
            }).ToList();

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = listaAplanada;
        }

        public void RefrescarGrilla()
        {
            var pacientes = controladoraPacientes.ListarPacientesConUsuario();
            CargarDataGridPacientes(pacientes.ToList());
        }

        public void CargarCombobox()
        {
            cmbEspecialidad.DataSource = null;
            cmbEspecialidad.DataSource = controladoraEspecialidades.ListarEspecialidades();
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadId";
            cmbEspecialidad.SelectedIndex = -1;

            cmbMedico.DataSource = null;
            cmbMedico.DataSource = controladoraMedicos.ListarMedicosConUsuario().Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.Usuario != null ? $"{m.Usuario.Nombre} {m.Usuario.Apellido}" : "Sin Nombre"
            }).ToList();

            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.SelectedIndex = -1;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Paciente> resultados = controladoraPacientes.ListarPacientesConUsuario();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Nombre.ToLower().Contains(txtNombre.Text.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Apellido.ToLower().Contains(txtApellido.Text.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.NombreUsuario.ToLower().Contains(txtUsuario.Text.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Mail.ToLower().Contains(txtMail.Text.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
                resultados = resultados.Where(p => p.Usuario != null && p.Usuario.Telefono.ToString().Contains(txtTelefono.Text.Trim()));

            CargarDataGridPacientes(resultados.ToList());
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DateOnly fechaElegida = DateOnly.FromDateTime(dtpFecha.Value);
            List<dynamic> listaParaGrilla = new List<dynamic>();

            if (cmbMedico.SelectedIndex >= 0)
            {
                int idMedico = Convert.ToInt32(cmbMedico.SelectedValue);
                Medico medico = controladoraMedicos.BuscarMedicoPorId(idMedico);
                int idEspecialidad = cmbEspecialidad.SelectedIndex >= 0 ? Convert.ToInt32(cmbEspecialidad.SelectedValue) : medico.Especialidades.First().EspecialidadId;

                var horasDisponibles = controladoraTurnos.ObtenerHorariosDisponibles(idMedico, fechaElegida);

                foreach (var hora in horasDisponibles)
                {
                    listaParaGrilla.Add(new
                    {
                        MedicoId = idMedico,
                        EspecialidadId = idEspecialidad,
                        MedicoNombre = $"{medico.Usuario.Nombre} {medico.Usuario.Apellido}",
                        Hora = hora.ToString("HH:mm")
                    });
                }
            }
            else if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                var medicosDeLaEspecialidad = controladoraMedicos.ListarMedicosPorEspecialidad(idEspecialidad);

                foreach (var medico in medicosDeLaEspecialidad)
                {
                    var horasDisponibles = controladoraTurnos.ObtenerHorariosDisponibles(medico.PersonaId, fechaElegida);
                    foreach (var hora in horasDisponibles)
                    {
                        listaParaGrilla.Add(new
                        {
                            MedicoId = medico.PersonaId,
                            EspecialidadId = idEspecialidad,
                            MedicoNombre = $"{medico.Usuario.Nombre} {medico.Usuario.Apellido}",
                            Hora = hora.ToString("HH:mm")
                        });
                    }
                }
            }
            else
            {
                MessageBox.Show("Recuerde seleccionar una especialidad o un médico para buscar turnos", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listaParaGrilla = listaParaGrilla.OrderBy(x => x.Hora).ToList();
            dgvHoras.DataSource = null;
            dgvHoras.DataSource = listaParaGrilla;
        }

        private void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                if (idPacienteSeleccionado == null)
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

                controladoraTurnos.RegistrarTurno(idPacienteSeleccionado, idMedicoSeleccionado, idEspecialidadSeleccionada, fecha, horaSeleccionada);

                MessageBox.Show($"¡Turno reservado con éxito para el paciente!\n\nFecha: {fecha.ToString("dd/MM/yyyy")}\nHora: {horaSeleccionada.ToString("HH:mm")}",
                                "Turno Confirmado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvHoras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvHoras.Rows[e.RowIndex].DataBoundItem;
                horaSeleccionada = TimeOnly.Parse(filaOculta.Hora);
                idMedicoSeleccionado = filaOculta.MedicoId;
                idEspecialidadSeleccionada = filaOculta.EspecialidadId;
            }
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                cmbMedico.DataSource = null;
                cmbMedico.DataSource = controladoraMedicos.ListarMedicosPorEspecialidad(idEspecialidad).Select(m => new
                {
                    MedicoId = m.PersonaId,
                    NombreCompleto = m.Usuario != null ? $"{m.Usuario.Nombre} {m.Usuario.Apellido}" : "Sin Nombre"
                }).ToList();
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.SelectedIndex = -1;
            }
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvPacientes.Rows[e.RowIndex].DataBoundItem;
                idPacienteSeleccionado = filaOculta.PacienteId;
            }
        }
    }
}
