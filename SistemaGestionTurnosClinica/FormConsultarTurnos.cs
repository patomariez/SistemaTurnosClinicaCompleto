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
    public partial class FormConsultarTurnos : Form
    {
        public ControladoraTurnos controladoraTurnos = new ControladoraTurnos();
        public ControladoraMedicos controladoraMedicos = new ControladoraMedicos();
        public ControladoraPacientes controladoraPacientes = new ControladoraPacientes();
        public ControladoraEspecialidades controladoraEspecialidades = new ControladoraEspecialidades();
        public ControladoraEstadosTurno controladoraEstados = new ControladoraEstadosTurno();

        public FormConsultarTurnos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }

        private void FormConsultarTurnos_Load(object sender, EventArgs e)
        {
            dtpFecha.Enabled = false;
            CargarCombobox();
        }

        private void CargarCombobox()
        {
            cmbEspecialidad.DataSource = null;
            cmbEspecialidad.DataSource = controladoraEspecialidades.ListarEspecialidades();
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadId";
            cmbEspecialidad.SelectedIndex = -1;

            cmbPaciente.DataSource = null;
            cmbPaciente.DataSource = controladoraPacientes.ListarPacientesConUsuario().Select(p => new
            {
                PacienteId = p.PersonaId,
                NombreCompleto = p.Usuario.NombreCompleto
            }).ToList();
            cmbPaciente.DisplayMember = "NombreCompleto";
            cmbPaciente.ValueMember = "PacienteId";
            cmbPaciente.SelectedIndex = -1;

            cmbEstado.DataSource = null;
            cmbEstado.DataSource = controladoraEstados.ListarEstadosTurno();
            cmbEstado.DisplayMember = "Nombre";
            cmbEstado.ValueMember = "EstadoTurnoId";
            cmbEstado.SelectedIndex = -1;

            cmbMedico.DataSource = null;
            cmbMedico.DataSource = controladoraMedicos.ListarMedicosConUsuario().Select(m => new
            {
                MedicoId = m.PersonaId,
                NombreCompleto = m.Usuario.NombreCompleto
            }).ToList();
            cmbMedico.DisplayMember = "NombreCompleto";
            cmbMedico.ValueMember = "MedicoId";
            cmbMedico.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            IEnumerable<Turno> resultados = controladoraTurnos.ListarTurnos();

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

            dgvTurnos.DataSource = null;
            dgvTurnos.DataSource = resultados.ToList();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    NombreCompleto = m.Usuario.NombreCompleto
                }).ToList();
                cmbMedico.DisplayMember = "NombreCompleto";
                cmbMedico.ValueMember = "MedicoId";
                cmbMedico.SelectedIndex = -1;
            }
        }

        private void cbFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpFecha.Enabled = cbFecha.Checked;
        }
    }
}
