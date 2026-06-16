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
        public ControladoraHorariosAtencion controladoraHorarios = new ControladoraHorariosAtencion();
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();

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
            cmbMedico.DataSource = null;
            cmbMedico.DataSource = controladoraMedicos.ListarMedicosConUsuario();
            cmbMedico.DisplayMember = "Usuario.NombreUsuario";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.SelectedIndex = -1;

            cmbDia.SelectedIndex = -1;
        }

        public void RefrescarGrilla()
        {
            var listaHorarios = controladoraHorarios.ListarHorarios();

            dgvHorarios.DataSource = null;
            dgvHorarios.DataSource = listaHorarios.Select(h => new
            {
                Medico = h.Medico != null && h.Medico.Usuario != null ? $"{h.Medico.Usuario.Nombre} {h.Medico.Usuario.Apellido}" : "Desconocido",
                Dia = h.Dia,
                HoraInicio = h.HoraInicio.ToString("HH:mm"),
                HoraFin = h.HoraFin.ToString("HH:mm")
            }).ToList();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            IEnumerable<HorarioAtencion> resultados = controladoraHorarios.ListarHorarios();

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
            dgvHorarios.DataSource = resultados.Select(h => new
            {
                Medico = h.Medico != null && h.Medico.Usuario != null ? $"{h.Medico.Usuario.Nombre} {h.Medico.Usuario.Apellido}" : "Desconocido",
                Dia = h.Dia,
                HoraInicio = h.HoraInicio.ToString("HH:mm"),
                HoraFin = h.HoraFin.ToString("HH:mm")
            }).ToList();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbMedico.SelectedIndex = -1;
            cmbDia.SelectedIndex = -1;

            cbFiltrarHora.Checked = false;

            dtpHoraInicio.Value = DateTime.Now;
            dtpHoraFin.Value = DateTime.Now;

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
    }
}
