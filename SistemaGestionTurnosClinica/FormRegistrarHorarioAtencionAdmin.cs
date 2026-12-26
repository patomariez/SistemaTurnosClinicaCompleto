using Controladora;
using Entidades.Personas;
using SistemaGestionTurnosClinica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class FormRegistrarHorarioAtencionAdmin : Form
    {
        public Medico medicoSeleccionado;

        public FormRegistrarHorarioAtencionAdmin()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormRegistrarHorarioAtencionAdmin_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        public void RefrescarGrilla()
        {
            var medicos = ControladoraMedicos.Instancia.ListarMedicosActivosConEspecialidadActiva();
            CargarDataGridMedicos(medicos.ToList());
        }

        private void CargarDataGridMedicos(List<Medico> lista)
        {
            dgvMedicos.AutoGenerateColumns = false;
            dgvMedicos.Columns.Clear();

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Apellido",
                HeaderText = "Apellido"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Matricula",
                DataPropertyName = "Matricula",
                HeaderText = "Matrícula"
            });

            dgvMedicos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Especialidades",
                HeaderText = "Especialidades",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = lista;
            dgvMedicos.ClearSelection();
        }

        private void dgvMedicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMedicos.Rows[e.RowIndex].DataBoundItem is Medico medico)
            {
                medicoSeleccionado = medico;
                lblUsuarioMedico.Text = medico.Persona?.Usuario?.NombreUsuario ?? medico.Persona?.NombreCompleto ?? "-";
                txtNombre.Text = medico.Persona?.Nombre ?? "";
                txtApellido.Text = medico.Persona?.Apellido ?? "";
                txtUsuario.Text = medico.Persona?.Usuario?.NombreUsuario ?? "";
                txtMail.Text = medico.Persona?.Mail ?? "";
                txtTelefono.Text = medico.Persona?.Telefono?.ToString() ?? "";
            }
        }

        private void dgvMedicos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvMedicos.Rows[e.RowIndex].DataBoundItem is Medico medico)
            {
                switch (dgvMedicos.Columns[e.ColumnIndex].Name)
                {
                    case "Usuario":
                        e.Value = medico.Persona?.Usuario?.NombreUsuario ?? "Sin usuario";
                        e.FormattingApplied = true;
                        break;
                    case "Nombre":
                        e.Value = medico.Persona?.Nombre ?? "-";
                        e.FormattingApplied = true;
                        break;
                    case "Apellido":
                        e.Value = medico.Persona?.Apellido ?? "-";
                        e.FormattingApplied = true;
                        break;
                    case "Especialidades":
                        var activas = medico.Especialidades?
                            .Where(esp => esp.EstadoEspecialidadId == 1)
                            .Select(esp => esp.Nombre);

                        e.Value = activas != null && activas.Any()
                            ? string.Join(", ", activas)
                            : "Sin especialidades";
                        e.FormattingApplied = true;
                        break;
                }
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            IEnumerable<Medico> resultados = ControladoraMedicos.Instancia.ListarMedicosActivosConEspecialidadActiva();

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                string filtroNombre = txtNombre.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Persona != null && m.Persona.Nombre.ToLower().Contains(filtroNombre));
            }

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                string filtroApellido = txtApellido.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Persona != null && m.Persona.Apellido.ToLower().Contains(filtroApellido));
            }

            if (!string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                string filtroUsuario = txtUsuario.Text.Trim().ToLower();
                resultados = resultados.Where(m => m.Persona?.Usuario != null && m.Persona.Usuario.NombreUsuario.ToLower().Contains(filtroUsuario));
            }

            if (!string.IsNullOrWhiteSpace(txtMail.Text))
            {
                string filtroMail = txtMail.Text.Trim().ToLower();
                resultados = resultados.Where(m => !string.IsNullOrWhiteSpace(m.Persona?.Mail) && m.Persona.Mail.ToLower().Contains(filtroMail));
            }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                string filtroTelefono = txtTelefono.Text.Trim();
                resultados = resultados.Where(m => m.Persona?.Telefono != null && m.Persona.Telefono.ToString().Contains(filtroTelefono));
            }

            medicoSeleccionado = null;
            lblUsuarioMedico.Text = "";
            CargarDataGridMedicos(resultados.ToList());
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtUsuario.Clear();
            txtMail.Clear();
            txtTelefono.Clear();
            medicoSeleccionado = null;
            lblUsuarioMedico.Text = "";
            RefrescarGrilla();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (medicoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un médico de la lista", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbDia.SelectedIndex < 0)
                {
                    MessageBox.Show("Recuerde seleccionar el día", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string dia = cmbDia.Text.Trim();
                TimeOnly horaInicio = new TimeOnly(dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute);
                TimeOnly horaFin = new TimeOnly(dtpHoraFin.Value.Hour, dtpHoraFin.Value.Minute);
                int duracionMinutos = (int)numDuracionTurno.Value;

                if (horaInicio >= horaFin)
                {
                    MessageBox.Show("La hora de inicio debe ser anterior a la hora de fin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double duracionFranja = (horaFin - horaInicio).TotalMinutes;

                if (duracionMinutos > duracionFranja)
                {
                    MessageBox.Show("La duración del turno no puede superar la duración de la franja horaria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ControladoraHorariosAtencion.Instancia.AgregarHorario(medicoSeleccionado.MedicoId, dia, horaInicio, horaFin, duracionMinutos);
                MessageBox.Show("Horario agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmbDia.SelectedIndex = -1;
                numDuracionTurno.Value = 15;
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
    }
}
