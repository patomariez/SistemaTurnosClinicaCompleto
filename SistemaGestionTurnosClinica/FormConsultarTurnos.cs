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
        private List<Turno> turnosFiltrados = new List<Turno>();
        private string columnaOrdenada = "";
        private bool ordenAscendente = true;
        private int paginaActual = 1;
        private int tamañoPagina = 9;
        private int totalPaginas = 0;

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
            MostrarPagina();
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
                HeaderText = "Paciente",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Medico",
                HeaderText = "Médico",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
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
            cmbEspecialidad.DataSource = ControladoraEspecialidades.Instancia.ListarEspecialidades();
            cmbEspecialidad.SelectedIndex = -1;

            cmbPaciente.DataSource = null;
            cmbPaciente.DisplayMember = "NombreCompleto";
            cmbPaciente.ValueMember = "PacienteId";
            cmbPaciente.DataSource = ControladoraPacientes.Instancia.ListarPacientesConUsuario().Select(p => new
            {
                PacienteId = p.PersonaId,
                NombreCompleto = p.usuario.Persona?.NombreCompleto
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
            cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosConUsuario().Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.usuario.Persona?.NombreCompleto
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

            turnosFiltrados = resultados.ToList();
            columnaOrdenada = "";
            paginaActual = 1;
            MostrarPagina();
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
                    NombreCompleto = m.usuario.Persona?.NombreCompleto
                }).ToList();
                cmbMedico.SelectedIndex = -1;
            }
            else
            {
                cmbMedico.DataSource = null;
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.DataSource = ControladoraMedicos.Instancia.ListarMedicosConUsuario().Select(m => new
                {
                    MedicoId = m.PersonaId,
                    NombreCompleto = m.usuario.Persona?.NombreCompleto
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
            if (turnosFiltrados == null || !turnosFiltrados.Any())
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

            turnosFiltrados = nombreColumna switch
            {
                "Fecha" => ordenAscendente ? turnosFiltrados.OrderBy(t => t.Fecha).ThenBy(t => t.Hora).ToList() : turnosFiltrados.OrderByDescending(t => t.Fecha).ThenByDescending(t => t.Hora).ToList(),
                "Hora" => ordenAscendente ? turnosFiltrados.OrderBy(t => t.Hora).ToList() : turnosFiltrados.OrderByDescending(t => t.Hora).ToList(),
                "Paciente" => ordenAscendente ? turnosFiltrados.OrderBy(t => t.Paciente?.Usuario?.NombreCompleto).ToList() : turnosFiltrados.OrderByDescending(t => t.Paciente?.Usuario?.NombreCompleto).ToList(),
                "Medico" => ordenAscendente ? turnosFiltrados.OrderBy(t => t.Medico?.Usuario?.NombreCompleto).ToList() : turnosFiltrados.OrderByDescending(t => t.Medico?.Usuario?.NombreCompleto).ToList(),
                "Especialidad" => ordenAscendente ? turnosFiltrados.OrderBy(t => t.Especialidad?.Nombre).ToList() : turnosFiltrados.OrderByDescending(t => t.Especialidad?.Nombre).ToList(),
                "EstadoTurno" => ordenAscendente ? turnosFiltrados.OrderBy(t => t.EstadoTurno?.Nombre).ToList() : turnosFiltrados.OrderByDescending(t => t.EstadoTurno?.Nombre).ToList(),
                _ => turnosFiltrados
            };

            paginaActual = 1;
            MostrarPagina();

            // Muestra solo la flecha de la columna activa
            foreach (DataGridViewColumn col in dgvTurnos.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            dgvTurnos.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = ordenAscendente ? SortOrder.Ascending : SortOrder.Descending;
        }

        private void MostrarPagina()
        {
            if (turnosFiltrados == null || !turnosFiltrados.Any())
            {
                dgvTurnos.DataSource = null;
                lblPaginacion.Text = "Página 0 de 0";
                btnAnterior.Enabled = false;
                btnSiguiente.Enabled = false;
                return;
            }

            totalPaginas = (int)Math.Ceiling((double)turnosFiltrados.Count / tamañoPagina);

            if (paginaActual < 1)
            {
                paginaActual = 1;
            }
            if (paginaActual > totalPaginas)
            {
                paginaActual = totalPaginas;
            }

            var registrosPagina = turnosFiltrados
                .Skip((paginaActual - 1) * tamañoPagina)
                .Take(tamañoPagina)
                .ToList();

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = registrosPagina;

            lblPaginacion.Text = $"Página {paginaActual} / {totalPaginas}";
            btnAnterior.Enabled = paginaActual > 1;
            btnSiguiente.Enabled = paginaActual < totalPaginas;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                MostrarPagina();
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                MostrarPagina();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbEspecialidad.SelectedIndex = -1;
            cmbPaciente.SelectedIndex = -1;
            cmbMedico.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;
            cbFecha.Checked = false;

            turnosFiltrados.Clear();
            columnaOrdenada = "";
            paginaActual = 1;
            MostrarPagina();
        }
    }
}
