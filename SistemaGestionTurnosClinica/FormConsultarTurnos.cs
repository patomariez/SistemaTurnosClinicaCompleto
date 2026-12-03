using Controladora;
using Entidades.Core;
using Entidades.Parámetros;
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
    public partial class FormConsultarTurnos : Form
    {
        private string columnaOrdenada = "";
        private bool ordenAscendente = true;

        public FormConsultarTurnos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarTurnos_Load(object sender, EventArgs e)
        {
            dtpFecha.Enabled = false;
            ConfigurarGrilla();
            CargarCombobox();
        }

        private void ConfigurarGrilla()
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
                Name = "Paciente",
                HeaderText = "Paciente"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Medico",
                HeaderText = "Médico"
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Especialidad",
                HeaderText = "Especialidad",
                SortMode = DataGridViewColumnSortMode.Programmatic
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EstadoTurno",
                HeaderText = "Estado"
            });
        }

        private void CargarCombobox()
        {
            cmbEspecialidad.DataSource = null;
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadId";
            cmbEspecialidad.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidadesActivas();
            cmbEspecialidad.SelectedIndex = -1;

            cmbPaciente.DataSource = null;
            cmbPaciente.DisplayMember = "NombreCompleto";
            cmbPaciente.ValueMember = "PacienteId";
            cmbPaciente.DataSource = ControladoraPacientes.Instancia.ListarPacientesActivos().Select(p => new
            {
                PacienteId = p.PersonaId,
                NombreCompleto = p.Usuario.NombreCompleto
            }).ToList();
            cmbPaciente.SelectedIndex = -1;

            cmbEstado.DataSource = null;
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoTurnoId";
            cmbEstado.DataSource = ControladoraEstadosTurno.Instancia.ListarEstadosTurno();
            cmbEstado.SelectedIndex = -1;

            cmbMedico.DataSource = null;
            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosActivosConUsuario().Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.Usuario.NombreCompleto
            }).ToList();
            cmbMedico.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            IEnumerable<Turno> resultados = ControladoraTurnos.Instancia.ListarTurnos();

            if (cmbEspecialidad.SelectedIndex >= 0)
            {
                int idEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue);
                resultados = resultados.Where(t => t.EspecialidadId == idEspecialidad);
            }

            if (cmbMedico.SelectedIndex >= 0)
            {
                int idMedico = Convert.ToInt32(cmbMedico.SelectedValue);
                resultados = resultados.Where(t => t.MedicoId == idMedico);
            }

            if (cmbPaciente.SelectedIndex >= 0)
            {
                int idPaciente = Convert.ToInt32(cmbPaciente.SelectedValue);
                resultados = resultados.Where(t => t.PacienteId == idPaciente);
            }

            if (cmbEstado.SelectedIndex >= 0)
            {
                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                resultados = resultados.Where(t => t.EstadoTurnoId == idEstado);
            }

            if (cbFecha.Checked)
            {
                DateOnly fechaFiltro = DateOnly.FromDateTime(dtpFecha.Value);
                resultados = resultados.Where(t => t.Fecha == fechaFiltro);
            }

            columnaOrdenada = "";
            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = resultados.ToList();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecialidad.SelectedValue is int idEspecialidad)
            {
                cmbMedico.DataSource = null;
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosPorEspecialidad(idEspecialidad).Select(m => new
                {
                    MedicoId = m.PersonaId,
                    NombreCompleto = m.Usuario.NombreCompleto
                }).ToList();
                cmbMedico.SelectedIndex = -1;
            }
        }

        private void cbFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpFecha.Enabled = cbFecha.Checked;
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
                    case "Paciente":
                        e.Value = turno.Paciente?.Usuario?.NombreCompleto;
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
                    case "EstadoTurno":
                        e.Value = turno.EstadoTurno?.Nombre;
                        e.FormattingApplied = true;
                        break;
                }
            }
        }

        private void dgvTurnos_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvTurnos.DataSource is not List<Turno> lista || !lista.Any())
            {
                return;
            }

            string nombreColumna = dgvTurnos.Columns[e.ColumnIndex].Name;

            if (columnaOrdenada == nombreColumna)
            {
                ordenAscendente = !ordenAscendente;
            }
            else
            {
                columnaOrdenada = nombreColumna;
                ordenAscendente = true;
            }

            var listaOrdenada = nombreColumna switch
            {
                "Fecha" => ordenAscendente ? lista.OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToList() : lista.OrderByDescending(t => t.Fecha).ThenByDescending(t => t.Hora).ToList(),
                "Hora" => ordenAscendente ? lista.OrderBy(t => t.Hora).ToList() : lista.OrderByDescending(t => t.Hora).ToList(),
                "Paciente" => ordenAscendente ? lista.OrderBy(t => t.Paciente?.Usuario?.NombreCompleto).ToList() : lista.OrderByDescending(t => t.Paciente?.Usuario?.NombreCompleto).ToList(),
                "Medico" => ordenAscendente ? lista.OrderBy(t => t.Medico?.Usuario?.NombreCompleto).ToList() : lista.OrderByDescending(t => t.Medico?.Usuario?.NombreCompleto).ToList(),
                "Especialidad" => ordenAscendente ? lista.OrderBy(t => t.Especialidad?.Nombre).ToList() : lista.OrderByDescending(t => t.Especialidad?.Nombre).ToList(),
                "EstadoTurno" => ordenAscendente ? lista.OrderBy(t => t.EstadoTurno?.Nombre).ToList() : lista.OrderByDescending(t => t.EstadoTurno?.Nombre).ToList(),
                _ => lista
            };

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = listaOrdenada;

            // Muestra solo la flecha de la columna activa
            foreach (DataGridViewColumn col in dgvTurnos.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            dgvTurnos.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = ordenAscendente ? SortOrder.Ascending : SortOrder.Descending;
        }
    }
}
