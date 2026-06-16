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
        public ControladoraPacientes controladoraPacientes = new ControladoraPacientes();
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();

        public int idPacienteSeleccionado;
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
            var pacientes = controladoraPacientes.ListarPacientesConUsuario();
            CargarDataGridPacientes(pacientes.ToList());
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
                PacienteId = p.PersonaId,
                Usuario = p.Usuario.NombreUsuario,
                Nombre = p.Usuario.Nombre,
                Apellido = p.Usuario.Apellido,
                Telefono = p.Usuario.Telefono.ToString(),
                Email = p.Usuario.Mail
            }).ToList();

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = listaAplanada;

            dgvTurnos.DataSource = null;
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
            RefrescarGrillaPacientes();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (idPacienteSeleccionado == null)
            {
                MessageBox.Show("Recuerde seleccionar un paciente de la lista superior", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaDesde.Value <= dtpFechaHasta.Value)
            {
                DateOnly fechaDesde = DateOnly.FromDateTime(dtpFechaDesde.Value);
                DateOnly fechaHasta = DateOnly.FromDateTime(dtpFechaHasta.Value);

                var resultados = controladoraTurnos.ListarTurnos()
                    .Where(t => t.PacienteId == idPacienteSeleccionado
                             && t.Fecha >= fechaDesde
                             && t.Fecha <= fechaHasta
                             && t.EstadoTurno.Nombre != "Cancelado")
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
            if (idPacienteSeleccionado == null) return;

            var turnosDelPaciente = controladoraTurnos.ListarTurnos()
                                    .Where(t => t.PacienteId == idPacienteSeleccionado && t.EstadoTurno.Nombre != "Cancelado")
                                    .ToList();

            CargarDataGridTurnos(turnosDelPaciente);
        }

        private void CargarDataGridTurnos(List<Turno> lista)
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
                HeaderText = "Médico"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Especialidad",
                HeaderText = "Especialidad"
            });

            var listaAplanada = lista.Select(t => new
            {
                TurnoId = t.TurnoId,
                Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                Hora = t.Hora.ToString("HH:mm"),
                Medico = t.Medico.Usuario.NombreCompleto,
                Especialidad = t.Especialidad.Nombre
            }).ToList();

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = listaAplanada;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RefrescarGrillaTurnos();
        }

        private void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            try
            {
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
                    controladoraTurnos.CancelarTurno(turnoSeleccionado.TurnoId);

                    MessageBox.Show("Turno cancelado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarGrillaTurnos();
                }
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

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvPacientes.Rows[e.RowIndex].DataBoundItem;
                idPacienteSeleccionado = filaOculta.PacienteId;

                RefrescarGrillaTurnos();
            }
        }

        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dynamic filaOculta = dgvTurnos.Rows[e.RowIndex].DataBoundItem;
                int idSeleccionado = filaOculta.TurnoId;

                turnoSeleccionado = controladoraTurnos.BuscarTurnoPorId(idSeleccionado);
            }
        }
    }
}
