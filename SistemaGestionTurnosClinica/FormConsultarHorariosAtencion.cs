using Controladora;
using Entidades.Core;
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
    public partial class FormConsultarHorariosAtencion : Form
    {
        public FormConsultarHorariosAtencion()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarHorariosAtencion_Load(object sender, EventArgs e)
        {
            CargarCombobox();
            dtpHoraInicio.Enabled = false;
            dtpHoraFin.Enabled = false;
            RefrescarGrilla();
        }

        public void CargarCombobox()
        {
            var listaMedicos = ControladoraMedicos.Instancia.ListarMedicosConUsuario();

            cmbMedico.DataSource = null;
            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.DataSource = listaMedicos.Select(m => new
            {
                MedicoId = m.MedicoId,
                NombreCompleto = m.Persona?.NombreCompleto
            }).ToList();

            cmbMedico.SelectedIndex = -1;
            cmbDia.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            dgvHorarios.AutoGenerateColumns = false;
            dgvHorarios.Columns.Clear();

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Medico",
                HeaderText = "Médico",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Dia",
                DataPropertyName = "Dia",
                HeaderText = "Día"
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoraInicio",
                HeaderText = "Hora Inicio"
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoraFin",
                HeaderText = "Hora Fin"
            });

            dgvHorarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DuracionMinutos",
                HeaderText = "Duración (min)"
            });

            dgvHorarios.DataSource = null;
            dgvHorarios.DataSource = ControladoraHorariosAtencion.Instancia.ListarHorarios();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            IEnumerable<HorarioAtencion> resultados = ControladoraHorariosAtencion.Instancia.ListarHorarios();

            if (cmbMedico.SelectedIndex >= 0)
            {
                int idMedicoFiltro = Convert.ToInt32(cmbMedico.SelectedValue);
                resultados = resultados.Where(h => h.MedicoId == idMedicoFiltro);
            }

            if (cmbDia.SelectedIndex >= 0)
            {
                string diaFiltro = cmbDia.Text;
                resultados = resultados.Where(h => h.Dia == diaFiltro);
            }

            if (cbFiltrarHora.Checked)
            {
                TimeOnly horaFiltroInicio = TimeOnly.FromDateTime(dtpHoraInicio.Value);
                TimeOnly horaFiltroFin = TimeOnly.FromDateTime(dtpHoraFin.Value);

                if (horaFiltroInicio >= horaFiltroFin)
                {
                    MessageBox.Show("La hora de inicio del filtro debe ser anterior a la hora de fin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                resultados = resultados.Where(h => h.HoraInicio < horaFiltroFin && h.HoraFin > horaFiltroInicio);
            }

            dgvHorarios.DataSource = null;
            dgvHorarios.DataSource = resultados.ToList();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbMedico.SelectedIndex = -1;
            cmbDia.SelectedIndex = -1;

            cbFiltrarHora.Checked = false;

            dtpHoraInicio.Value = DateTime.Today;
            dtpHoraFin.Value = DateTime.Today;

            RefrescarGrilla();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFiltrarHora_CheckedChanged(object sender, EventArgs e)
        {
            dtpHoraInicio.Enabled = cbFiltrarHora.Checked;
            dtpHoraFin.Enabled = cbFiltrarHora.Checked;
        }

        private void dgvHorarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvHorarios.Rows[e.RowIndex].DataBoundItem is HorarioAtencion horario)
            {
                switch (dgvHorarios.Columns[e.ColumnIndex].Name)
                {
                    case "Medico":
                        e.Value = horario.Medico?.Persona?.NombreCompleto;
                        e.FormattingApplied = true;
                        break;
                    case "HoraInicio":
                        e.Value = horario.HoraInicio.ToString("HH:mm");
                        e.FormattingApplied = true;
                        break;
                    case "HoraFin":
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
    }
}
