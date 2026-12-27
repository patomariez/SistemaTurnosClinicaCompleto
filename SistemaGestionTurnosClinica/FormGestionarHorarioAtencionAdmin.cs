using Controladora;
using Entidades.Core;
using Entidades.Personas;
using Entidades.Seguridad;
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
    public partial class FormGestionarHorarioAtencionAdmin : Form
    {
        public Medico medicoSeleccionado;
        public HorarioAtencion horarioSeleccionado;

        private bool puedeModificar;
        private bool puedeEliminar;

        public FormGestionarHorarioAtencionAdmin()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormGestionarHorarioAtencionAdmin_Load(object sender, EventArgs e)
        {
            var usuario = Sesion.Instancia.UsuarioLogueado;
            puedeModificar = usuario != null && usuario.TieneAcceso("Modificar Horario de Atención Admin");
            puedeEliminar = usuario != null && usuario.TieneAcceso("Eliminar Horario de Atención Admin");

            btnGuardar.Visible = puedeModificar;
            btnEliminar.Visible = puedeEliminar;

            RefrescarGrillaMedicos();
            ConfigurarGrillaHorarios();
            HabilitarControlesEdicion(false);
        }

        private void HabilitarControlesEdicion(bool haySeleccion)
        {
            bool habilitarCampos = haySeleccion && puedeModificar;
            cmbDia.Enabled = habilitarCampos;
            numDuracionTurno.Enabled = habilitarCampos;
            dtpHoraInicio.Enabled = habilitarCampos;
            dtpHoraFin.Enabled = habilitarCampos;

            btnGuardar.Enabled = haySeleccion && puedeModificar;
            btnEliminar.Enabled = haySeleccion && puedeEliminar;
        }

        public void RefrescarGrillaMedicos()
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

        private void ConfigurarGrillaHorarios()
        {
            dgvHorarios.AutoGenerateColumns = false;
            dgvHorarios.Columns.Clear();

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Dia",
                DataPropertyName = "Dia",
                HeaderText = "Día",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Inicio",
                HeaderText = "Hora Inicio"
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fin",
                HeaderText = "Hora Fin"
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DuracionMinutos",
                HeaderText = "Duración (min)"
            });
        }

        private void RefrescarGrillaHorarios()
        {
            horarioSeleccionado = null;
            cmbDia.SelectedIndex = -1;
            numDuracionTurno.Value = 15;
            HabilitarControlesEdicion(false);

            if (medicoSeleccionado == null)
            {
                dgvHorarios.DataSource = null;
                return;
            }

            dgvHorarios.DataSource = null;
            dgvHorarios.DataSource = ControladoraHorariosAtencion.Instancia
                .ListarHorariosPorIdMedico(medicoSeleccionado.MedicoId)
                .ToList();
            dgvHorarios.ClearSelection();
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

                RefrescarGrillaHorarios();

                if (dgvHorarios.RowCount == 0)
                {
                    MessageBox.Show("El médico seleccionado no cuenta con horarios de atención cargados", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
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

        private void dgvHorarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHorarios.Rows[e.RowIndex].DataBoundItem is HorarioAtencion horario)
            {
                horarioSeleccionado = horario;

                cmbDia.Text = horarioSeleccionado.Dia;
                DateTime fechaBase = DateTime.Today;
                dtpHoraInicio.Value = fechaBase.Add(horarioSeleccionado.HoraInicio.ToTimeSpan());
                dtpHoraFin.Value = fechaBase.Add(horarioSeleccionado.HoraFin.ToTimeSpan());
                numDuracionTurno.Value = horarioSeleccionado.DuracionMinutos;

                HabilitarControlesEdicion(true);
            }
        }

        private void dgvHorarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvHorarios.Rows[e.RowIndex].DataBoundItem is HorarioAtencion horario)
            {
                switch (dgvHorarios.Columns[e.ColumnIndex].Name)
                {
                    case "Inicio":
                        e.Value = horario.HoraInicio.ToString("HH:mm");
                        e.FormattingApplied = true;
                        break;
                    case "Fin":
                        e.Value = horario.HoraFin.ToString("HH:mm");
                        e.FormattingApplied = true;
                        break;
                    case "DuracionMinutos":
                        e.Value = horario.DuracionMinutos.ToString();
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
            RefrescarGrillaHorarios();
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
            RefrescarGrillaMedicos();
            RefrescarGrillaHorarios();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (medicoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un médico de la lista superior", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (horarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario de la lista para modificar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                ControladoraHorariosAtencion.Instancia.ModificarHorario(horarioSeleccionado.HorarioAtencionId, dia, horaInicio, horaFin, duracionMinutos);
                MessageBox.Show("Horario modificado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarGrillaHorarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (medicoSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un médico de la lista superior", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (horarioSeleccionado == null)
                {
                    MessageBox.Show("Recuerde seleccionar un horario de la lista para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar el horario del día {horarioSeleccionado.Dia} ({horarioSeleccionado.HoraInicio:HH:mm} a {horarioSeleccionado.HoraFin:HH:mm}, turnos de {horarioSeleccionado.DuracionMinutos} min) del Dr./Dra. {medicoSeleccionado.Persona?.NombreCompleto}?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    ControladoraHorariosAtencion.Instancia.EliminarHorario(horarioSeleccionado.HorarioAtencionId);
                    MessageBox.Show("Horario eliminado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarGrillaHorarios();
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
    }
}
